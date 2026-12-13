using System;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class ShopColor
    {
        public string Name { get; set; }

        public Color Color { get; set; }

        public bool Selected { get; set; }

        public Action Select { get; set; }
    }
}
