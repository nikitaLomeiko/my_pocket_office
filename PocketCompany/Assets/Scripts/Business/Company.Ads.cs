using System;
using System.Collections.Generic;
using System.Linq;
using PocketCompany.Economy;

namespace PocketCompany.Business
{
    public sealed partial class Company
    {
        private const long FreeCashBase = 100;
        private const long FreeCashPerLevel = 100;
        private const long MinRescueCapital = 500;
        private const int RescuePayrollDays = 2;

        private static readonly Dictionary<AdPlacement, int> DailyAdLimits = new()
        {
            [AdPlacement.SkipNight] = 2,
            [AdPlacement.RefreshOrders] = 2,
            [AdPlacement.RefreshCandidates] = 2,
            [AdPlacement.FreeCash] = 5
        };

        private readonly int[] _adsToday = new int[Enum.GetValues(typeof(AdPlacement)).Length];

        public bool BankruptcyAdUsed { get; private set; }

        public long FreeCashAmount => FreeCashBase + FreeCashPerLevel * Level;

        public long RescueCapital => Math.Max(MinRescueCapital, Payroll * RescuePayrollDays);

        public int AdsLeft(AdPlacement placement)
        {
            return DailyAdLimits.TryGetValue(placement, out var limit) ? Math.Max(0, limit - _adsToday[(int)placement]) : int.MaxValue;
        }

        public bool CanWatchAd(AdPlacement placement)
        {
            return placement == AdPlacement.Bankruptcy ? IsBankrupt && !BankruptcyAdUsed : AdsLeft(placement) > 0;
        }

        public bool CanHalveWithAd(WorkItem work)
        {
            return work.IsInProgress && !work.AdUsed && !work.IsFinished;
        }

        public bool RewardAd(AdPlacement placement, WorkItem work = null, WorkResult result = null)
        {
            if (!CanWatchAd(placement))
            {
                return false;
            }

            switch (placement)
            {
                case AdPlacement.RefreshOrders:
                    RollOrders();
                    break;
                case AdPlacement.RefreshCandidates:
                    RollCandidates();
                    break;
                case AdPlacement.FreeCash:
                    Wallet.Add(CurrencyType.Dollars, FreeCashAmount);
                    Stats.TotalEarned += FreeCashAmount;
                    break;
                case AdPlacement.Bankruptcy:
                    Wallet.Add(CurrencyType.Dollars, Debt + RescueCapital);
                    BankruptcyAdUsed = true;
                    Notify("A sponsor covered the debt. This rescue works only once!", InboxKind.Good);
                    break;
                case AdPlacement.HalfTime:
                    if (work == null || !CanHalveWithAd(work))
                    {
                        return false;
                    }

                    work.UseAd();
                    work.AddProgress((work.EffortHours - work.Progress) / 2f);
                    FinishIfDone(work);
                    break;
                case AdPlacement.LevelDouble:
                    if (result == null)
                    {
                        return false;
                    }

                    if (result.Reward > 0)
                    {
                        Wallet.Add(CurrencyType.Dollars, result.Reward);
                        Stats.TotalEarned += result.Reward;
                    }

                    if (result.Gold > 0)
                    {
                        Wallet.Add(CurrencyType.GoldCoins, result.Gold);
                    }

                    break;
            }

            _adsToday[(int)placement]++;
            Stats.AdsWatched++;
            return true;
        }

        private void ResetDailyAds()
        {
            Array.Clear(_adsToday, 0, _adsToday.Length);
        }

        private List<int> SaveAds()
        {
            return _adsToday.ToList();
        }

        private void RestoreAds(List<int> counts, bool bankruptcyUsed)
        {
            ResetDailyAds();

            for (var i = 0; i < counts.Count && i < _adsToday.Length; i++)
            {
                _adsToday[i] = counts[i];
            }

            BankruptcyAdUsed = bankruptcyUsed;
        }
    }
}
