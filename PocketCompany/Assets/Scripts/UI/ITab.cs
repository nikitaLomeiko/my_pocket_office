using UnityEngine;

namespace PocketCompany.UI
{
    public interface ITab
    {
        string Title { get; }

        string IconName { get; }

        void Draw(UiContext context);
    }

    public interface IPanelTab : ITab
    {
        void DrawPanel(UiContext context, Rect body);
    }
}
