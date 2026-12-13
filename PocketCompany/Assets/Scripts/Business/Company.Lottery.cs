using System;
using System.Linq;
using PocketCompany.Business.Lottery;
using PocketCompany.Economy;

namespace PocketCompany.Business
{
    public sealed partial class Company
    {
        private int _pendingPrize = -1;
        private long _pendingMoney;
        private long _jackpot;

        public int Tickets { get; private set; }

        public long TicketPrice => LotteryCatalog.BaseTicketPrice + LotteryCatalog.TicketPricePerLevel * Level;

        public long Jackpot => Math.Max(_jackpot, (long)Math.Round(TicketPrice * LotteryCatalog.JackpotSeedTickets / 10.0) * 10);

        public int LuckMeter { get; private set; }

        public bool HasPendingPrize => _pendingPrize >= 0;

        public long PendingMoney => _pendingMoney;

        public bool TryBuyTicket()
        {
            if (!Wallet.TrySpend(CurrencyType.Dollars, TicketPrice))
            {
                return false;
            }

            Tickets++;
            return true;
        }

        public bool TrySpin(out int prizeIndex, out long money)
        {
            prizeIndex = -1;
            money = 0;

            if (Tickets <= 0 || HasPendingPrize)
            {
                return false;
            }

            var lucky = _random.NextDouble() < LuckMeter * LotteryCatalog.LuckPerMiss;
            var prize = lucky ? LotteryCatalog.RollWin(_random) : LotteryCatalog.Roll(_random);
            Tickets--;
            Stats.Spins++;
            _jackpot = Jackpot + (long)Math.Round(TicketPrice * LotteryCatalog.JackpotShare);
            LuckMeter = prize.IsWin ? 0 : Math.Min(LuckMeter + 1, LotteryCatalog.LuckMeterMax);
            _pendingPrize = LotteryCatalog.All.ToList().IndexOf(prize);
            _pendingMoney = prize.Kind == PrizeKind.Jackpot ? Jackpot : PrizeMoney(prize, TicketPrice);

            if (prize.Kind == PrizeKind.Jackpot)
            {
                _jackpot = 0;
            }

            prizeIndex = _pendingPrize;
            money = _pendingMoney;
            return true;
        }

        public static long PrizeMoney(LotteryPrize prize, long ticketPrice)
        {
            return prize.Kind == PrizeKind.Money ? (long)Math.Round(prize.Amount * ticketPrice / 5.0) * 5 : 0;
        }

        public void ClaimPrize()
        {
            if (!HasPendingPrize)
            {
                return;
            }

            var prize = LotteryCatalog.All[_pendingPrize];
            var money = _pendingMoney;
            _pendingPrize = -1;
            _pendingMoney = 0;

            switch (prize.Kind)
            {
                case PrizeKind.Money:
                case PrizeKind.Jackpot:
                    if (money > 0)
                    {
                        Wallet.Add(CurrencyType.Dollars, money);
                        Stats.TotalEarned += money;
                    }

                    break;
                case PrizeKind.Gold:
                    Wallet.Add(CurrencyType.GoldCoins, (long)prize.Amount);
                    break;
                case PrizeKind.Tickets:
                    Tickets += (int)prize.Amount;
                    break;
                case PrizeKind.Fame:
                    AddReputation((int)prize.Amount);
                    break;
                case PrizeKind.Boost:
                    ActivateBoost();
                    break;
                case PrizeKind.Hero:
                    ActivateSuper();
                    break;
                case PrizeKind.Energy:
                    foreach (var employee in _employees.Where(employee => !employee.IsSuper))
                    {
                        employee.AddFatigue(-Employee.MaxFatigue);
                    }

                    break;
                case PrizeKind.Elixir:
                    var lucky = _employees.Where(CanUseElixir).OrderBy(_ => _random.Next()).FirstOrDefault();

                    if (lucky != null)
                    {
                        GainExperience(lucky, lucky.ExperienceToNext - lucky.Experience);
                    }
                    else
                    {
                        Wallet.Add(CurrencyType.GoldCoins, GoldItems.ElixirPrice);
                    }

                    break;
            }
        }

        private void RestoreLottery(int tickets, int pending, long money, long jackpot, int luck)
        {
            Tickets = Math.Max(0, tickets);
            _jackpot = Math.Max(0, jackpot);
            LuckMeter = Math.Clamp(luck, 0, LotteryCatalog.LuckMeterMax);
            _pendingPrize = pending >= 0 && pending < LotteryCatalog.All.Count ? pending : -1;
            _pendingMoney = money;
            ClaimPrize();
        }
    }
}
