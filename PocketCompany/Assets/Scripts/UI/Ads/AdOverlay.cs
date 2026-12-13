using UnityEngine;

namespace PocketCompany.UI.Ads
{
    public sealed class AdOverlay
    {
        private static readonly string[] Products =
        {
            "Pocket Pizza: hot slices for hungry coders!",
            "Quantum Pie: pies baked by the future.",
            "Sleepy Sloth mattresses: sleep like a pro.",
            "Fizzy Fox soda: the loudest bubbles in town!",
            "Turbo Turtle delivery: slow start, fast finish.",
            "Bubble Tea Kingdom: one more cup is never enough."
        };

        private static readonly Color[] Backgrounds =
        {
            new(0.85f, 0.35f, 0.25f, 1f),
            new(0.3f, 0.45f, 0.85f, 1f),
            new(0.35f, 0.7f, 0.45f, 1f),
            new(0.6f, 0.35f, 0.8f, 1f)
        };

        public void HandleInput()
        {
            if (AdService.IsShowing && (Event.current.isMouse || Event.current.type == EventType.ScrollWheel) && !_close.Contains(Event.current.mousePosition))
            {
                Event.current.Use();
            }
        }

        private Rect _close;

        public void Draw(UiStyle style)
        {
            if (!AdService.IsShowing)
            {
                _close = Rect.zero;
                return;
            }

            var screen = new Rect(0f, 0f, Screen.width, Screen.height);
            var creative = AdService.Creative;
            var previous = GUI.color;
            var pulse = 0.9f + 0.1f * Mathf.Sin(Time.unscaledTime * 4f);

            var background = Backgrounds[creative % Backgrounds.Length];
            GUI.color = new Color(background.r * pulse, background.g * pulse, background.b * pulse, 1f);
            GUI.DrawTexture(screen, Texture2D.whiteTexture);
            GUI.color = previous;

            var unit = style.FontSize;
            var label = UiWidgets.Derive(style.Header, "ad", derived =>
            {
                derived.alignment = TextAnchor.MiddleCenter;
                derived.wordWrap = true;
                derived.fontSize = style.FontSize * 2;
            });
            var small = UiWidgets.Derive(style.CenteredLabel, "wrap", derived => derived.wordWrap = true);

            GUI.Label(new Rect(unit, unit, unit * 12f, unit * 2f), Loc.T("ADVERTISEMENT"), style.Label);
            GUI.Label(new Rect(screen.width * 0.1f, screen.height * 0.3f, screen.width * 0.8f, screen.height * 0.3f), Loc.T(Products[creative % Products.Length]), label);
            GUI.Label(new Rect(screen.width * 0.1f, screen.height * 0.62f, screen.width * 0.8f, unit * 3f), Loc.T("This is a test ad. A real video will play here."), small);

            var left = AdService.SimulatedSeconds - (Time.unscaledTime - AdService.StartedAt);
            var size = Mathf.Round(unit * 3f);
            _close = new Rect(screen.width - size * 3.5f - unit, unit, size * 3.5f, size);

            if (left > 0f)
            {
                GUI.Box(_close, GUIContent.none, style.Card);
                GUI.Label(_close, Loc.T($"Reward in {Mathf.CeilToInt(left)}"), style.CenteredLabel);
                return;
            }

            if (UiButton.Draw(_close, Loc.T("CLOSE  X"), style.Button))
            {
                AdService.Complete();
            }
        }
    }
}
