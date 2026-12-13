using System;
using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business.Lottery
{
    public static class LotteryCatalog
    {
        public const float BigWinShare = 3f;
        public const long BaseTicketPrice = 50;
        public const long TicketPricePerLevel = 75;
        public const double JackpotSeedTickets = 8;
        public const double JackpotShare = 0.06;
        public const int LuckMeterMax = 12;
        public const double LuckPerMiss = 0.06;

        public static readonly IReadOnlyList<LotteryPrize> All = new[]
        {
            new LotteryPrize(PrizeKind.Money, 0.1f, 20, "money"),
            new LotteryPrize(PrizeKind.Money, 0.3f, 20, "money"),
            new LotteryPrize(PrizeKind.Money, 0.5f, 15, "money"),
            new LotteryPrize(PrizeKind.Money, 1f, 12, "money"),
            new LotteryPrize(PrizeKind.Money, 1.5f, 7, "bonus_small"),
            new LotteryPrize(PrizeKind.Money, 2f, 4.5, "bonus_medium"),
            new LotteryPrize(PrizeKind.Money, 3f, 2.5, "bonus_medium"),
            new LotteryPrize(PrizeKind.Money, 5f, 1.2, "bonus_large"),
            new LotteryPrize(PrizeKind.Money, 10f, 0.4, "bonus_large"),
            new LotteryPrize(PrizeKind.Tickets, 2f, 2, "lucky"),
            new LotteryPrize(PrizeKind.Gold, 2f, 2.5, "coin_gold"),
            new LotteryPrize(PrizeKind.Gold, 10f, 0.5, "coin_gold"),
            new LotteryPrize(PrizeKind.Fame, 10f, 1.5, "reputation"),
            new LotteryPrize(PrizeKind.Boost, 1f, 1.5, "item_boost"),
            new LotteryPrize(PrizeKind.Hero, 1f, 0.6, "item_hero"),
            new LotteryPrize(PrizeKind.Energy, 1f, 1.5, "item_energy"),
            new LotteryPrize(PrizeKind.Elixir, 1f, 0.7, "item_elixir"),
            new LotteryPrize(PrizeKind.Jackpot, 1f, 0.5, "level_star")
        };

        public static double TotalWeight => All.Sum(prize => prize.Weight);

        public static double PaybackChance => All.Where(prize => prize.IsWin).Sum(prize => prize.Weight) / TotalWeight;

        public static int IndexOf(LotteryPrize prize)
        {
            return All.ToList().IndexOf(prize);
        }

        public static LotteryPrize Roll(Random random)
        {
            return Roll(random, All);
        }

        public static LotteryPrize RollWin(Random random)
        {
            return Roll(random, All.Where(prize => prize.IsWin && prize.Kind != PrizeKind.Jackpot).ToList());
        }

        private static LotteryPrize Roll(Random random, IReadOnlyList<LotteryPrize> prizes)
        {
            var roll = random.NextDouble() * prizes.Sum(prize => prize.Weight);

            foreach (var prize in prizes)
            {
                roll -= prize.Weight;

                if (roll < 0)
                {
                    return prize;
                }
            }

            return prizes[0];
        }
    }
}
