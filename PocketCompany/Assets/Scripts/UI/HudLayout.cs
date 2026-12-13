using UnityEngine;

namespace PocketCompany.UI
{
    public readonly struct HudLayout
    {
        public const int DockButtonCount = 6;
        public const int DockButtonWidth = 38;
        public const int DockButtonHeight = 41;
        public const int DockGap = 1;

        private const float TopBarUnits = 7f;
        private const float DockHeightFill = 0.98f;
        private const float DockMaxWidthRatio = 0.15f;
        private const float IntegerScaleTolerance = 0.85f;

        public HudLayout(Rect topBar, Rect world, Rect tabBar, Rect modal, float dockScale)
        {
            Modal = modal;
            TopBar = topBar;
            World = world;
            TabBar = tabBar;
            DockScale = dockScale;
        }

        public Rect TopBar { get; }

        public Rect World { get; }

        public Rect TabBar { get; }

        public Rect Modal { get; }

        public float DockScale { get; }

        public static int ResolveFontSize(int screenHeight)
        {
            return Mathf.Max(16, 8 * Mathf.RoundToInt(screenHeight / 384f));
        }

        public static HudLayout Calculate()
        {
            var width = Screen.width;
            var height = Screen.height;
            var unit = ResolveFontSize(height);
            var padding = unit * 0.5f;

            var dockScale = ResolveDockScale(width, height);
            var dockWidth = DockButtonWidth * dockScale + padding * 2f;

            var tabBar = new Rect(0f, 0f, dockWidth, height);
            var topBar = new Rect(tabBar.xMax + padding, padding, width - tabBar.xMax - padding * 2f, unit * TopBarUnits);
            var world = new Rect(tabBar.xMax, topBar.yMax, width - tabBar.xMax, height - topBar.yMax);
            var modal = new Rect(tabBar.xMax, 0f, width - tabBar.xMax, height);

            return new HudLayout(topBar, world, tabBar, modal, dockScale);
        }

        private static float ResolveDockScale(int width, int height)
        {
            var groupHeight = DockButtonCount * DockButtonHeight + (DockButtonCount - 1) * DockGap;
            var byHeight = height * DockHeightFill / groupHeight;
            var byWidth = width * DockMaxWidthRatio / DockButtonWidth;
            return CrispScale(Mathf.Min(byWidth, byHeight));
        }

        public static float CrispSize(float desiredSize, int baseSize)
        {
            return CrispScale(desiredSize / baseSize) * baseSize;
        }

        public static float CrispScale(float exactScale)
        {
            var exact = Mathf.Max(1f, exactScale);
            var whole = Mathf.Floor(exact);

            return whole / exact >= IntegerScaleTolerance ? whole : exact;
        }
    }
}
