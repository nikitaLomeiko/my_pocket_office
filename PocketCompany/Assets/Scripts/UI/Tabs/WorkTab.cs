using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class WorkTab : ITab
    {
        private const float BarHeightUnits = 4f;

        private static readonly string[] SectionCaptions = { "ORDERS", "PROJECTS" };

        private readonly OrdersView _orders = new();
        private readonly ProjectsView _projects = new();
        private int _section;

        public string Title => Loc.T("Work");

        public string IconName => "tab_work";

        public void Draw(UiContext context)
        {
            var style = context.Style;

            DrawSections(style);
            GUILayout.Space(style.FontSize);

            if (_section == 0)
            {
                _orders.Draw(context);
            }
            else
            {
                _projects.Draw(context);
            }
        }

        private void DrawSections(UiStyle style)
        {
            var height = Mathf.Round(style.FontSize * BarHeightUnits);

            GUILayout.BeginHorizontal();

            for (var i = 0; i < SectionCaptions.Length; i++)
            {
                if (i > 0)
                {
                    GUILayout.Space(style.PixelScale);
                }

                var buttonStyle = i == _section ? style.FilterSelectedButton : style.FilterButton;

                if (UiButton.Flexible(Loc.T(SectionCaptions[i]), buttonStyle, height))
                {
                    _section = i;
                }
            }

            GUILayout.EndHorizontal();
        }
    }
}
