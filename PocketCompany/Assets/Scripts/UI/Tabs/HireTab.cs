using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class HireTab : IPanelTab
    {
        private const float CardTargetUnits = 14f;
        private const int MinColumns = 1;
        private const int MaxColumns = 4;
        private const float GridShare = 0.58f;
        private const float BarHeightUnits = 4f;
        private const float SpecialtyBarUnits = 3f;
        private const float SpecialtyTextMarginUnits = 0.3f;
        private const int MinSpecialtyFontSize = 8;
        private const float GapUnits = 0.5f;
        private const int PageSize = 24;
        private const int OverscanRows = 1;
        private const float LoadMoreShare = 0.5f;
        private const float RefreshRowUnits = 3f;
        private const float RefreshButtonUnits = 9f;

        private static readonly (EmployeeLevel Level, string Caption)[] LevelFilters =
        {
            (EmployeeLevel.Senior, "SENIOR"),
            (EmployeeLevel.Middle, "MIDDLE"),
            (EmployeeLevel.Junior, "JUNIOR"),
            (EmployeeLevel.Intern, "INTERN")
        };

        private static readonly Specialty[] SpecialtyFilters = (Specialty[])System.Enum.GetValues(typeof(Specialty));

        private readonly HashSet<EmployeeLevel> _levelFilter = new();
        private readonly HashSet<Specialty> _specialtyFilter = new();
        private Vector2 _specialtyFontKey;
        private int _specialtyFontSize;
        private float _cardHeight;
        private float _rowHeight;
        private Employee[] _candidates = System.Array.Empty<Employee>();
        private int _candidateCount = -1;
        private int _filterVersion;
        private int _cachedVersion = -1;
        private int _shownCount = PageSize;
        private int _firstRow;
        private int _lastRow = int.MaxValue;
        private float _measuredCardWidth;
        private Employee _selected;
        private Vector2 _gridScroll;
        private Vector2 _detailsScroll;
        private float _gridDrag;
        private float _detailsDrag;

        public string Title => Loc.T("Hire");

        public string IconName => "tab_hire";

        public void Draw(UiContext context)
        {
            DrawPanel(context, new Rect(0f, 0f, context.ContentWidth, Screen.height));
        }

        public void DrawPanel(UiContext context, Rect body)
        {
            var style = context.Style;
            var gap = style.FontSize * GapUnits;
            var barHeight = BarHeight(style);

            var specialtyHeight = Mathf.Round(style.FontSize * SpecialtyBarUnits);
            var specialtyTop = body.y + barHeight + style.PixelScale * 2f;

            GUILayout.BeginArea(new Rect(body.x, body.y, body.width, barHeight));
            DrawFilterTabs(style, style.PixelScale, barHeight);
            GUILayout.EndArea();

            DrawSpecialtyTabs(style, new Rect(body.x, specialtyTop, body.width, specialtyHeight));

            var refreshTop = specialtyTop + specialtyHeight + style.FontSize * 0.5f;
            var refreshHeight = Mathf.Round(style.FontSize * RefreshRowUnits);
            DrawRefreshRow(context, new Rect(body.x, refreshTop, body.width, refreshHeight));

            var contentTop = refreshTop + refreshHeight + style.FontSize * 0.5f;
            var content = new Rect(body.x, contentTop, body.width, body.yMax - contentTop);
            if (Event.current.type == EventType.Layout)
            {
                RefreshCandidates(context.Company.Candidates, context.Company.CandidatesVersion);
            }

            var candidates = _candidates;

            if (candidates.Length == 0)
            {
                GUILayout.BeginArea(content);
                GUILayout.Label(Loc.T("No candidates match."), style.MutedCenteredLabel);
                GUILayout.EndArea();
                return;
            }

            if (_selected == null || !candidates.Contains(_selected))
            {
                _selected = candidates[0];
                _detailsScroll = Vector2.zero;
            }

            var gridWidth = Mathf.Round(content.width * GridShare);
            var gridRect = new Rect(content.x, content.y, gridWidth, content.height);
            Spotlight.Mark("hire_grid", gridRect);
            var detailsRect = new Rect(gridRect.xMax + gap, content.y, content.width - gridWidth - gap, content.height);

            DrawGrid(context, gridRect, candidates, gap);
            DrawDetails(context, detailsRect, _selected);
        }

        private void DrawGrid(UiContext context, Rect area, Employee[] candidates, float gap)
        {
            UiWidgets.DragScroll(area, ref _gridScroll, ref _gridDrag, context.Style);
            GUILayout.BeginArea(area);
            _gridScroll = GUILayout.BeginScrollView(_gridScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(area.width));
            DrawCardGrid(context, candidates, area.width, area.height, gap);
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _gridScroll.x = 0f;
        }

        private void DrawDetails(UiContext context, Rect area, Employee candidate)
        {
            var style = context.Style;
            var padding = style.Card.padding;
            var inner = new Rect(area.x + padding.left, area.y + padding.top, area.width - padding.horizontal, area.height - padding.vertical);
            var buttonHeight = Mathf.Round(style.FontSize * 3.5f);
            var buttonRect = new Rect(inner.x, inner.yMax - buttonHeight, inner.width, buttonHeight);
            var textRect = new Rect(inner.x, inner.y, inner.width, buttonRect.y - inner.y - style.FontSize * 0.5f);

            GUI.Box(area, GUIContent.none, style.Card);

            UiWidgets.DragScroll(textRect, ref _detailsScroll, ref _detailsDrag, style);
            GUILayout.BeginArea(textRect);
            _detailsScroll = GUILayout.BeginScrollView(_detailsScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(textRect.width));
            CandidateCard.DrawDetails(context, candidate, textRect.width);
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _detailsScroll.x = 0f;

            CandidateCard.DrawHireButton(context, candidate, buttonRect);
        }

        private void DrawFilterTabs(UiStyle style, float gap, float height)
        {
            GUILayout.BeginHorizontal();

            for (var i = 0; i < LevelFilters.Length; i++)
            {
                if (i > 0)
                {
                    GUILayout.Space(gap);
                }

                var (level, caption) = LevelFilters[i];
                var buttonStyle = _levelFilter.Contains(level) ? style.FilterSelectedButton : style.FilterButton;

                if (ColoredButton(buttonStyle, Loc.Upper(caption), UiPalette.LevelColor(level), height))
                {
                    ToggleFilter(level);
                }
            }

            GUILayout.EndHorizontal();
        }

        private void DrawSpecialtyTabs(UiStyle style, Rect area)
        {
            var gap = style.PixelScale;
            var width = (area.width - gap * (SpecialtyFilters.Length - 1)) / SpecialtyFilters.Length;
            var key = new Vector2(width, area.height);

            if (key != _specialtyFontKey)
            {
                _specialtyFontKey = key;
                _specialtyFontSize = SpecialtyFontSize(style, width, area.height);
            }

            for (var i = 0; i < SpecialtyFilters.Length; i++)
            {
                var specialty = SpecialtyFilters[i];
                var rect = UiWidgets.Snap(new Rect(area.x + i * (width + gap), area.y, width, area.height));
                var buttonStyle = _specialtyFilter.Contains(specialty) ? style.FilterSelectedButton : style.FilterButton;
                var previousFontSize = buttonStyle.fontSize;
                var previousPadding = buttonStyle.padding;
                var previousClipping = buttonStyle.clipping;

                buttonStyle.fontSize = _specialtyFontSize;
                buttonStyle.padding = new RectOffset(0, 0, 0, 0);
                buttonStyle.clipping = TextClipping.Overflow;

                var clicked = ColoredButton(buttonStyle, Caption(specialty), UiPalette.SpecialtyColor(specialty), rect);

                buttonStyle.fontSize = previousFontSize;
                buttonStyle.padding = previousPadding;
                buttonStyle.clipping = previousClipping;

                if (clicked)
                {
                    ToggleSpecialty(specialty);
                }
            }
        }

        private static int SpecialtyFontSize(UiStyle style, float width, float height)
        {
            var measure = UiWidgets.Derive(style.FilterButton, "measure", derived => derived.padding = new RectOffset(0, 0, 0, 0));
            var margin = style.FontSize * SpecialtyTextMarginUnits;
            var fontSize = style.SmallCenteredLabel.fontSize;

            for (; fontSize > MinSpecialtyFontSize; fontSize--)
            {
                measure.fontSize = fontSize;

                if (SpecialtyFilters.All(specialty => Fits(measure, Caption(specialty), width - margin * 2f, height - margin)))
                {
                    break;
                }
            }

            return fontSize;
        }

        private static bool Fits(GUIStyle measure, string caption, float width, float height)
        {
            var size = measure.CalcSize(new GUIContent(caption));
            return size.x <= width && size.y <= height;
        }

        private static string Caption(Specialty specialty)
        {
            return Loc.Upper(SpecialtyNames.Short(specialty));
        }

        private static bool ColoredButton(GUIStyle buttonStyle, string caption, Color textColor, Rect rect)
        {
            var normalColor = buttonStyle.normal.textColor;
            var activeColor = buttonStyle.active.textColor;

            buttonStyle.normal.textColor = textColor;
            buttonStyle.hover.textColor = textColor;
            buttonStyle.active.textColor = textColor;

            var clicked = UiButton.Draw(rect, caption, buttonStyle);

            buttonStyle.normal.textColor = normalColor;
            buttonStyle.hover.textColor = normalColor;
            buttonStyle.active.textColor = activeColor;
            return clicked;
        }

        private static bool ColoredButton(GUIStyle buttonStyle, string caption, Color textColor, float height)
        {
            var normalColor = buttonStyle.normal.textColor;
            var activeColor = buttonStyle.active.textColor;

            buttonStyle.normal.textColor = textColor;
            buttonStyle.hover.textColor = textColor;
            buttonStyle.active.textColor = textColor;

            var clicked = UiButton.Flexible(caption, buttonStyle, height);

            buttonStyle.normal.textColor = normalColor;
            buttonStyle.hover.textColor = normalColor;
            buttonStyle.active.textColor = activeColor;
            return clicked;
        }

        private static float BarHeight(UiStyle style)
        {
            return Mathf.Round(style.FontSize * BarHeightUnits);
        }

        private static void DrawRefreshRow(UiContext context, Rect area)
        {
            var style = context.Style;
            var company = context.Company;
            var buttonWidth = Mathf.Round(style.FontSize * RefreshButtonUnits);
            var button = UiWidgets.Snap(new Rect(area.xMax - buttonWidth, area.y, buttonWidth, area.height));
            var adButton = UiWidgets.Snap(new Rect(button.x - buttonWidth - style.FontSize * 0.4f, area.y, buttonWidth, area.height));
            var canAd = company.CanWatchAd(AdPlacement.RefreshCandidates);
            var labelRight = canAd ? adButton.x : button.x;

            GUI.Label(new Rect(area.x, area.y, labelRight - area.x - style.FontSize, area.height), Loc.T($"{company.Candidates.Count} candidates today. New ones every day at {Company.DailyRefreshHour:00}:00."), style.SmallMutedLabel);

            if (canAd && UiButton.Draw(adButton, new GUIContent(Loc.T($"NEW FOR AD ({company.AdsLeft(AdPlacement.RefreshCandidates)})"), style.Icon("ad")), style.Button))
            {
                Ads.AdService.ShowRewarded(() => company.RewardAd(AdPlacement.RefreshCandidates));
            }

            if (UiButton.Draw(button, new GUIContent(Loc.T($"NEW  {Company.RefreshGold}"), style.Icon("coin_gold")), style.Button))
            {
                ShopRedirect.Pay(company.Wallet.CanAfford(Economy.CurrencyType.GoldCoins, Company.RefreshGold), () => company.TryRefreshCandidates());
            }
        }

        private void RefreshCandidates(IReadOnlyList<Employee> all, int version)
        {
            if (_cachedVersion == _filterVersion && _candidateCount == version)
            {
                return;
            }

            if (_cachedVersion != _filterVersion)
            {
                _shownCount = PageSize;
                _gridScroll = Vector2.zero;
            }

            _cachedVersion = _filterVersion;
            _candidateCount = version;
            _candidates = Filtered(all)
                .OrderByDescending(candidate => candidate.Level)
                .ThenBy(candidate => candidate.Name)
                .ToArray();
        }

        private void DrawCardGrid(UiContext context, IReadOnlyList<Employee> candidates, float width, float viewHeight, float gap)
        {
            var columns = Mathf.Clamp(
                Mathf.FloorToInt((width + gap) / (context.Style.FontSize * CardTargetUnits + gap)),
                MinColumns,
                MaxColumns);
            var cardWidth = Mathf.Floor((width - gap * (columns - 1)) / columns);

            if (!Mathf.Approximately(cardWidth, _measuredCardWidth))
            {
                _measuredCardWidth = cardWidth;
                _cardHeight = 0f;
                _rowHeight = 0f;
            }

            if (Event.current.type == EventType.Layout)
            {
                UpdateWindow(candidates.Count, columns, viewHeight);
            }

            var shown = Mathf.Min(_shownCount, candidates.Count);
            var rows = (shown + columns - 1) / columns;

            for (var row = 0; row < rows; row++)
            {
                if (_rowHeight > 0f && (row < _firstRow || row > _lastRow))
                {
                    GUILayout.Space(_rowHeight);
                    continue;
                }

                DrawRow(context, candidates, row * columns, Mathf.Min(shown, row * columns + columns), columns, cardWidth, gap);
            }
        }

        private void UpdateWindow(int total, int columns, float viewHeight)
        {
            if (_rowHeight <= 0f)
            {
                _firstRow = 0;
                _lastRow = int.MaxValue;
                return;
            }

            var shownRows = (Mathf.Min(_shownCount, total) + columns - 1) / columns;
            var viewBottom = _gridScroll.y + viewHeight;

            if (_shownCount < total && viewBottom >= shownRows * _rowHeight - viewHeight * LoadMoreShare)
            {
                _shownCount += PageSize;
            }

            _firstRow = Mathf.Max(0, Mathf.FloorToInt(_gridScroll.y / _rowHeight) - OverscanRows);
            _lastRow = Mathf.CeilToInt(viewBottom / _rowHeight) + OverscanRows;
        }

        private void DrawRow(UiContext context, IReadOnlyList<Employee> candidates, int start, int end, int columns, float cardWidth, float gap)
        {
            GUILayout.BeginHorizontal();

            for (var index = start; index < start + columns; index++)
            {
                if (index > start)
                {
                    GUILayout.Space(gap);
                }

                if (index >= end)
                {
                    GUILayout.Space(cardWidth);
                    continue;
                }

                var candidate = candidates[index];

                if (CandidateCard.Draw(context, candidate, cardWidth, _cardHeight, candidate == _selected))
                {
                    _selected = candidate;
                    _detailsScroll = Vector2.zero;
                }

                RememberCardHeight();
            }

            GUILayout.EndHorizontal();

            if (Event.current.type == EventType.Repaint && _cardHeight > 0f)
            {
                _rowHeight = Mathf.Max(_rowHeight, GUILayoutUtility.GetLastRect().height);
            }
        }

        private void RememberCardHeight()
        {
            if (Event.current.type == EventType.Repaint)
            {
                _cardHeight = Mathf.Max(_cardHeight, GUILayoutUtility.GetLastRect().height);
            }
        }

        private void ToggleFilter(EmployeeLevel level)
        {
            _filterVersion++;

            if (!_levelFilter.Remove(level))
            {
                _levelFilter.Add(level);
            }
        }

        private void ToggleSpecialty(Specialty specialty)
        {
            _filterVersion++;

            if (!_specialtyFilter.Remove(specialty))
            {
                _specialtyFilter.Add(specialty);
            }
        }

        private IEnumerable<Employee> Filtered(IEnumerable<Employee> candidates)
        {
            return candidates
                .Where(candidate => _levelFilter.Count == 0 || _levelFilter.Contains(FilterLevel(candidate.Level)))
                .Where(candidate => _specialtyFilter.Count == 0 || _specialtyFilter.Contains(candidate.Specialty));
        }

        private static EmployeeLevel FilterLevel(EmployeeLevel level)
        {
            return level == EmployeeLevel.Lead ? EmployeeLevel.Senior : level;
        }
    }
}
