using System;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI
{
    public static class WorkCard
    {
        private const float TypeIconUnits = 7f;
        private const float ActionUnits = 10f;
        private const float MeterHeightUnits = 2.5f;
        private const float MeterWidthUnits = 24f;
        private const float TeamMarkerUnits = 0.5f;

        public static float ActionWidth(UiStyle style)
        {
            return Mathf.Round(style.FontSize * ActionUnits);
        }

        public static void Draw(
            UiContext context,
            string iconName,
            string title,
            string caption,
            string description,
            StaffRequirement[] requirements,
            Action<float> drawAction,
            Action drawFooterLeft,
            Action drawFooterRight)
        {
            var style = context.Style;
            var gap = Mathf.Round(style.FontSize * 0.75f);
            var innerWidth = context.ContentWidth - style.Card.padding.horizontal;
            var icon = style.Icon(iconName);
            var iconSize = HudLayout.CrispSize(style.FontSize * TypeIconUnits, icon != null ? icon.width : 48);
            var actionWidth = ActionWidth(style);
            var bodyWidth = innerWidth - iconSize - gap;
            var textWidth = Mathf.Max(style.FontSize * 8f, bodyWidth - actionWidth - gap);

            GUILayout.BeginHorizontal(style.Card, GUILayout.Width(context.ContentWidth));

            var iconRect = GUILayoutUtility.GetRect(iconSize, iconSize, GUILayout.Width(iconSize), GUILayout.Height(iconSize));
            GUI.DrawTexture(UiWidgets.Snap(iconRect), icon, ScaleMode.ScaleToFit);
            GUILayout.Space(gap);

            GUILayout.BeginVertical(GUILayout.Width(bodyWidth));
            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical(GUILayout.Width(textWidth));
            GUILayout.Label(title, style.CardNameLabel, GUILayout.Width(textWidth));
            GUILayout.Label(caption.ToUpperInvariant(), style.CardRoleLabel, GUILayout.Width(textWidth));
            GUILayout.Space(style.FontSize * 0.5f);
            UiWidgets.DrawParagraph(description, style.BodyLabel, textWidth);
            GUILayout.Space(style.FontSize);
            DrawTeam(style, requirements);
            GUILayout.EndVertical();

            GUILayout.Space(gap);
            GUILayout.BeginVertical(GUILayout.Width(actionWidth));
            GUILayout.FlexibleSpace();
            drawAction(actionWidth);
            GUILayout.FlexibleSpace();
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            drawFooterLeft?.Invoke();
            GUILayout.FlexibleSpace();
            drawFooterRight();
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
        }

        public static void DrawDifficulty(UiStyle style, int difficulty)
        {
            var ratio = difficulty / (float)Reputation.MaxDifficulty;
            var height = Mathf.Round(style.FontSize * MeterHeightUnits);
            var meterWidth = Mathf.Round(style.FontSize * MeterWidthUnits);

            GUILayout.BeginVertical(GUILayout.Width(meterWidth));
            UiWidgets.DrawMeter(
                style,
                ratio,
                height,
                UiPalette.FatigueColor(ratio),
                Loc.T($"DIFFICULTY {Mathf.RoundToInt(ratio * 100f)}%"));
            GUILayout.EndVertical();
        }

        public static void DrawValue(UiStyle style, string iconName, string value)
        {
            DrawValue(style, style.ValueLabel, iconName, value);
        }

        public static void DrawBigValue(UiStyle style, string iconName, string value)
        {
            DrawValue(style, style.BigValueLabel, iconName, value);
        }

        public static void DrawDuration(UiContext context, WorkItem work)
        {
            GUILayout.Space(context.Style.FontSize);
            DrawValue(context.Style, context.Style.SmallValueLabel, "clock", Loc.T($"~{context.Company.EstimateHours(work)} h"));
        }

        public static void DrawMoney(UiStyle style, long amount)
        {
            DrawValue(style, style.MoneyValueLabel, "money", FormatMoney(amount));
        }

        private static void DrawValue(UiStyle style, GUIStyle labelStyle, string iconName, string value)
        {
            var height = labelStyle.CalcSize(new GUIContent(value)).y;
            var iconSize = Mathf.Round(height * 1.4f);
            var iconRect = GUILayoutUtility.GetRect(iconSize, iconSize, GUILayout.Width(iconSize), GUILayout.Height(iconSize));

            GUI.DrawTexture(UiWidgets.Snap(iconRect), style.Icon(iconName), ScaleMode.ScaleToFit);
            GUILayout.Space(style.FontSize * 0.4f);
            GUILayout.Label(value, labelStyle, GUILayout.ExpandWidth(false), GUILayout.Height(iconSize));
        }

        public static void DrawProgress(UiContext context, WorkItem work, float width)
        {
            var style = context.Style;

            GUILayout.Label(work.IsTimeBased ? Loc.T("AT CLIENT") : Loc.T("IN WORK"), style.MutedCenteredLabel, GUILayout.Width(width));
            UiWidgets.DrawProgress(style, context.Company.LiveProgressRatio(work));
            GUILayout.Label(ProgressNote(work), style.SmallMutedCenteredLabel, GUILayout.Width(width));

            if (UiButton.Layout(new GUIContent("+1 H", style.Icon("coin_gold")), style.Button, GUILayout.Width(width), GUILayout.Height(style.FontSize * 3f)))
            {
                ShopRedirect.Pay(context.Company.Wallet.CanAfford(CurrencyType.GoldCoins, Company.GoldPerSpeedUpHour), () => context.Company.TrySpeedUp(work));
            }

            if (context.Company.CanHalveWithAd(work)
                && UiButton.Layout(new GUIContent(Loc.T("AD: -50% TIME"), style.Icon("ad")), style.Button, GUILayout.Width(width), GUILayout.Height(style.FontSize * 3f)))
            {
                var company = context.Company;
                Ads.AdService.ShowRewarded(() => company.RewardAd(AdPlacement.HalfTime, work));
            }
        }

        private static string ProgressNote(WorkItem work)
        {
            if (work.IsTimeBased)
            {
                return Loc.T($"Back in {work.RemainingHours} h");
            }

            if (!work.IsWaitingForStaff)
            {
                var boost = work.Boosts.Count == 0 ? string.Empty : work.BoostFactor >= 1f ? Loc.T(" (boost)") : Loc.T(" (slowed)");
                return Loc.T($"{work.RemainingHours} h left, {CandidateCard.FormatSpeed(work.TeamSpeed)}{boost}");
            }

            var missing = work.MissingRequirements().Select(requirement => Loc.T(requirement.MinLevel.ToString()) + "+ " + Loc.T(SpecialtyNames.Short(requirement.Specialty)));
            return Loc.T("Paused, needs ") + string.Join(", ", missing);
        }

        public static void DrawMissing(UiContext context, WorkItem work, float width)
        {
            var missing = context.Company.MissingStaff(work);

            if (missing.Count == 0)
            {
                return;
            }

            var names = missing.Select(requirement => Loc.T(requirement.MinLevel.ToString()) + "+ " + Loc.T(SpecialtyNames.Short(requirement.Specialty)));
            GUILayout.Label(Loc.T("Free staff needed: ") + string.Join(", ", names), context.Style.SmallMutedCenteredLabel, GUILayout.Width(width));
        }

        public static bool ActionButton(UiStyle style, string caption, bool enabled, float width)
        {
            GUI.enabled = enabled;
            var clicked = UiButton.Layout(caption, style.Button, GUILayout.Width(width));
            GUI.enabled = true;
            return clicked && enabled;
        }

        public static string FormatMoney(long amount)
        {
            return "$" + amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static void DrawTeam(UiStyle style, StaffRequirement[] requirements)
        {
            var lineHeight = style.ValueLabel.CalcSize(new GUIContent("A")).y;
            var marker = Mathf.Round(style.FontSize * TeamMarkerUnits);
            var gap = Mathf.Round(style.FontSize * 0.5f);
            var specialtyWidth = requirements
                .Select(requirement => style.ValueLabel.CalcSize(new GUIContent(Loc.T(SpecialtyNames.Short(requirement.Specialty)))).x)
                .DefaultIfEmpty(0f)
                .Max();

            GUILayout.Label(Loc.T($"TEAM ({requirements.Length})"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.5f);

            foreach (var requirement in requirements)
            {
                var levelColor = UiPalette.LevelColor(requirement.MinLevel);

                GUILayout.BeginHorizontal(GUILayout.Height(lineHeight));

                var markerArea = GUILayoutUtility.GetRect(marker, lineHeight, GUILayout.Width(marker), GUILayout.Height(lineHeight));
                var previousColor = GUI.color;
                GUI.color = levelColor;
                GUI.Box(UiWidgets.Snap(new Rect(markerArea.x, markerArea.center.y - marker / 2f, marker, marker)), GUIContent.none, style.MeterFill);
                GUI.color = previousColor;

                GUILayout.Space(gap);
                GUILayout.Label(Loc.T(SpecialtyNames.Short(requirement.Specialty)), style.ValueLabel, GUILayout.Width(specialtyWidth), GUILayout.Height(lineHeight));
                GUILayout.Space(gap * 2f);

                var levelStyle = style.ValueLabel;
                var previousText = levelStyle.normal.textColor;
                levelStyle.normal.textColor = levelColor;
                GUILayout.Label($"{requirement.MinLevel}+", levelStyle, GUILayout.ExpandWidth(false), GUILayout.Height(lineHeight));
                levelStyle.normal.textColor = previousText;

                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                GUILayout.Space(style.FontSize * 0.4f);
            }
        }
    }
}
