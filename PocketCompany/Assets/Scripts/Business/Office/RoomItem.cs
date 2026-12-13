namespace PocketCompany.Business
{
    public sealed class RoomItem
    {
        public RoomItem(string id, string name, string description, int size, long price, params StatBonus[] bonuses)
        {
            Id = id;
            Name = name;
            Description = description;
            Size = size;
            Price = price;
            Bonuses = bonuses;
        }

        public string Id { get; }

        public string Name { get; }

        public string Description { get; }

        public int Size { get; }

        public long Price { get; }

        public StatBonus[] Bonuses { get; }

        public string IconImage => $"Shop/Rooms/{Id}_icon";

        public string PreviewImage => $"Shop/Rooms/{Id}";
    }
}
