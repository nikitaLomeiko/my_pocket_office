using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed partial class OfficeScene
    {
        private const float InspectorWidthShare = 0.36f;
        private const float InspectorMaxUnits = 26f;
        private const float InspectorMarginUnits = 0.6f;
        private const float CloseButtonUnits = 2.6f;
        private const float BarWidthShare = 0.42f;
        private const float BarHeightShare = 0.07f;
        private const float BarHeadShare = 0.08f;
        private const float SelectionCells = 1.3f;
        private const float SleepCycleSeconds = 2.4f;
        private const int SleepLetters = 3;
        private const float SleepRiseShare = 1.6f;
        private const float SleepDriftShare = 0.5f;
        private const float SleepMinFont = 10f;
        private const float SleepFontShare = 0.9f;

        private static readonly Color SleepColor = new(0.85f, 0.93f, 1f, 1f);
        private static readonly Color SleepOutline = new(0.14f, 0.09f, 0.17f, 1f);

        private static readonly Color BarBackground = new(0.14f, 0.09f, 0.17f, 0.85f);
        private static readonly Color SelectionColor = new(0.37f, 0.82f, 0.86f, 0.55f);

        private readonly List<(Employee Employee, Rect Rect)> _drawnStaff = new();
        private readonly List<(Employee Employee, Rect Bar, float Alpha)> _fatigueBars = new();

        private Employee _inspected;
        private Vector2 _inspectorScroll;
        private float _inspectorDrag;

        private void RememberStaff(StaffWalker walker, Rect sprite, float size, float alpha, bool interactive)
        {
            var barWidth = Mathf.Max(size * BarWidthShare, 12f);
            var barHeight = Mathf.Max(size * BarHeightShare, 4f);
            var bar = new Rect(sprite.center.x - barWidth / 2f, sprite.y + size * BarHeadShare - barHeight, barWidth, barHeight);

            _fatigueBars.Add((walker.Employee, UiWidgets.Snap(bar), alpha));
            _fxAnchors.Add((walker, sprite, alpha));

            if (interactive)
            {
                _drawnStaff.Add((walker.Employee, sprite));
            }
        }

        private void DrawSelectionRing(StaffWalker walker, OfficeProjection projection)
        {
            if (walker.Employee != _inspected || IsEditing)
            {
                return;
            }

            var cells = walker.Position / PlacedFurniture.CellUnits;
            var half = SelectionCells / 2f;
            projection.DrawFloorPatch(cells.x - half, cells.y - half, SelectionCells, SelectionCells, SelectionColor);
        }

        private static readonly Color BubbleOutline = new(0.14f, 0.09f, 0.17f, 1f);
        private static readonly Color HeroTimeColor = new(1f, 0.84f, 0.3f, 1f);

        private void DrawFatigueBars(UiStyle style, Company company)
        {
            var previousColor = GUI.color;

            foreach (var (employee, bar, alpha) in _fatigueBars)
            {
                var border = Mathf.Max(1f, Mathf.Round(bar.height * 0.25f));
                var ratio = employee.IsSuper ? company.SuperTimeRatio : employee.FatigueRatio;
                var inner = new Rect(bar.x + border, bar.y + border, (bar.width - border * 2f) * Mathf.Clamp01(ratio), bar.height - border * 2f);
                var fill = employee.IsSuper ? HeroTimeColor : UiPalette.FatigueColor(employee.FatigueRatio);

                GUI.color = new Color(BarBackground.r, BarBackground.g, BarBackground.b, BarBackground.a * alpha);
                GUI.DrawTexture(bar, Texture2D.whiteTexture);

                if (inner.width > 0f)
                {
                    GUI.color = new Color(fill.r, fill.g, fill.b, alpha);
                    GUI.DrawTexture(UiWidgets.Snap(inner), Texture2D.whiteTexture);
                }

                if (!employee.IsBusy)
                {
                    DrawSleep(style, bar, employee.Name, alpha);
                }

                if (_walkers.TryGetValue(employee, out var walker) && walker.BubbleText is { } text)
                {
                    DrawBubble(style, bar, text, alpha);
                }
            }

            GUI.color = previousColor;
        }

        private static void DrawBubble(UiStyle style, Rect bar, string text, float alpha)
        {
            var label = style.SmallValueLabel;
            var previousColor = GUI.color;
            var previousText = label.normal.textColor;
            var content = new GUIContent(text);
            var size = label.CalcSize(new GUIContent("</>"));
            var padding = Mathf.Max(2f, Mathf.Round(bar.height * 0.6f));
            var border = Mathf.Max(1f, Mathf.Round(bar.height * 0.3f));
            var box = UiWidgets.Snap(new Rect(bar.center.x - size.x / 2f - padding, bar.y - size.y - padding * 3f, size.x + padding * 2f, size.y + padding));
            var tail = UiWidgets.Snap(new Rect(box.center.x - padding / 2f, box.yMax, padding, padding));

            GUI.color = new Color(BubbleOutline.r, BubbleOutline.g, BubbleOutline.b, alpha);
            GUI.DrawTexture(new Rect(box.x - border, box.y - border, box.width + border * 2f, box.height + border * 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(tail.x - border, tail.y, tail.width + border * 2f, tail.height + border), Texture2D.whiteTexture);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(box, Texture2D.whiteTexture);
            GUI.DrawTexture(tail, Texture2D.whiteTexture);
            GUI.color = previousColor;

            label.normal.textColor = BubbleOutline;
            var alignment = label.alignment;
            label.alignment = TextAnchor.MiddleCenter;
            GUI.Label(box, content, label);
            label.alignment = alignment;
            label.normal.textColor = previousText;
        }

        private static void DrawSleep(UiStyle style, Rect bar, string seed, float alpha)
        {
            var label = style.ValueLabel;
            var previousSize = label.fontSize;
            var previousTextColor = label.normal.textColor;
            var previousColor = GUI.color;
            var time = Time.unscaledTime + AvatarLibrary.PhaseOf(seed);
            var letter = new GUIContent("Z");

            label.fontSize = Mathf.RoundToInt(Mathf.Max(SleepMinFont, bar.width * SleepFontShare / 2f));

            var size = label.CalcSize(letter);
            var origin = new Vector2(bar.xMax - size.x * 0.3f, bar.y - size.y * 0.6f);

            for (var i = 0; i < SleepLetters; i++)
            {
                var progress = Mathf.Repeat(time / SleepCycleSeconds + i / (float)SleepLetters, 1f);
                var scale = 0.6f + progress * 0.5f;
                var position = origin + new Vector2(progress * size.x * SleepDriftShare * 2f, -progress * size.y * SleepRiseShare);
                var fade = Mathf.Sin(progress * Mathf.PI) * alpha;

                label.fontSize = Mathf.RoundToInt(Mathf.Max(SleepMinFont, bar.width * SleepFontShare / 2f) * scale);

                var rect = new Rect(position, label.CalcSize(letter));
                GUI.color = new Color(1f, 1f, 1f, fade);
                label.normal.textColor = SleepOutline;
                GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), letter, label);
                label.normal.textColor = SleepColor;
                GUI.Label(rect, letter, label);
            }

            label.fontSize = previousSize;
            label.normal.textColor = previousTextColor;
            GUI.color = previousColor;
        }

        private bool TryInspect(Vector2 position)
        {
            for (var i = _drawnStaff.Count - 1; i >= 0; i--)
            {
                var (employee, rect) = _drawnStaff[i];
                var body = new Rect(rect.x + rect.width * 0.25f, rect.y + rect.height * 0.08f, rect.width * 0.5f, rect.height * 0.88f);

                if (body.Contains(position))
                {
                    _inspected = employee;
                    _inspectorScroll = Vector2.zero;
                    return true;
                }
            }

            return false;
        }

        public Rect InspectorPanel { get; private set; }

        public Rect ReservedArea { get; set; }

        private void DrawInspector(UiContext context)
        {
            InspectorPanel = Rect.zero;

            if (_inspected == null || IsEditing)
            {
                return;
            }

            if (!context.Company.Employees.Contains(_inspected))
            {
                _inspected = null;
                return;
            }

            var style = context.Style;
            var viewport = _camera.Viewport;
            var margin = Mathf.Round(style.FontSize * InspectorMarginUnits);
            var width = Mathf.Min(Mathf.Round(Screen.width * InspectorWidthShare), style.FontSize * InspectorMaxUnits);
            var panelRect = new Rect(viewport.xMax - width - margin, viewport.y + margin, width, viewport.height - margin * 2f);

            if (ReservedArea.Overlaps(panelRect))
            {
                panelRect.yMax = Mathf.Min(panelRect.yMax, ReservedArea.y - margin);
            }

            var panel = UiWidgets.Snap(panelRect);
            var padding = style.Card.padding;
            var inner = new Rect(panel.x + padding.left, panel.y + padding.top, panel.width - padding.horizontal, panel.height - padding.vertical);
            var closeSize = Mathf.Round(style.FontSize * CloseButtonUnits);
            var closeRect = new Rect(inner.xMax - closeSize, inner.y, closeSize, closeSize);
            var statusHeight = style.MutedLabel.lineHeight * 1.4f;
            var statusRect = new Rect(inner.x, inner.y, inner.width - closeSize - padding.left, closeSize);
            var textRect = new Rect(inner.x, inner.y + Mathf.Max(closeSize, statusHeight) + style.FontSize * 0.5f, inner.width, 0f);
            textRect.height = inner.yMax - textRect.y;

            _blockers.Add(panel);
            InspectorPanel = panel;
            GUI.Box(panel, GUIContent.none, style.Card);
            GUI.Label(statusRect, Status(_inspected), style.MutedLabel);

            UiWidgets.DragScroll(textRect, ref _inspectorScroll, ref _inspectorDrag, style);
            GUILayout.BeginArea(textRect);
            _inspectorScroll = GUILayout.BeginScrollView(_inspectorScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(textRect.width));
            CandidateCard.DrawDetails(context, _inspected, textRect.width, false);
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _inspectorScroll.x = 0f;

            if (ActionButton(style, closeRect, "close"))
            {
                _inspected = null;
            }
        }

        private static string Status(Employee employee)
        {
            if (employee.IsSick)
            {
                return Loc.T($"SICK: {Mathf.CeilToInt(employee.SickHours)} H LEFT");
            }

            return employee.IsBusy ? Loc.T($"WORKING: {employee.CurrentWork.Title.ToUpperInvariant()}") : Loc.T("IDLE");
        }
    }
}
