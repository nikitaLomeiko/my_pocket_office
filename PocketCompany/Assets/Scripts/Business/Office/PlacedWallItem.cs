namespace PocketCompany.Business
{
    public sealed class PlacedWallItem
    {
        public PlacedWallItem(WallItem item, WallSide wall, int cell)
        {
            Item = item;
            Wall = wall;
            Cell = cell;
        }

        public WallItem Item { get; }

        public WallSide Wall { get; private set; }

        public int Cell { get; private set; }

        public void MoveTo(WallSide wall, int cell)
        {
            Wall = wall;
            Cell = cell;
        }
    }
}
