using System;

namespace PocketCompany.Business
{
    public enum OrderType
    {
        Development,
        Support,
        FeatureRework,
        Seo,
        Outsourcing
    }

    public static class OrderTypeInfo
    {
        public static string Caption(OrderType type)
        {
            return type switch
            {
                OrderType.Development => "One-off development",
                OrderType.Support => "Technical support",
                OrderType.FeatureRework => "Feature rework",
                OrderType.Seo => "SEO support",
                OrderType.Outsourcing => "Outsourcing",
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }

        public static string IconName(OrderType type)
        {
            return type switch
            {
                OrderType.Development => "order_development",
                OrderType.Support => "order_support",
                OrderType.FeatureRework => "order_feature",
                OrderType.Seo => "order_seo",
                OrderType.Outsourcing => "order_outsourcing",
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }
    }
}
