namespace PocketCompany.Business
{
    public sealed class RoomFinish
    {
        public RoomFinish(string id, string name, string description, RoomFinishKind kind, long price)
        {
            Id = id;
            Name = name;
            Description = description;
            Kind = kind;
            Price = price;
        }

        public string Id { get; }

        public string Name { get; }

        public string Description { get; }

        public RoomFinishKind Kind { get; }

        public long Price { get; }

        public bool IsFree => Price == 0;

        public string Key => $"{Prefix}_{Id}";

        public string CardImage => $"Shop/Decor/{Key}_card";

        public string TextureName(bool cutaway)
        {
            return cutaway ? $"Office/Rooms/{Key}_cutaway" : $"Office/Rooms/{Key}";
        }

        private string Prefix => Kind == RoomFinishKind.Wallpaper ? "walls" : "floor";
    }
}
