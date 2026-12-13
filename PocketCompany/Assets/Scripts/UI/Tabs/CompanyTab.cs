using System;
using System.Globalization;
using PocketCompany.Business;
using PocketCompany.Core.Calendar;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class CompanyTab : ITab
    {
        private const float RowUnits = 3f;
        private const float StepButtonUnits = 3f;
        private const float HourValueUnits = 6f;
        private const float SaveButtonUnits = 7f;

        private static readonly DayOfWeek[] WeekDays =
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
            DayOfWeek.Sunday
        };

        private static readonly Color CalmColor = new(0.36f, 0.88f, 0.54f, 1f);
        private static readonly Color HarshColor = new(1f, 0.42f, 0.38f, 1f);

        private string _nameDraft;
        private GUIStyle _fieldStyle;

        public string Title => Loc.T("Company");

        public string IconName => "tab_company";

        public void Draw(UiContext context)
        {
            var style = context.Style;
            var company = context.Company;

            DrawSection(style, Loc.T("COMPANY NAME"), () => DrawName(style, company));
            DrawSection(style, Loc.T("WORK HOURS"), () => DrawHours(style, company));
            DrawSection(style, Loc.T("WORK DAYS"), () => DrawDays(style, context, company));
            DrawSummary(style, company);
        }

        private void DrawName(UiStyle style, Company company)
        {
            var rowHeight = style.FontSize * RowUnits;

            _nameDraft ??= company.Owner.CompanyName;
            EnsureFieldStyle(style);

            GUILayout.BeginHorizontal();
            _nameDraft = GUILayout.TextField(_nameDraft, PlayerProfile.MaxCompanyNameLength, _fieldStyle, GUILayout.Height(rowHeight));
            GUILayout.Space(style.FontSize * 0.5f);

            var changed = _nameDraft.Trim() != company.Owner.CompanyName && _nameDraft.Trim().Length > 0;
            GUI.enabled = changed;

            if (UiButton.Layout(Loc.T("SAVE"), style.Button, GUILayout.Width(style.FontSize * SaveButtonUnits), GUILayout.Height(rowHeight)))
            {
                company.Owner.TryRename(_nameDraft);
                _nameDraft = company.Owner.CompanyName;
            }

            GUI.enabled = true;
            GUILayout.EndHorizontal();
            GUILayout.Label(Loc.T("Shown in the top bar of your office."), style.SmallMutedLabel);
        }

        private static void DrawHours(UiStyle style, Company company)
        {
            var schedule = company.Schedule;

            DrawHourRow(style, Loc.T("Start"), schedule.StartHour, value => schedule.Set(value, Math.Max(schedule.EndHour, value + WorkSchedule.MinShiftHours)), 0, GameClock.HoursPerDay - WorkSchedule.MinShiftHours);
            GUILayout.Space(style.FontSize * 0.5f);
            DrawHourRow(style, Loc.T("End"), schedule.EndHour, value => schedule.Set(schedule.StartHour, value), schedule.StartHour + WorkSchedule.MinShiftHours, GameClock.HoursPerDay);
            GUILayout.Space(style.FontSize * 0.5f);
            GUILayout.Label(Loc.T($"{schedule.ShiftHours} h a day. A normal shift is {WorkSchedule.NormalShiftHours} h, longer shifts tire people out."), style.SmallMutedLabel);
        }

        private static void DrawHourRow(UiStyle style, string caption, int value, Action<int> onChange, int min, int max)
        {
            var rowHeight = style.FontSize * RowUnits;
            var buttonWidth = style.FontSize * StepButtonUnits;

            GUILayout.BeginHorizontal(GUILayout.Height(rowHeight));
            GUILayout.Label(caption, style.Label, GUILayout.Width(style.FontSize * 6f), GUILayout.Height(rowHeight));

            GUI.enabled = value > min;

            if (UiButton.Layout("-", style.Button, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
            {
                onChange(value - 1);
            }

            GUI.enabled = true;
            GUILayout.Label($"{value:00}:00", style.CenteredLabel, GUILayout.Width(style.FontSize * HourValueUnits), GUILayout.Height(rowHeight));
            GUI.enabled = value < max;

            if (UiButton.Layout("+", style.Button, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
            {
                onChange(value + 1);
            }

            GUI.enabled = true;
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }

        private static void DrawDays(UiStyle style, UiContext context, Company company)
        {
            var schedule = company.Schedule;
            var gap = style.FontSize * 0.3f;
            var width = (context.ContentWidth - style.Card.padding.horizontal - gap * (WeekDays.Length - 1)) / WeekDays.Length;

            GUILayout.BeginHorizontal();

            for (var i = 0; i < WeekDays.Length; i++)
            {
                var day = WeekDays[i];
                var working = schedule.IsWorkingDay(day);
                var caption = Loc.Upper(CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedDayName(day));

                if (i > 0)
                {
                    GUILayout.Space(gap);
                }

                if (UiButton.Layout(caption, working ? style.SelectedButton : style.Button, GUILayout.Width(width), GUILayout.Height(style.FontSize * RowUnits)))
                {
                    schedule.TrySetDay(day, !working);
                }
            }

            GUILayout.EndHorizontal();
            GUILayout.Space(style.FontSize * 0.5f);
            GUILayout.Label(Loc.T($"{schedule.WorkDays} work days. Each day off restores {Company.RestPerDayOff:0}% fatigue for the whole team."), style.SmallMutedLabel);
        }

        private static void DrawSummary(UiStyle style, Company company)
        {
            var factor = company.FatigueFactor;
            var previous = style.ValueLabel.normal.textColor;

            GUILayout.Label(Loc.T("TEAM MOOD"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.4f);
            GUILayout.BeginVertical(style.Card);
            GUILayout.Label(Loc.T($"{company.Schedule.WeeklyHours} h a week"), style.Label);
            style.ValueLabel.normal.textColor = factor > 1.05f ? HarshColor : factor < 0.95f ? CalmColor : previous;
            GUILayout.Label(Loc.T("Fatigue grows x" + factor.ToString("0.00", CultureInfo.InvariantCulture)), style.ValueLabel);
            style.ValueLabel.normal.textColor = previous;
            GUILayout.EndVertical();
        }

        private static void DrawSection(UiStyle style, string title, Action drawBody)
        {
            GUILayout.Label(title, style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.4f);
            GUILayout.BeginVertical(style.Card);
            drawBody();
            GUILayout.EndVertical();
            GUILayout.Space(style.FontSize * 1.2f);
        }

        private void EnsureFieldStyle(UiStyle style)
        {
            if (_fieldStyle != null && _fieldStyle.fontSize == style.Label.fontSize)
            {
                return;
            }

            _fieldStyle = new GUIStyle(GUI.skin.textField)
            {
                font = style.Label.font,
                fontSize = style.Label.fontSize,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(style.FontSize / 2, style.FontSize / 2, 0, 0)
            };
        }
    }
}
