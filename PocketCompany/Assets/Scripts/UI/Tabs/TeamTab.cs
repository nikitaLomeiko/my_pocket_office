using System.Linq;
using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class TeamTab : IPanelTab
    {
        private const float ListShare = 0.58f;
        private const float GapUnits = 0.5f;
        private const float HeaderUnits = 4f;
        private const float HeaderPaddingUnits = 1.2f;
        private const float LineGapUnits = 0.3f;
        private const float PlateUnits = 6f;
        private const float FireButtonUnits = 6f;
        private const float MeterUnits = 1.4f;
        private const float IdleAlpha = 0.55f;
        private const float SleepCycleSeconds = 2.4f;
        private const int SleepLetters = 3;
        private const float BonusButtonPaddingUnits = 1.6f;
        private const float BonusOptionUnits = 15f;
        private const int BonusArtBase = 48;
        private const float BonusArtUnits = 6f;
        private const float BonusPayUnits = 3f;
        private const float BonusFeedbackSeconds = 2.5f;

        private static readonly BonusTier[] BonusTiers = { BonusTier.Small, BonusTier.Medium, BonusTier.Large };

        private static readonly Color SelectedTint = new(0.55f, 1f, 1f, 1f);
        private static readonly Color SleepColor = new(0.8f, 0.9f, 1f, 1f);
        private static readonly Color ReliefColor = new(0.36f, 0.88f, 0.54f, 1f);

        private Employee _selected;
        private Employee _confirmFire;
        private Vector2 _listScroll;
        private Vector2 _detailsScroll;
        private float _listDrag;
        private float _detailsDrag;
        private bool _bonusOpen;
        private string _bonusFeedback;
        private float _bonusFeedbackTime = float.NegativeInfinity;

        public string Title => Loc.T("Team");

        public string IconName => "tab_team";

        public void Draw(UiContext context)
        {
            DrawPanel(context, new Rect(0f, 0f, context.ContentWidth, Screen.height));
        }

        public void DrawPanel(UiContext context, Rect body)
        {
            var style = context.Style;
            var gap = style.FontSize * GapUnits;
            var headerHeight = Mathf.Round(style.FontSize * HeaderUnits);
            var employees = context.Company.Employees
                .OrderByDescending(employee => employee.Level)
                .ThenBy(employee => employee.Name)
                .ToArray();

            DrawPayroll(context, new Rect(body.x, body.y, body.width, headerHeight), employees);

            var contentTop = body.y + headerHeight + gap;
            var content = new Rect(body.x, contentTop, body.width, body.yMax - contentTop);

            if (employees.Length == 0)
            {
                GUI.Label(content, Loc.T("No employees yet. Hire someone in the Hire tab."), style.MutedCenteredLabel);
                return;
            }

            if (_bonusOpen)
            {
                DrawBonusPicker(context, content);
                return;
            }

            if (_selected == null || !employees.Contains(_selected))
            {
                _selected = employees[0];
                _detailsScroll = Vector2.zero;
            }

            var listWidth = Mathf.Round(content.width * ListShare);
            var listRect = new Rect(content.x, content.y, listWidth, content.height);
            var detailsRect = new Rect(listRect.xMax + gap, content.y, content.width - listWidth - gap, content.height);

            DrawList(context, listRect, employees, gap);
            DrawDetails(context, detailsRect, _selected);
        }

        private void DrawPayroll(UiContext context, Rect area, Employee[] employees)
        {
            var style = context.Style;
            var total = employees.Sum(employee => employee.DailyWage);
            var caption = new GUIContent(Loc.T("PAYROLL"));
            var value = new GUIContent(Loc.T($"${total} / day"));
            var count = new GUIContent(employees.Length == 1 ? Loc.T("1 employee") : Loc.T($"{employees.Length} employees"));
            var padding = Mathf.Round(style.FontSize * HeaderPaddingUnits);
            var gap = style.FontSize;
            var captionSize = style.MutedLabel.CalcSize(caption);
            var valueSize = style.BigValueLabel.CalcSize(value);
            var countSize = style.MutedLabel.CalcSize(count);
            var left = area.x + padding;
            var buttonContent = new GUIContent(_bonusOpen ? Loc.T("CLOSE") : Loc.T("PAY BONUS"));
            var buttonHeight = Mathf.Round(area.height - padding);
            var buttonWidth = Mathf.Round(style.Button.CalcSize(buttonContent).x + style.FontSize * BonusButtonPaddingUnits + (_bonusOpen ? 0f : buttonHeight));
            var button = UiWidgets.Snap(new Rect(area.xMax - padding / 2f - buttonWidth, area.center.y - buttonHeight / 2f, buttonWidth, buttonHeight));

            GUI.Box(area, GUIContent.none, style.Card);
            GUI.Label(Centered(area, left, captionSize), caption, style.MutedLabel);
            GUI.Label(Centered(area, left + captionSize.x + gap, valueSize), value, style.BigValueLabel);
            GUI.Label(Centered(area, button.x - gap - countSize.x, countSize), count, style.MutedLabel);

            GUI.enabled = employees.Length > 0;

            var drawn = _bonusOpen ? buttonContent : new GUIContent(buttonContent.text, style.Icon("bonus_medium"));

            if (!_bonusOpen)
            {
                Spotlight.Mark("bonus_button", button);
            }

            if (UiButton.Draw(button, drawn, _bonusOpen ? style.SelectedButton : style.Button))
            {
                _bonusOpen = !_bonusOpen;
                _bonusFeedback = null;
            }

            GUI.enabled = true;
        }

        private void DrawBonusPicker(UiContext context, Rect area)
        {
            var style = context.Style;
            var company = context.Company;
            var gap = style.FontSize;
            var title = new GUIContent(Loc.T("TEAM BONUS"));
            var hint = new GUIContent(Loc.T("Every employee gets it. Pick how generous you want to be."));
            var titleHeight = style.CardNameLabel.CalcHeight(title, area.width);
            var hintHeight = style.MutedCenteredLabel.CalcHeight(hint, area.width - gap * 2f);
            var optionWidth = Mathf.Min(Mathf.Round(style.FontSize * BonusOptionUnits), (area.width - gap * 4f) / BonusTiers.Length);
            var optionHeight = BonusOptionHeight(style, optionWidth);
            var rowWidth = optionWidth * BonusTiers.Length + gap * (BonusTiers.Length - 1);
            var y = area.y + gap;

            GUI.Box(area, GUIContent.none, style.Card);
            GUI.Label(new Rect(area.x, y, area.width, titleHeight), title, style.CenteredLabel);
            y += titleHeight + gap * 0.3f;
            GUI.Label(new Rect(area.x + gap, y, area.width - gap * 2f, hintHeight), hint, style.MutedCenteredLabel);
            y += hintHeight + gap;

            for (var i = 0; i < BonusTiers.Length; i++)
            {
                var rect = UiWidgets.Snap(new Rect(area.center.x - rowWidth / 2f + i * (optionWidth + gap), y, optionWidth, optionHeight));
                DrawBonusOption(context, rect, BonusTiers[i]);
            }

            y += optionHeight + gap;

            var averageFatigue = company.Employees.Count == 0 ? 0f : company.Employees.Average(employee => employee.FatigueValue);
            var status = Time.unscaledTime - _bonusFeedbackTime < BonusFeedbackSeconds && _bonusFeedback != null
                ? _bonusFeedback
                : Loc.T($"Average team fatigue: {Mathf.RoundToInt(averageFatigue)}%");

            GUI.Label(new Rect(area.x, y, area.width, style.FontSize * 2f), status, style.MutedCenteredLabel);
        }

        private static float BonusArtSize(UiStyle style, float optionWidth)
        {
            return HudLayout.CrispSize(Mathf.Min(style.FontSize * BonusArtUnits, optionWidth * 0.6f), BonusArtBase);
        }

        private static float BonusOptionHeight(UiStyle style, float optionWidth)
        {
            var padding = style.Card.padding.vertical;
            var line = style.CardNameLabel.CalcSize(new GUIContent("M")).y;
            var small = style.SmallMutedCenteredLabel.CalcSize(new GUIContent("M")).y;
            var gap = style.FontSize * 0.5f;

            return Mathf.Round(padding + BonusArtSize(style, optionWidth) + gap + line + small * 2f + gap + style.FontSize * BonusPayUnits);
        }

        private void DrawBonusOption(UiContext context, Rect rect, BonusTier tier)
        {
            var style = context.Style;
            var company = context.Company;
            var cost = company.BonusCost(tier);
            var relief = StaffRules.BonusRelief(tier);
            var canAfford = company.Wallet.CanAfford(CurrencyType.Dollars, cost);
            var padding = style.Card.padding;
            var inner = new Rect(rect.x + padding.left, rect.y + padding.top, rect.width - padding.horizontal, rect.height - padding.vertical);
            var gap = style.FontSize * 0.5f;
            var artSize = BonusArtSize(style, rect.width);
            var art = style.Icon($"bonus_{tier.ToString().ToLowerInvariant()}");
            var name = new GUIContent(BonusName(tier));
            var nameHeight = style.CardNameLabel.CalcSize(name).y;
            var smallHeight = style.SmallMutedCenteredLabel.CalcSize(new GUIContent("M")).y;
            var y = inner.y;

            GUI.Box(rect, GUIContent.none, style.Card);

            if (tier == BonusTier.Small)
            {
                Spotlight.Mark("bonus_small", rect);
            }

            if (art != null)
            {
                GUI.DrawTexture(UiWidgets.Snap(new Rect(inner.center.x - artSize / 2f, y, artSize, artSize)), art, ScaleMode.ScaleToFit);
            }

            y += artSize + gap;

            var nameAlignment = style.CardNameLabel.alignment;
            style.CardNameLabel.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(inner.x, y, inner.width, nameHeight), name, style.CardNameLabel);
            style.CardNameLabel.alignment = nameAlignment;
            y += nameHeight;

            var previous = style.SmallCenteredLabel.normal.textColor;
            style.SmallCenteredLabel.normal.textColor = ReliefColor;
            GUI.Label(new Rect(inner.x, y, inner.width, smallHeight), Loc.T($"-{relief}% fatigue"), style.SmallCenteredLabel);
            style.SmallCenteredLabel.normal.textColor = previous;
            y += smallHeight;
            GUI.Label(new Rect(inner.x, y, inner.width, smallHeight), BonusDays(tier), style.SmallMutedCenteredLabel);
            y += smallHeight + gap;

            var button = UiWidgets.Snap(new Rect(inner.x, y, inner.width, inner.yMax - y));
            

            if (UiButton.Draw(button, new GUIContent(WorkCard.FormatMoney(cost), style.Icon("money")), style.Button))
            {
                if (!canAfford)
                {
                    ShopRedirect.Request();
                }
                else
                {
                    _bonusFeedback = company.TryPayBonus(tier)
                        ? Loc.T($"Bonus paid! Fatigue -{relief}% for everyone")
                        : Loc.T("Not enough money");
                    _bonusFeedbackTime = Time.unscaledTime;
                }
            }

            GUI.enabled = true;
        }

        private static string BonusName(BonusTier tier)
        {
            return tier switch
            {
                BonusTier.Small => Loc.T("COINS"),
                BonusTier.Medium => Loc.T("CASH"),
                _ => Loc.T("BIG BAG")
            };
        }

        private static string BonusDays(BonusTier tier)
        {
            return tier switch
            {
                BonusTier.Small => Loc.T("1 day of salaries"),
                BonusTier.Medium => Loc.T("3 days of salaries"),
                _ => Loc.T("7 days of salaries")
            };
        }

        private static Rect Centered(Rect area, float x, Vector2 size)
        {
            return UiWidgets.Snap(new Rect(x, area.center.y - size.y / 2f, size.x, size.y));
        }

        private void DrawList(UiContext context, Rect area, Employee[] employees, float gap)
        {
            var style = context.Style;

            UiWidgets.DragScroll(area, ref _listScroll, ref _listDrag, style);
            GUILayout.BeginArea(area);
            _listScroll = GUILayout.BeginScrollView(_listScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(area.width));

            for (var i = 0; i < employees.Length; i++)
            {
                if (i > 0)
                {
                    GUILayout.Space(gap);
                }

                var plateHeight = PlateHeight(style, employees[i], area.width);
                var rect = GUILayoutUtility.GetRect(area.width, plateHeight, GUILayout.Width(area.width), GUILayout.Height(plateHeight));
                DrawPlate(context, rect, employees[i]);
            }

            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _listScroll.x = 0f;
        }

        private static float AvatarSize(UiStyle style)
        {
            return Mathf.Round(style.FontSize * PlateUnits) - style.Card.padding.vertical;
        }

        private static float TextWidth(UiStyle style, float plateWidth)
        {
            var gap = style.FontSize * 0.6f;
            var fireWidth = Mathf.Round(style.FontSize * FireButtonUnits);
            return plateWidth - style.Card.padding.horizontal - AvatarSize(style) - fireWidth - gap * 2f;
        }

        private static float PlateHeight(UiStyle style, Employee employee, float plateWidth)
        {
            var content = Mathf.Max(AvatarSize(style), IdentityHeight(style, employee, TextWidth(style, plateWidth)));
            return Mathf.Ceil(content + style.Card.padding.vertical);
        }

        private void DrawPlate(UiContext context, Rect rect, Employee employee)
        {
            var style = context.Style;
            var padding = style.Card.padding;
            var inner = new Rect(rect.x + padding.left, rect.y + padding.top, rect.width - padding.horizontal, rect.height - padding.vertical);
            var gap = style.FontSize * 0.6f;
            var avatarSize = AvatarSize(style);
            var fireWidth = Mathf.Round(style.FontSize * FireButtonUnits);
            var avatarRect = UiWidgets.Snap(new Rect(inner.x, inner.y, avatarSize, avatarSize));
            var fireRect = UiWidgets.Snap(new Rect(inner.xMax - fireWidth, inner.y, fireWidth, style.FontSize * 2.8f));
            var textWidth = TextWidth(style, rect.width);
            var textHeight = IdentityHeight(style, employee, textWidth);
            var textRect = new Rect(avatarRect.xMax + gap, inner.y, textWidth, textHeight);
            var idle = !employee.IsBusy;
            var previousColor = GUI.color;
            var previousBackground = GUI.backgroundColor;

            GUI.color = new Color(1f, 1f, 1f, idle ? IdleAlpha : 1f);
            GUI.backgroundColor = employee == _selected ? SelectedTint : previousBackground;
            GUI.Box(rect, GUIContent.none, style.Card);
            GUI.backgroundColor = previousBackground;

            GUI.Box(avatarRect, GUIContent.none, style.PhotoFrame);
            AvatarLibrary.DrawBreathing(avatarRect, employee.AvatarName, employee.Name);
            DrawIdentity(style, textRect, employee, context.Company);
            GUI.color = previousColor;

            if (idle)
            {
                DrawSleep(style, avatarRect, employee.Name);
            }

            DrawFireButton(context, fireRect, employee);

            if (UiButton.Draw(rect, GUIContent.none, GUIStyle.none) && _selected != employee)
            {
                _selected = employee;
                _confirmFire = null;
                _detailsScroll = Vector2.zero;
            }
        }

        private static float IdentityHeight(UiStyle style, Employee employee, float width)
        {
            var lineGap = style.FontSize * LineGapUnits;
            var roleStyle = RoleStyle(style, employee, width);

            return Mathf.Max(
                    style.CardNameLabel.CalcHeight(new GUIContent(employee.Name), NameWidth(style, employee, width)),
                    style.BadgeLabel.CalcSize(LevelContent(employee)).y)
                + roleStyle.CalcHeight(new GUIContent(Loc.T(employee.Role)), width)
                + SalaryHeight(style)
                + Mathf.Round(style.FontSize * MeterUnits) * 2f
                + lineGap * 4f;
        }

        private static GUIContent LevelContent(Employee employee)
        {
            return new GUIContent(Loc.Upper(employee.Level.ToString()));
        }

        private static float NameWidth(UiStyle style, Employee employee, float width)
        {
            return width - style.BadgeLabel.CalcSize(LevelContent(employee)).x - style.FontSize * 0.5f;
        }

        private static GUIStyle RoleStyle(UiStyle style, Employee employee, float width)
        {
            var role = new GUIContent(Loc.T(employee.Role));

            foreach (var candidate in new[] { style.CardRoleLabel, style.CardRoleSmallLabel, style.CardRoleTinyLabel })
            {
                if (candidate.CalcSize(role).x <= width)
                {
                    return candidate;
                }
            }

            return style.CardRoleTinyLabel;
        }

        private static float SalaryHeight(UiStyle style)
        {
            return style.ValueLabel.CalcSize(new GUIContent("$0")).y;
        }

        private static readonly Color HeroTimeColor = new(1f, 0.84f, 0.3f, 1f);

        private static void DrawIdentity(UiStyle style, Rect area, Employee employee, Company company)
        {
            var lineGap = style.FontSize * LineGapUnits;
            var name = new GUIContent(employee.Name);
            var role = new GUIContent(Loc.T(employee.Role));
            var level = LevelContent(employee);
            var roleStyle = RoleStyle(style, employee, area.width);
            var nameWidth = NameWidth(style, employee, area.width);
            var nameHeight = style.CardNameLabel.CalcHeight(name, nameWidth);
            var roleHeight = roleStyle.CalcHeight(role, area.width);
            var levelSize = style.BadgeLabel.CalcSize(level);
            var y = area.y;

            GUI.Label(new Rect(area.x, y, nameWidth, nameHeight), name, style.CardNameLabel);

            var badgeAlignment = style.BadgeLabel.alignment;
            style.BadgeLabel.alignment = TextAnchor.UpperRight;
            style.BadgeLabel.normal.textColor = UiPalette.LevelColor(employee.Level);
            GUI.Label(new Rect(area.xMax - levelSize.x, y, levelSize.x, levelSize.y), level, style.BadgeLabel);
            style.BadgeLabel.alignment = badgeAlignment;
            y += Mathf.Max(nameHeight, levelSize.y) + lineGap;

            var roleColor = roleStyle.normal.textColor;
            roleStyle.normal.textColor = UiPalette.SpecialtyColor(employee.Specialty);
            GUI.Label(new Rect(area.x, y, area.width, roleHeight), role, roleStyle);
            roleStyle.normal.textColor = roleColor;
            y += roleHeight + lineGap;

            DrawSalary(style, new Rect(area.x, y, area.width, SalaryHeight(style)), employee);
            y += SalaryHeight(style) + lineGap;

            var meterRect = UiWidgets.Snap(new Rect(area.x, y, area.width, Mathf.Round(style.FontSize * MeterUnits)));
            UiWidgets.DrawMeter(
                style,
                meterRect,
                employee.IsSuper ? company.SuperTimeRatio : employee.FatigueRatio,
                employee.IsSuper ? HeroTimeColor : UiPalette.FatigueColor(employee.FatigueRatio),
                employee.IsSuper ? company.SuperTimeCaption : Loc.T($"Fatigue {employee.Fatigue}%"));

            var growthRect = UiWidgets.Snap(new Rect(area.x, meterRect.yMax + lineGap, area.width, meterRect.height));
            UiWidgets.DrawMeter(
                style,
                growthRect,
                employee.ExperienceRatio,
                UiPalette.LevelColor(employee.Level),
                CandidateCard.GrowthCaption(employee));
        }

        private static void DrawSalary(UiStyle style, Rect area, Employee employee)
        {
            var caption = new GUIContent(Loc.T("Salary"));
            var value = new GUIContent(Loc.T($"${employee.DailyWage}/day"));
            var captionSize = style.MutedLabel.CalcSize(caption);
            var valueSize = style.ValueLabel.CalcSize(value);
            var gap = style.FontSize * 0.4f;

            GUI.Label(new Rect(area.x, area.center.y - captionSize.y / 2f, captionSize.x, captionSize.y), caption, style.MutedLabel);
            GUI.Label(new Rect(area.x + captionSize.x + gap, area.center.y - valueSize.y / 2f, valueSize.x, valueSize.y), value, style.ValueLabel);
        }

        private static void DrawSleep(UiStyle style, Rect avatarRect, string seed)
        {
            var previousColor = GUI.color;
            var previousTextColor = style.ValueLabel.normal.textColor;
            var time = Time.unscaledTime + AvatarLibrary.PhaseOf(seed);
            var letter = new GUIContent("z");
            var size = style.ValueLabel.CalcSize(letter);
            var origin = new Vector2(avatarRect.xMax - size.x, avatarRect.y + avatarRect.height * 0.35f);

            style.ValueLabel.normal.textColor = SleepColor;

            for (var i = 0; i < SleepLetters; i++)
            {
                var progress = Mathf.Repeat(time / SleepCycleSeconds + i / (float)SleepLetters, 1f);
                var offset = new Vector2(progress * style.FontSize * 1.2f, -progress * style.FontSize * 2.4f);

                GUI.color = new Color(1f, 1f, 1f, Mathf.Sin(progress * Mathf.PI));
                GUI.Label(new Rect(origin + offset, size), letter, style.ValueLabel);
            }

            style.ValueLabel.normal.textColor = previousTextColor;
            GUI.color = previousColor;
        }

        private void DrawFireButton(UiContext context, Rect rect, Employee employee)
        {
            var company = context.Company;
            var canFire = company.CanFire(employee);
            var confirming = _confirmFire == employee;
            var caption = employee.IsSuper ? Loc.T("HERO") : employee.IsSick ? Loc.T($"SICK {Mathf.CeilToInt(employee.SickHours)} H") : employee.IsAway ? Loc.T("AWAY") : !canFire ? Loc.T("BUSY") : confirming ? Loc.T("SURE?") : Loc.T("FIRE");

            GUI.enabled = canFire;

            if (UiButton.Draw(rect, caption, confirming ? context.Style.SelectedButton : context.Style.Button) && canFire)
            {
                if (!confirming)
                {
                    _confirmFire = employee;
                }
                else
                {
                    company.TryFire(employee);
                    _confirmFire = null;
                }
            }

            GUI.enabled = true;
        }

        private void DrawDetails(UiContext context, Rect area, Employee employee)
        {
            var style = context.Style;
            var padding = style.Card.padding;
            var inner = new Rect(area.x + padding.left, area.y + padding.top, area.width - padding.horizontal, area.height - padding.vertical);

            GUI.Box(area, GUIContent.none, style.Card);

            UiWidgets.DragScroll(inner, ref _detailsScroll, ref _detailsDrag, style);
            GUILayout.BeginArea(inner);
            _detailsScroll = GUILayout.BeginScrollView(_detailsScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(inner.width));
            CandidateCard.DrawDetails(context, employee, inner.width, false);
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _detailsScroll.x = 0f;
        }
    }
}
