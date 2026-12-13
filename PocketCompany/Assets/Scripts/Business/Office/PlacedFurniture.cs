namespace PocketCompany.Business
{
    public sealed class PlacedFurniture
    {
        public const int TileUnits = 32;
        public const int CellsPerTile = 2;
        public const int CellUnits = TileUnits / CellsPerTile;
        public const int FacingCount = 4;

        public PlacedFurniture(FurnitureItem item, int cellA, int cellB, int facing)
        {
            Item = item;
            CellA = cellA;
            CellB = cellB;
            Facing = facing;
        }

        public FurnitureItem Item { get; }

        public int CellA { get; private set; }

        public int CellB { get; private set; }

        public int Facing { get; private set; }

        public int CellsA => CellsAlongA(Item, Facing);

        public int CellsB => CellsAlongB(Item, Facing);

        public static bool IsSideways(int facing)
        {
            return facing % 2 == 1;
        }

        public static int CellsAlongA(FurnitureItem item, int facing)
        {
            return Tiles(IsSideways(facing) ? item.FootprintB : item.FootprintA);
        }

        public static int CellsAlongB(FurnitureItem item, int facing)
        {
            return Tiles(IsSideways(facing) ? item.FootprintA : item.FootprintB);
        }

        public void MoveTo(int cellA, int cellB)
        {
            CellA = cellA;
            CellB = cellB;
        }

        public void SetFacing(int facing)
        {
            Facing = facing;
        }

        private static int Tiles(int units)
        {
            return (units + CellUnits - 1) / CellUnits;
        }
    }
}
