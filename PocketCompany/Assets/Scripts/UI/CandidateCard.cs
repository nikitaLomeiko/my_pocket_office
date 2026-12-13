using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI
{
    public static class CandidateCard
    {
        private const int AvatarBaseSize = 64;
        private const float PhotoPaddingUnits = 0.4f;
        private const float AvatarWidthRatio = 0.75f;
        private const float FatigueMeterUnits = 2f;

        private static readonly Color SelectedTint = new(0.55f, 1f, 1f, 1f);

        public static bool Draw(UiContext context, Employee candidate, float width, float minHeight, bool selected)
        {
            var style = context.Style;
            var innerWidth = width - style.Card.padding.horizontal;
            var previousBackground = GUI.backgroundColor;

            GUI.backgroundColor = selected ? SelectedTint : previousBackground;
            GUILayout.BeginVertical(style.Card, GUILayout.Width(width), GUILayout.MinHeight(minHeight));
            GUI.backgroundColor = previousBackground;

            DrawLevelBadge(style, candidate.Level);
            DrawPhoto(style, candidate, innerWidth);
            DrawIdentity(style, candidate, innerWidth);

            GUILayout.Space(style.FontSize);
            GUILayout.FlexibleSpace();
            DrawDetailRow(style, Loc.T("Salary:"), Loc.T($"${candidate.DailyWage}/day"), innerWidth);
            DrawDetailRow(style, Loc.T("Signing fee:"), $"${candidate.HireCost}", innerWidth);

            GUILayout.EndVertical();

            var cardRect = GUILayoutUtility.GetLastRect();
            return UiButton.Draw(cardRect, GUIContent.none, GUIStyle.none);
        }

        public static void DrawDetails(UiContext context, Employee candidate, float width, bool showHireCost = true)
        {
            var style = context.Style;
            var avatarSize = HudLayout.CrispSize(style.FontSize * 5f, AvatarBaseSize);
            var gap = style.FontSize * 0.75f;
            var textWidth = width - avatarSize - gap;

            GUILayout.BeginHorizontal();
            UiWidgets.DrawBreathingAvatar(avatarSize, candidate.AvatarName, candidate.Name);
            GUILayout.Space(gap);
            GUILayout.BeginVertical(GUILayout.Width(textWidth));
            DrawLevelBadgeLeft(style, candidate.Level);
            GUILayout.Label(candidate.Name, style.CardNameLabel, GUILayout.Width(textWidth));
            DrawRole(candidate, () => GUILayout.Label(Loc.T(candidate.Role), style.CardRoleLabel, GUILayout.Width(textWidth)), style.CardRoleLabel);
            GUILayout.Label($"{candidate.Age} y.o.", style.CardRoleLabel, GUILayout.Width(textWidth));
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();

            GUILayout.Space(style.FontSize);
            GUILayout.Label(Loc.T("ABOUT"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.4f);
            UiWidgets.DrawParagraph(Loc.T(candidate.Bio), style.BodyLabel, width);
            GUILayout.Space(style.FontSize);

            if (candidate.IsSick)
            {
                DrawDetailRow(style, Loc.T("Sick:"), Loc.T($"{candidate.SickReason}, {Mathf.CeilToInt(candidate.SickHours)} h left"), width);
            }

            DrawDetailRow(style, Loc.T("Character:"), Loc.T(candidate.Trait.ToString()), width);
            GUILayout.Label(TraitDescription(candidate.Trait), style.CardRoleLabel, GUILayout.Width(width));
            GUILayout.Space(style.FontSize * 0.5f);
            DrawDetailRow(style, Loc.T("Experience:"), FormatYears(candidate.ExperienceYears), width);
            DrawDetailRow(style, Loc.T("Work speed:"), FormatSpeed(showHireCost ? candidate.Skill : candidate.Speed), width);
            DrawDetailRow(style, Loc.T("Salary:"), Loc.T($"${candidate.DailyWage}/day"), width);

            if (showHireCost)
            {
                DrawDetailRow(style, Loc.T("Signing fee:"), $"${candidate.HireCost}", width);
            }

            GUILayout.Space(style.FontSize * 0.5f);
            GUILayout.Label(Loc.T("FATIGUE"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.25f);
            UiWidgets.DrawMeter(
                style,
                candidate.FatigueRatio,
                style.FontSize * FatigueMeterUnits,
                UiPalette.FatigueColor(candidate.FatigueRatio),
                $"{candidate.Fatigue}%");

            if (!showHireCost)
            {
                DrawGrowth(style, candidate);
            }
        }

        public static string FormatSpeed(float speed)
        {
            return "x" + speed.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        }

        public static string GrowthCaption(Employee employee)
        {
            return EmployeeLevelRules.IsTop(employee.Level)
                ? Loc.T("Max grade")
                : Loc.T($"Exp {Mathf.FloorToInt(employee.ExperienceRatio * 100f)}% to {employee.Level + 1}");
        }

        private static void DrawGrowth(UiStyle style, Employee employee)
        {
            var top = EmployeeLevelRules.IsTop(employee.Level);
            var caption = GrowthCaption(employee);

            GUILayout.Space(style.FontSize * 0.5f);
            GUILayout.Label(top ? Loc.T("EXPERIENCE") : Loc.T($"EXPERIENCE TO {(employee.Level + 1).ToString().ToUpperInvariant()}"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.25f);
            UiWidgets.DrawMeter(
                style,
                employee.ExperienceRatio,
                style.FontSize * FatigueMeterUnits,
                UiPalette.LevelColor(employee.Level),
                caption);
        }

        public static void DrawHireButton(UiContext context, Employee candidate, Rect rect)
        {
            Spotlight.Mark("hire_button", rect);

            var style = context.Style;
            var canAfford = context.Company.Wallet.CanAfford(CurrencyType.Dollars, candidate.HireCost);
            var hasDesk = context.Company.HasFreeWorkstation();
            GUI.enabled = hasDesk;

            var caption = !hasDesk ? Loc.T("NO FREE WORKPLACE") : canAfford ? Loc.T($"HIRE ${candidate.HireCost}") : Loc.T("NOT ENOUGH $");

            if (UiButton.Draw(rect, caption, style.Button) && hasDesk)
            {
                ShopRedirect.Pay(canAfford, () => context.Company.TryHire(candidate));
            }

            GUI.enabled = true;
        }

        private static void DrawRole(Employee candidate, System.Action draw, params GUIStyle[] roleStyles)
        {
            var color = UiPalette.SpecialtyColor(candidate.Specialty);
            var previous = new Color[roleStyles.Length];

            for (var i = 0; i < roleStyles.Length; i++)
            {
                previous[i] = roleStyles[i].normal.textColor;
                roleStyles[i].normal.textColor = color;
            }

            draw();

            for (var i = 0; i < roleStyles.Length; i++)
            {
                roleStyles[i].normal.textColor = previous[i];
            }
        }

        private static void DrawLevelBadgeLeft(UiStyle style, EmployeeLevel level)
        {
            var previousAlignment = style.BadgeLabel.alignment;
            style.BadgeLabel.alignment = TextAnchor.MiddleLeft;
            DrawLevelBadge(style, level);
            style.BadgeLabel.alignment = previousAlignment;
        }

        private static string TraitDescription(CharacterTrait trait)
        {
            return trait switch
            {
                CharacterTrait.Calm => Loc.T("Keeps a cool head under pressure."),
                CharacterTrait.Ambitious => Loc.T("Wants to grow fast and take on bigger tasks."),
                CharacterTrait.Perfectionist => Loc.T("Polishes every detail, sometimes too long."),
                CharacterTrait.Friendly => Loc.T("Gets along with everyone in the team."),
                CharacterTrait.Lazy => Loc.T("Does the job, but never a minute more."),
                CharacterTrait.Grumpy => Loc.T("Great work, short temper."),
                _ => string.Empty
            };
        }

        private static void DrawLevelBadge(UiStyle style, EmployeeLevel level)
        {
            style.BadgeLabel.normal.textColor = UiPalette.LevelColor(level);
            GUILayout.Label(Loc.Upper(level.ToString()), style.BadgeLabel);
        }

        private static void DrawPhoto(UiStyle style, Employee candidate, float innerWidth)
        {
            var padding = Mathf.Round(style.FontSize * PhotoPaddingUnits);
            var avatarSize = HudLayout.CrispSize((innerWidth - padding * 2f) * AvatarWidthRatio, AvatarBaseSize);
            var frameHeight = avatarSize + padding * 2f;

            var frame = UiWidgets.Snap(GUILayoutUtility.GetRect(innerWidth, frameHeight, GUILayout.ExpandWidth(true)));
            var avatar = UiWidgets.Snap(new Rect(frame.center.x - avatarSize / 2f, frame.y + padding, avatarSize, avatarSize));

            GUI.Box(frame, GUIContent.none, style.PhotoFrame);
            AvatarLibrary.DrawBreathing(avatar, candidate.AvatarName, candidate.Name);
        }

        private static void DrawIdentity(UiStyle style, Employee candidate, float innerWidth)
        {
            var ageValue = new GUIContent(candidate.Age.ToString());
            var ageCaption = new GUIContent("y.o.");
            var ageValueWidth = style.CardAgeLabel.CalcSize(ageValue).x;
            var ageCaptionWidth = style.CardAgeCaption.CalcSize(ageCaption).x;
            var ageGap = style.FontSize * 0.25f;
            var ageWidth = ageValueWidth + ageGap + ageCaptionWidth;
            var gap = style.FontSize * 0.4f;
            var textWidth = innerWidth - ageWidth - gap;

            GUILayout.Space(style.FontSize * 0.5f);
            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical(GUILayout.Width(textWidth));
            DrawWrapped(candidate.Name, textWidth, style.CardNameLabel, style.CardNameSmallLabel, style.CardNameTinyLabel);
            DrawRole(
                candidate,
                () => DrawWrapped(Loc.T(candidate.Role), textWidth, style.CardRoleLabel, style.CardRoleSmallLabel, style.CardRoleTinyLabel),
                style.CardRoleLabel,
                style.CardRoleSmallLabel,
                style.CardRoleTinyLabel);
            GUILayout.EndVertical();

            GUILayout.Space(gap);

            GUILayout.BeginHorizontal(GUILayout.Width(ageWidth));
            GUILayout.Label(ageValue, style.CardAgeLabel, GUILayout.Width(ageValueWidth));
            GUILayout.Space(ageGap);
            GUILayout.Label(ageCaption, style.CardAgeCaption, GUILayout.Width(ageCaptionWidth), GUILayout.Height(style.CardAgeLabel.CalcSize(ageValue).y));
            GUILayout.EndHorizontal();

            GUILayout.EndHorizontal();
        }

        private static void DrawWrapped(string text, float width, params GUIStyle[] stylesBySize)
        {
            var labelStyle = stylesBySize[stylesBySize.Length - 1];

            foreach (var candidateStyle in stylesBySize)
            {
                if (LongestWordWidth(text, candidateStyle) <= width)
                {
                    labelStyle = candidateStyle;
                    break;
                }
            }

            GUILayout.Label(text, labelStyle, GUILayout.Width(width));
        }

        private static float LongestWordWidth(string text, GUIStyle labelStyle)
        {
            var widest = 0f;

            foreach (var word in text.Split(' '))
            {
                widest = Mathf.Max(widest, labelStyle.CalcSize(new GUIContent(word)).x);
            }

            return widest;
        }

        private static void DrawDetailRow(UiStyle style, string caption, string value, float innerWidth)
        {
            var captionContent = new GUIContent(caption);
            var valueContent = new GUIContent(value);
            var gap = style.FontSize * 0.5f;

            if (TryDrawInline(style.MutedLabel, style.ValueLabel, captionContent, valueContent, gap, innerWidth))
            {
                return;
            }

            if (TryDrawInline(style.SmallMutedLabel, style.SmallValueLabel, captionContent, valueContent, gap, innerWidth))
            {
                return;
            }

            GUILayout.Label(captionContent, style.SmallMutedLabel);
            GUILayout.Label(valueContent, style.Label);
        }

        private static bool TryDrawInline(
            GUIStyle captionStyle,
            GUIStyle valueStyle,
            GUIContent caption,
            GUIContent value,
            float gap,
            float innerWidth)
        {
            var captionWidth = captionStyle.CalcSize(caption).x;
            var valueWidth = valueStyle.CalcSize(value).x;

            if (captionWidth + gap + valueWidth > innerWidth)
            {
                return false;
            }

            GUILayout.BeginHorizontal();
            GUILayout.Label(caption, captionStyle, GUILayout.Width(captionWidth));
            GUILayout.Space(gap);
            GUILayout.Label(value, valueStyle, GUILayout.Width(valueWidth));
            GUILayout.EndHorizontal();
            return true;
        }

        private static string FormatYears(int years)
        {
            return years switch
            {
                0 => Loc.T("None"),
                1 => Loc.T("1 yr"),
                _ => Loc.T($"{years} yrs")
            };
        }
    }
}
