namespace PocketCompany.Business
{
    public enum RoomSide
    {
        East,
        South,
        West,
        North
    }

    public static class RoomSides
    {
        public static readonly RoomSide[] All = { RoomSide.North, RoomSide.East, RoomSide.South, RoomSide.West };

        public static (int A, int B) Step(RoomSide side)
        {
            return side switch
            {
                RoomSide.East => (1, 0),
                RoomSide.South => (0, 1),
                RoomSide.West => (-1, 0),
                _ => (0, -1)
            };
        }
    }
}
