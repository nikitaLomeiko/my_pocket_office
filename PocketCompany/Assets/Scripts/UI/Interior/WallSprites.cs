using System.Collections.Generic;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public static class WallSprites
    {
        public const int WindowHeight = 112;
        public const int DoorHeight = 86;

        private const string Folder = "Office/Walls/";

        private static readonly Vector2 WindowBack = new(8, 107);
        private static readonly Vector2 WindowLeft = new(64, 107);
        private static readonly Vector2 PanoramicBack = new(6, 114);
        private static readonly Vector2 PanoramicLeft = new(158, 114);
        private static readonly Vector2 DoorBack = new(3, 84);
        private static readonly Vector2 DoorLeft = new(45, 84);

        private static readonly Dictionary<string, (Vector2 Back, Vector2 Left)> Anchors = new()
        {
            ["window_white"] = (WindowBack, WindowLeft),
            ["window_dark"] = (WindowBack, WindowLeft),
            ["window_grey"] = (WindowBack, WindowLeft),
            ["window_panoramic"] = (PanoramicBack, PanoramicLeft),
            ["door_wood"] = (DoorBack, DoorLeft),
            ["door_dark"] = (DoorBack, DoorLeft),
            ["door_red"] = (DoorBack, DoorLeft),
            ["door_glass"] = (DoorBack, DoorLeft),
            ["door_metal"] = (DoorBack, DoorLeft),
            ["door_black"] = (DoorBack, DoorLeft)
        };

        public static string TextureName(WallItem item, WallSide wall)
        {
            return Folder + item.Id + (wall == WallSide.Back ? "_back" : "_left");
        }

        public static Vector2 Anchor(WallItem item, WallSide wall)
        {
            if (!Anchors.TryGetValue(item.Id, out var anchors))
            {
                return Vector2.zero;
            }

            return wall == WallSide.Back ? anchors.Back : anchors.Left;
        }

        public static float Height(WallItem item)
        {
            return item.Id.StartsWith("door") ? DoorHeight : WindowHeight;
        }
    }
}
