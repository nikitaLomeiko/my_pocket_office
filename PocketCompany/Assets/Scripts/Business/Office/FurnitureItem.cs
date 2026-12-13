using System.Linq;

namespace PocketCompany.Business
{
    public sealed class FurnitureItem
    {
        public FurnitureItem(
            string id,
            string name,
            string description,
            FurnitureCategory category,
            long price,
            int footprintA,
            int footprintB,
            params StatBonus[] bonuses)
        {
            Id = id;
            Name = name;
            Description = description;
            Category = category;
            Price = price;
            FootprintA = footprintA;
            FootprintB = footprintB;
            Bonuses = bonuses;
            ModelId = id;
            ModelName = name;
        }

        public string Id { get; }

        public string Name { get; }

        public string Description { get; }

        public FurnitureCategory Category { get; }

        public string ModelId { get; private set; }

        public string ModelName { get; private set; }

        public string ColorName { get; private set; }

        public string ColorHex { get; private set; }

        public bool HasColor => ColorName != null;

        public long Price { get; }

        public int FootprintA { get; }

        public int FootprintB { get; }

        public StatBonus[] Bonuses { get; }

        public bool IsDesk => Bonuses.Any(bonus => bonus.Stat == OfficeStat.Workplaces && bonus.Value > 0);

        public bool IsSeat => Category == FurnitureCategory.Chair;

        public string CardImage => $"Shop/Furniture/{Id}_card";

        public string PreviewImage => $"Shop/Furniture/{Id}";

        public FurnitureItem Variant(string modelId, string modelName, string colorName, string colorHex)
        {
            ModelId = modelId;
            ModelName = modelName;
            ColorName = colorName;
            ColorHex = colorHex;
            return this;
        }
    }
}
