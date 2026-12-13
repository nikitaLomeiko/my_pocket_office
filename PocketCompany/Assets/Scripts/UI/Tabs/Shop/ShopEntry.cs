using System;
using System.Collections.Generic;
using PocketCompany.Business;

namespace PocketCompany.UI.Tabs
{
    public sealed class ShopEntry
    {
        public string Tag { get; set; }

        public string Name { get; set; }

        public string Info { get; set; }

        public string Description { get; set; }

        public string CardImage { get; set; }

        public string PreviewImage { get; set; }

        public bool SmoothPreview { get; set; }

        public string PriceText { get; set; }

        public string Badge { get; set; }

        public StatBonus[] Bonuses { get; set; }

        public string ActionCaption { get; set; }

        public bool ActionEnabled { get; set; }

        public bool NeedsMoney { get; set; }

        public Func<bool> Action { get; set; }

        public string SuccessText { get; set; }

        public string SpentText { get; set; }

        public IReadOnlyList<ShopColor> Colors { get; set; }
    }
}
