namespace PocketCompany.Business
{
    public enum WallSide
    {
        Back,
        Left
    }

    public sealed class WallItem
    {
        public WallItem(string id, string name, string description, long price, int lengthUnits, params StatBonus[] bonuses)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            LengthUnits = lengthUnits;
            Bonuses = bonuses;
        }

        public string Id { get; }

        public string Name { get; }

        public string Description { get; }

        public long Price { get; }

        public int LengthUnits { get; }

        public int LengthCells => LengthUnits / PlacedFurniture.CellUnits;

        public StatBonus[] Bonuses { get; }

        public string CardImage => $"Shop/Walls/{Id}_card";

        public string PreviewImage => $"Office/Walls/{Id}_back";
    }
}
