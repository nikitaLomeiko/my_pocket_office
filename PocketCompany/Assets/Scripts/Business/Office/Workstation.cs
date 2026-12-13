namespace PocketCompany.Business
{
    public sealed class Workstation
    {
        public Workstation(RoomInstance room, PlacedFurniture desk, PlacedFurniture chair)
        {
            Room = room;
            Desk = desk;
            Chair = chair;
        }

        public RoomInstance Room { get; }

        public PlacedFurniture Desk { get; }

        public PlacedFurniture Chair { get; }

        public bool SameAs(Workstation other)
        {
            return other != null && other.Desk == Desk && other.Chair == Chair;
        }
    }
}
