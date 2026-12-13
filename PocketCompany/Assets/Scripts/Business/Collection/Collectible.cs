using System;

namespace PocketCompany.Business.Collection
{
    public sealed class Collectible
    {
        private const double PrestigeDivider = 12.0;

        public Collectible(string id, string name, string description, long price)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
        }

        public string Id { get; }

        public string Name { get; }

        public string Description { get; }

        public long Price { get; }

        public int Prestige => (int)Math.Round(Math.Sqrt(Price) / PrestigeDivider);

        public string CardImage => $"Shop/Collection/{Id}_card";

        public string PreviewImage => $"Shop/Collection/{Id}";
    }
}
