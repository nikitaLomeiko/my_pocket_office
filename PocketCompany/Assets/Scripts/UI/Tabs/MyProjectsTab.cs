using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class MyProjectsTab : ITab
    {
        public string Title => Loc.T("My projects");

        public string IconName => "tab_projects";

        public void Draw(UiContext context)
        {
            var style = context.Style;
            var projects = context.Company.Projects
                .Where(project => project.Status != ProjectStatus.Available)
                .OrderBy(project => project.Status switch
                {
                    ProjectStatus.Broken => 0,
                    ProjectStatus.InDevelopment => 1,
                    _ => 2
                })
                .ThenBy(project => project.Title)
                .ToArray();

            if (projects.Length == 0)
            {
                GUILayout.Space(style.FontSize * 2f);
                GUILayout.Label(Loc.T("No projects yet."), style.MutedCenteredLabel);
                GUILayout.Space(style.FontSize * 0.5f);
                GUILayout.Label(Loc.T("Start one in Work > Projects."), style.SmallMutedCenteredLabel);
                return;
            }

            DrawTotals(style, projects);
            GUILayout.Space(style.FontSize);

            foreach (var project in projects)
            {
                ProjectsView.DrawProject(context, project);
            }
        }

        private static void DrawTotals(UiStyle style, Project[] projects)
        {
            var live = projects.Where(project => project.Status == ProjectStatus.Released).ToArray();
            var income = live.Sum(project => project.CurrentIncome);

            GUILayout.BeginHorizontal();
            var broken = projects.Count(project => project.IsBroken);
            var building = projects.Count(project => project.Status == ProjectStatus.InDevelopment);

            GUILayout.Label(Loc.T($"LIVE {live.Length}  |  BROKEN {broken}  |  IN WORK {building}"), style.MutedLabel, GUILayout.ExpandWidth(false));
            GUILayout.FlexibleSpace();
            WorkCard.DrawValue(style, "money", $"{WorkCard.FormatMoney(income)}/H");
            GUILayout.EndHorizontal();
        }
    }
}
