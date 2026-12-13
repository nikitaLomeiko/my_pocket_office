using PocketCompany.Business;
using PocketCompany.Core;
using PocketCompany.Core.Calendar;

namespace PocketCompany.UI
{
    public sealed class UiContext
    {
        public UiContext(GameLoop gameLoop, UiStyle style)
        {
            GameLoop = gameLoop;
            Style = style;
        }

        public GameLoop GameLoop { get; }

        public UiStyle Style { get; }

        public Company Company => GameLoop.Company;

        public GameClock Clock => GameLoop.Clock;

        public float ContentWidth { get; set; }
    }
}
