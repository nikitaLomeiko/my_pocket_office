using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public static class FurnitureSprites
    {
        private const string Folder = "Office/";
        private const string BackrestSuffix = "_backrest";

        private static readonly string[] FacingSuffixes = { "_left", "_right", "_back_left", "_back_right" };

        public static string TextureName(FurnitureItem item, int facing)
        {
            return Folder + item.Id + FacingSuffixes[facing];
        }

        public static string BackrestTextureName(FurnitureItem item, int facing)
        {
            return TextureName(item, facing) + BackrestSuffix;
        }

        public static Vector2 Anchor(FurnitureItem item, int facing)
        {
            return FurnitureAnchors.All.TryGetValue(item.Id, out var anchors) ? anchors[facing] : Vector2.zero;
        }

        public static Vector2 FootprintOffset(FurnitureItem item, int facing)
        {
            var sideways = PlacedFurniture.IsSideways(facing);
            var unitsA = sideways ? item.FootprintB : item.FootprintA;
            var unitsB = sideways ? item.FootprintA : item.FootprintB;
            var cellsA = PlacedFurniture.CellsAlongA(item, facing);
            var cellsB = PlacedFurniture.CellsAlongB(item, facing);

            return new Vector2(EvenHalf(cellsA * PlacedFurniture.CellUnits - unitsA), EvenHalf(cellsB * PlacedFurniture.CellUnits - unitsB));
        }

        private static int EvenHalf(int value)
        {
            var half = value / 2;
            return half - half % 2;
        }
    }
}
