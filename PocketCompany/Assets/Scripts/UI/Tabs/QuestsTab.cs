using System.Globalization;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Business.Quests;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class QuestsTab : ITab
    {
        private const int VisibleQuests = 8;
        private const float MeterUnits = 1.6f;
        private const float ButtonUnits = 9f;
        private const float ButtonHeightUnits = 3f;

        private static readonly Color DoneColor = new(0.36f, 0.88f, 0.54f, 1f);
        private static readonly Color ProgressColor = new(0.37f, 0.62f, 0.95f, 1f);

        public string Title => Loc.T("Tasks");

        public string IconName => "quests";

        public void Draw(UiContext context)
        {
            var style = context.Style;
            var company = context.Company;
            var claimed = QuestCatalog.All.Count(company.IsClaimed);
            var open = QuestCatalog.All.Where(quest => !company.IsClaimed(quest)).Take(VisibleQuests).ToArray();

            GUILayout.Label(Loc.T($"Completed {claimed} of {QuestCatalog.All.Count}. Finish tasks to get money and XP for company levels."), style.SmallMutedLabel);
            GUILayout.Space(style.FontSize * 0.75f);

            if (open.Length == 0)
            {
                GUILayout.Label(Loc.T("All tasks are done. You are a real tycoon!"), style.MutedCenteredLabel);
                return;
            }

            foreach (var quest in open.OrderByDescending(company.CanClaim))
            {
                DrawQuest(context, quest);
                GUILayout.Space(style.FontSize * 0.5f);
            }

            if (QuestCatalog.All.Count - claimed > VisibleQuests)
            {
                GUILayout.Label(Loc.T("More tasks unlock as you finish these."), style.SmallMutedCenteredLabel);
            }
        }

        private static void DrawQuest(UiContext context, Quest quest)
        {
            var style = context.Style;
            var company = context.Company;
            var done = company.CanClaim(quest);
            var progress = company.QuestProgress(quest);
            var ratio = quest.Target == 0 ? 1f : progress / (float)quest.Target;
            var buttonWidth = style.FontSize * ButtonUnits;

            GUILayout.BeginHorizontal(style.Card);
            GUILayout.BeginVertical();
            GUILayout.Label(Loc.T(quest.Title), style.CardNameLabel);
            GUILayout.Label(Loc.T(quest.Description), style.SmallMutedLabel);
            GUILayout.Space(style.FontSize * 0.3f);
            UiWidgets.DrawMeter(style, ratio, style.FontSize * MeterUnits, done ? DoneColor : ProgressColor, ProgressCaption(quest, progress));
            GUILayout.Space(style.FontSize * 0.3f);
            GUILayout.Label(Reward(quest), style.GoldValueLabel);
            GUILayout.EndVertical();
            GUILayout.Space(style.FontSize * 0.75f);
            GUILayout.BeginVertical(GUILayout.Width(buttonWidth));
            GUILayout.FlexibleSpace();
            GUI.enabled = done;

            var clicked = UiButton.Layout(done ? Loc.T("CLAIM") : Loc.T("IN PROGRESS"), done ? style.SelectedButton : style.Button, GUILayout.Width(buttonWidth), GUILayout.Height(style.FontSize * ButtonHeightUnits));
            var buttonRect = GUILayoutUtility.GetLastRect();

            if (clicked && done && company.TryClaimQuest(quest, out var payout) && payout != null)
            {
                CompletionPopup.RequestBurst(GUIUtility.GUIToScreenPoint(buttonRect.center), payout);
            }

            GUI.enabled = true;
            GUILayout.FlexibleSpace();
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
        }

        private static string ProgressCaption(Quest quest, long progress)
        {
            return quest.Target >= 1000
                ? $"{WorkCard.FormatMoney(progress)} / {WorkCard.FormatMoney(quest.Target)}"
                : $"{progress} / {quest.Target}";
        }

        private static string Reward(Quest quest)
        {
            var money = quest.Money > 0 ? WorkCard.FormatMoney(quest.Money) : string.Empty;
            var xp = quest.Experience > 0 ? Loc.T($"{quest.Experience} XP") : string.Empty;
            var gold = quest.Gold > 0 ? Loc.T($"{quest.Gold} gold") : string.Empty;
            return Loc.T("Reward: ") + string.Join(" + ", new[] { money, gold, xp }.Where(part => part.Length > 0));
        }
    }
}
