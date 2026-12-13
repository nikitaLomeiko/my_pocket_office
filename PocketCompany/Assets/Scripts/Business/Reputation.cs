using System;

namespace PocketCompany.Business
{
    public static class Reputation
    {
        public const int MaxDifficulty = 5;

        private static readonly int[] TierThresholds = { 0, 20, 60, 150, 400 };
        private static readonly string[] TierNames = { "Unknown", "Local", "Known", "Respected", "Famous" };
        private static readonly int[] OrderIntervalHours = { 6, 4, 3, 2, 1 };

        public static int MaxTier => TierThresholds.Length - 1;

        public static int Tier(int reputation)
        {
            var tier = 0;

            for (var i = 0; i < TierThresholds.Length; i++)
            {
                if (reputation >= TierThresholds[i])
                {
                    tier = i;
                }
            }

            return tier;
        }

        public static string TierName(int reputation)
        {
            return TierNames[Tier(reputation)];
        }

        public static int NextTierThreshold(int reputation)
        {
            var tier = Tier(reputation);
            return tier >= MaxTier ? -1 : TierThresholds[tier + 1];
        }

        public static int OrderIntervalWorkHours(int reputation)
        {
            return OrderIntervalHours[Tier(reputation)];
        }

        public static int MaxAvailableOrders(int reputation)
        {
            return 3 + Tier(reputation);
        }

        public static int OrdersPerDay(int reputation)
        {
            return 5 + Tier(reputation);
        }

        public static int MaxOrderDifficulty(int reputation)
        {
            return Math.Min(MaxDifficulty, Tier(reputation) + 1);
        }

        public static float RewardMultiplier(int reputation)
        {
            return 1f + Tier(reputation) * 0.1f;
        }
    }
}
