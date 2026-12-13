using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class ProjectsView
    {
        private static readonly Color LiveColor = new(0.36f, 0.88f, 0.54f, 1f);

        public void Draw(UiContext context)
        {
            var style = context.Style;
            var company = context.Company;

            GUILayout.Label(Loc.T("Own products earn money every game hour."), style.SmallMutedLabel);
            GUILayout.Space(style.FontSize * 0.5f);

            var projects = company.Projects
                .OrderBy(project => SortGroup(company, project))
                .ThenBy(project => project.RequiredReputation)
                .ToArray();

            foreach (var project in projects)
            {
                DrawProject(context, project);
            }
        }

        private static int SortGroup(Company company, Project project)
        {
            return project.Status switch
            {
                ProjectStatus.Broken => -1,
                ProjectStatus.InDevelopment => 0,
                ProjectStatus.Released => 3,
                _ => company.IsUnlocked(project) ? 1 : 2
            };
        }

        public static void DrawProject(UiContext context, Project project)
        {
            var style = context.Style;

            WorkCard.Draw(
                context,
                project.IconName,
                Loc.T(project.Title),
                Caption(project),
                Loc.T(project.Description),
                project.Requirements,
                width => DrawAction(context, project, width),
                () =>
                {
                    WorkCard.DrawDifficulty(style, project.Difficulty);

                    if (project.Status is ProjectStatus.Available or ProjectStatus.InDevelopment)
                    {
                        WorkCard.DrawDuration(context, project);
                    }
                },
                () => DrawReturns(style, project));
        }

        private static string Caption(Project project)
        {
            return project.Status switch
            {
                ProjectStatus.Released when project.Upgrade != null => Loc.T($"Upgrading to v{project.UpgradeLevel + 2}"),
                ProjectStatus.Released => Loc.T($"Live for {project.DaysLive} d") + " - v" + (project.UpgradeLevel + 1),
                ProjectStatus.Broken => project.Repair != null ? Loc.T("Being repaired") : Loc.T("Broken! Needs a fix"),
                ProjectStatus.InDevelopment => Loc.T("In development"),
                _ => Loc.T("Own product")
            };
        }

        private static void DrawReturns(UiStyle style, Project project)
        {
            if (project.IsBroken)
            {
                GUILayout.Label(Loc.T("NO INCOME"), style.WarningValueLabel, GUILayout.ExpandWidth(false));
                return;
            }

            var factor = project.Status == ProjectStatus.Released && System.Math.Abs(project.IncomeFactor - 1f) > 0.01f ? $" x{project.IncomeFactor:0.#}" : string.Empty;
            WorkCard.DrawBigValue(style, "money", $"{WorkCard.FormatMoney(project.CurrentIncome)}/H{factor}");
        }

        private static void DrawAction(UiContext context, Project project, float width)
        {
            var style = context.Style;
            var company = context.Company;

            if (project.Status == ProjectStatus.InDevelopment)
            {
                WorkCard.DrawProgress(context, project, width);
                return;
            }

            if (project.IsBroken)
            {
                DrawRepair(context, project, width);
                return;
            }

            if (project.Status == ProjectStatus.Released)
            {
                DrawUpgrade(context, project, width);
                return;
            }

            if (!company.IsUnlocked(project))
            {
                WorkCard.ActionButton(style, Loc.T($"REP {project.RequiredReputation}"), false, width);
                return;
            }

            var canStaff = company.CanStaff(project);
            var open = company.IsOfficeOpen;

            if (WorkCard.ActionButton(style, !open ? Loc.T("CLOSED") : canStaff ? Loc.T("START") : Loc.T("NO STAFF"), open && canStaff, width))
            {
                company.TryStartProject(project);
            }

            if (!canStaff)
            {
                WorkCard.DrawMissing(context, project, width);
            }
        }

        private static void DrawUpgrade(UiContext context, Project project, float width)
        {
            var style = context.Style;

            if (project.Upgrade != null)
            {
                WorkCard.DrawProgress(context, project.Upgrade, width);
                return;
            }

            if (project.UpgradeLevel >= Project.MaxUpgradeLevel)
            {
                DrawLiveBadge(style, width);
                return;
            }

            var canUpgrade = context.Company.CanUpgrade(project);
            var label = !context.Company.IsOfficeOpen ? Loc.T("CLOSED") : canUpgrade ? Loc.T("UPGRADE") : Loc.T("NO STAFF");

            GUILayout.Label(Loc.T($"Next: {WorkCard.FormatMoney(project.NextIncome)}/h"), style.SmallMutedCenteredLabel, GUILayout.Width(width));
            GUILayout.Label(Loc.T($"~{context.Company.EstimateHours(new ProjectUpgrade(project))} h of work"), style.SmallMutedCenteredLabel, GUILayout.Width(width));

            if (WorkCard.ActionButton(style, label, canUpgrade, width))
            {
                context.Company.TryStartUpgrade(project);
            }
        }

        private static void DrawRepair(UiContext context, Project project, float width)
        {
            if (project.Repair != null)
            {
                WorkCard.DrawProgress(context, project.Repair, width);
                return;
            }

            var canRepair = context.Company.CanRepair(project);

            var label = !context.Company.IsOfficeOpen ? Loc.T("CLOSED") : canRepair ? Loc.T("REPAIR") : Loc.T("NO STAFF");

            if (WorkCard.ActionButton(context.Style, label, canRepair, width))
            {
                context.Company.TryStartRepair(project);
            }
        }

        private static void DrawLiveBadge(UiStyle style, float width)
        {
            var previousColor = style.CenteredLabel.normal.textColor;
            style.CenteredLabel.normal.textColor = LiveColor;
            GUILayout.Label(Loc.T("LIVE"), style.CenteredLabel, GUILayout.Width(width));
            style.CenteredLabel.normal.textColor = previousColor;
        }
    }
}
