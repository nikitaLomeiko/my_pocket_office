namespace PocketCompany.Business
{
    public sealed class RoomInstance
    {
        public RoomInstance(int id, RoomItem room, Office owner = null)
        {
            Id = id;
            Room = room;
            Owner = owner;
            Layout = new RoomLayout(room);
        }

        public Office Owner { get; }

        public int Id { get; }

        public RoomItem Room { get; }

        public RoomLayout Layout { get; }

        public RoomFinish Wallpaper { get; private set; } = RoomFinishCatalog.DefaultWallpaper;

        public RoomFinish Floor { get; private set; } = RoomFinishCatalog.DefaultFloor;

        public bool IsPlaced { get; private set; }

        public int GridA { get; private set; }

        public int GridB { get; private set; }

        public int Extent => Room.Size * PlacedFurniture.TileUnits;

        public int Pitch => Extent + Office.WallThickness;

        public int OriginA => GridA * Pitch;

        public int OriginB => GridB * Pitch;

        public bool Contains(float a, float b)
        {
            return IsPlaced && a >= OriginA && b >= OriginB && a < OriginA + Extent && b < OriginB + Extent;
        }

        public void PlaceAt(int gridA, int gridB)
        {
            RoomLayout.Touch();
            GridA = gridA;
            GridB = gridB;
            IsPlaced = true;
        }

        public void Apply(RoomFinish finish)
        {
            if (finish.Kind == RoomFinishKind.Wallpaper)
            {
                Wallpaper = finish;
            }
            else
            {
                Floor = finish;
            }
        }

        public bool Uses(RoomFinish finish)
        {
            return Wallpaper == finish || Floor == finish;
        }

        public void TakeDown()
        {
            RoomLayout.Touch();
            IsPlaced = false;
        }
    }
}
