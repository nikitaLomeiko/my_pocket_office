using System;
using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Business.Quests;
using PocketCompany.Core.Calendar;
using PocketCompany.Economy;

public static class ProgramEcon
{
    private static readonly (int A, int B)[] Spots = { (1, 1), (5, 1), (9, 1), (1, 8), (5, 8), (9, 8) };

    public static void Main(string[] args)
    {
        var days = 40;
        var runs = new List<Dictionary<int, string>>();
        var milestones = new Dictionary<string, List<int>>();

        for (var seed = 1; seed <= 6; seed++)
        {
            var bot = new Bot(seed);
            bot.Run(days, seed == 1);

            foreach (var pair in bot.Milestones)
            {
                if (!milestones.TryGetValue(pair.Key, out var list))
                {
                    milestones[pair.Key] = list = new List<int>();
                }

                list.Add(pair.Value);
            }
        }

        Console.WriteLine();
        Console.WriteLine("MILESTONES (game day reached, per seed; 1 game day = 24 real min, workday = 9 min)");

        foreach (var pair in milestones.OrderBy(pair => pair.Value.Average()))
        {
            Console.WriteLine($"  {pair.Key,-28} avg day {pair.Value.Average(),5:0.0}  [{string.Join(",", pair.Value)}]  ({pair.Value.Count}/6 runs)");
        }
    }

    public static Company Play(int seed, int days, int extraHours)
    {
        var bot = new Bot(seed);
        bot.Run(days, false, extraHours);
        return bot.Company;
    }

    private sealed class Bot
    {
        private readonly Company _c;
        private readonly int _seed;
        private int _hour;
        private long _earnOrders, _earnProjects, _earnQuests, _earnLevels, _earnOther;
        private long _spentHire, _spentFurniture, _spentRooms, _spentBonus, _spentBills;
        private long _wagesStart;
        private long _idleHours, _staffHours, _goldExchanged;

        public Dictionary<string, int> Milestones { get; } = new();

        public Company Company => _c;

        public Bot(int seed)
        {
            _seed = seed;
            _c = new Company(new WorkSchedule(9, 18), seed * 7919);
            _c.EventsEnabled = true;
            _c.Owner.TryRename("Sim Co");
            _hour = 9;
            _c.SyncTime(1, 9);
            Buy("desk_computer");
            Buy("office_chair");
            PlaceWorkstations();
            _c.Wallet.Add(CurrencyType.Dollars, Company.TutorialRewardMoney);
            _c.Wallet.Add(CurrencyType.GoldCoins, Company.TutorialRewardGold);
        }

        public void Run(int days, bool verbose, int extraHours = 0)
        {
            if (verbose)
            {
                Console.WriteLine("day  money   gold staff ws rooms rep lvl  ordDone live  +orders +proj +quest +lvl +other | -wage -hire -furn -room -bonus -bills");
            }

            var total = 24 * days + extraHours;
            var lastDay = 1;

            for (var step = 0; step < total; step++)
            {
                _hour++;
                var day = _hour / 24 + 1;
                var hour = _hour % 24;
                var payroll = _c.Payroll;

                if (verbose && hour == 12 && (day == 10 || day == 20))
                {
                    Dump();
                }

                if (day != lastDay)
                {
                    var before = _c.Wallet.GetBalance(CurrencyType.Dollars);
                    _c.SyncTime(day, hour);
                    _c.OnDayStarted(day);
                    _wagesStart += payroll;

                    if (verbose)
                    {
                        Report(lastDay);
                    }

                    lastDay = day;
                }

                _c.SyncTime(day, hour);
                _c.OnHourChanged(hour);
                Act(day);
            }
        }

        private void Report(int day)
        {
            var live = _c.Projects.Count(p => p.Status == ProjectStatus.Released || p.Status == ProjectStatus.Broken);
            Console.WriteLine(
                $"{day,3} {_c.Wallet.GetBalance(CurrencyType.Dollars),7} {_c.Wallet.GetBalance(CurrencyType.GoldCoins),5} {_c.Employees.Count,4} {_c.WorkstationCount,3} {_c.Office.Placed.Count(),4} {_c.ReputationPoints,4} {CompanyLevel.Level(_c.ReputationPoints),3} {_c.Stats.OrdersCompleted,7} {live,4}  {_earnOrders,7} {_earnProjects,6} {_earnQuests,5} {_earnLevels,5} {_earnOther,5} | {_wagesStart,5} {_spentHire,5} {_spentFurniture,5} {_spentRooms,5} {_spentBonus,5} {_spentBills,5} idle {(_staffHours == 0 ? 0 : 100 * _idleHours / _staffHours),3}% offers {_c.AvailableOrders.Count} exch {_goldExchanged}");
        }

        public void Dump()
        {
            Console.WriteLine("  idle: " + string.Join(", ", _c.Employees.Where(e => !e.IsBusy).Select(e => $"{e.Specialty}/{e.Level} f{e.Fatigue} sick{e.IsSick} away{e.IsAway}")));
            Console.WriteLine("  busy: " + string.Join(", ", _c.Employees.Where(e => e.IsBusy).Select(e => $"{e.Specialty}/{e.Level} on {e.CurrentWork.Title}")));
            foreach (var o in _c.AvailableOrders)
            {
                Console.WriteLine($"  offer d{o.Difficulty} {o.Type} {o.Reward} eff{o.EffortHours}: " + string.Join(" ", o.Requirements.Select(r => $"{r.Specialty}/{r.MinLevel}")));
            }
            foreach (var o in _c.ActiveOrders)
            {
                Console.WriteLine($"  active {o.Title} {o.ProgressRatio:P0} waiting{o.IsWaitingForStaff}");
            }
        }

        private void Mark(string name, int day)
        {
            if (!Milestones.ContainsKey(name))
            {
                Milestones[name] = day;
            }
        }

        private void Act(int day)
        {
            Collect();
            ClaimQuests();

            if (_c.Wallet.GetBalance(CurrencyType.Dollars) < _c.Payroll + _c.UnpaidTotal && _c.Wallet.GetBalance(CurrencyType.GoldCoins) >= 10)
            {
                _c.TryExchangeGold(10);
                _goldExchanged += 10;
            }

            PayBills();

            var money = _c.Wallet.GetBalance(CurrencyType.Dollars);

            if (money >= 5000) Mark("money 5k", day);
            if (money >= 20000) Mark("money 20k", day);
            if (money >= 100000) Mark("money 100k", day);
            if (_c.Employees.Count >= 3) Mark("3 staff", day);
            if (_c.Employees.Count >= 6) Mark("6 staff", day);
            if (_c.Employees.Count >= 10) Mark("10 staff", day);
            if (_c.Employees.Count >= 15) Mark("15 staff", day);
            if (_c.Office.Placed.Count() >= 2) Mark("2 rooms", day);
            if (_c.Office.Placed.Count() >= 3) Mark("3 rooms", day);
            if (_c.Stats.ProjectsReleased >= 1) Mark("first project live", day);
            if (_c.Stats.ProjectsReleased >= 3) Mark("3 projects live", day);
            if (_c.Stats.ProjectsReleased >= 6) Mark("6 projects live", day);
            if (_c.Employees.Any(e => e.Level >= EmployeeLevel.Senior)) Mark("has senior", day);
            if (_c.Employees.Any(e => e.Level >= EmployeeLevel.Lead)) Mark("has lead", day);

            for (var tier = 1; tier <= Reputation.MaxTier; tier++)
            {
                if (Reputation.Tier(_c.ReputationPoints) >= tier) Mark($"rep tier {tier}", day);
            }

            foreach (var level in new[] { 3, 5, 8, 10, 15 })
            {
                if (CompanyLevel.Level(_c.ReputationPoints) >= level) Mark($"level {level}", day);
            }

            if (_c.Stats.ProjectsReleased >= 1 && _c.Projects.Any(p => p.Status == ProjectStatus.Released && p.Requirements.Length >= 3)) Mark("big project live", day);
            if (_c.Projects.Last().Status == ProjectStatus.Released) Mark("OS released", day);

            if (!_c.IsOfficeOpen)
            {
                return;
            }

            foreach (var project in _c.Projects.Where(p => p.IsBroken).ToArray())
            {
                _c.TryStartRepair(project);
            }

            foreach (var order in _c.AvailableOrders.Where(o => !o.IsOutsourcing).OrderByDescending(o => o.Reward).ToArray())
            {
                _c.TryAccept(order);
            }

            foreach (var order in _c.AvailableOrders.Where(o => o.IsOutsourcing).ToArray())
            {
                if (_c.Employees.Count(e => !e.IsBusy) >= 2)
                {
                    _c.TryAccept(order);
                }
            }

            var idle = _c.Employees.Count(e => !e.IsBusy);
            var hour = _hour % 24;

            if (idle >= 1 && hour >= 15 && _c.Wallet.GetBalance(CurrencyType.Dollars) > _c.Payroll * 3)
            {
                foreach (var project in _c.Projects.Where(p => p.Status == ProjectStatus.Available && _c.IsUnlocked(p)).OrderByDescending(p => p.HourlyIncome).ToArray())
                {
                    if (_c.TryStartProject(project))
                    {
                        break;
                    }
                }
            }

            _idleHours += _c.Employees.Count(e => !e.IsBusy && !e.IsAway);
            _staffHours += _c.Employees.Count;

            if (_c.Employees.Count > 0 && _c.Employees.Average(e => e.FatigueValue) > 55)
            {
                var cost = _c.BonusCost(BonusTier.Medium);

                if (_c.Wallet.GetBalance(CurrencyType.Dollars) > cost * 3 && _c.TryPayBonus(BonusTier.Medium))
                {
                    _spentBonus += cost;
                }
            }

            Grow();
        }

        private void Grow()
        {
            var reserve = _c.Payroll * 4 + 200;

            for (var attempt = 0; attempt < 3; attempt++)
            {
                var money = _c.Wallet.GetBalance(CurrencyType.Dollars);
                var missing = MissingRequirements();
                var candidate = _c.Candidates
                    .Where(c => c.HireCost + reserve + c.DailyWage * 4 <= money)
                    .Select(c => (Candidate: c, Score: missing.Count(r => r.IsMetBy(c))))
                    .Where(pair => pair.Score > 0)
                    .OrderByDescending(pair => pair.Score)
                    .ThenBy(pair => pair.Candidate.HireCost)
                    .Select(pair => pair.Candidate)
                    .FirstOrDefault();

                if (candidate == null)
                {
                    return;
                }

                if (!_c.HasFreeWorkstation())
                {
                    if (money < 700 + reserve + candidate.HireCost || !AddWorkstation())
                    {
                        return;
                    }
                }

                var cost = candidate.HireCost;

                if (_c.TryHire(candidate))
                {
                    _spentHire += cost;
                }
            }
        }

        private List<StaffRequirement> MissingRequirements()
        {
            var missing = new List<StaffRequirement>();
            var work = _c.AvailableOrders.Where(o => !o.IsOutsourcing).Select(o => o.Requirements)
                .Concat(_c.Projects.Where(p => p.Status == ProjectStatus.Available && _c.IsUnlocked(p)).Take(2).Select(p => p.Requirements));

            foreach (var requirements in work)
            {
                var free = _c.Employees.Where(e => !e.IsBusy).ToList();

                foreach (var requirement in requirements.OrderByDescending(r => r.MinLevel))
                {
                    var match = free.FirstOrDefault(requirement.IsMetBy);

                    if (match == null)
                    {
                        missing.Add(requirement);
                    }
                    else
                    {
                        free.Remove(match);
                    }
                }
            }

            return missing;
        }

        private bool AddWorkstation()
        {
            var room = _c.Office.Placed.FirstOrDefault(r => FreeSpot(r) >= 0);

            if (room == null)
            {
                var item = RoomCatalog.All[0];
                var spot = _c.Office.FreeSpots().FirstOrDefault();
                var price = item.Price;

                if (_c.Wallet.GetBalance(CurrencyType.Dollars) < price + 500)
                {
                    return false;
                }

                var instance = _c.Office.TryBuy(item, _c.Wallet);

                if (instance == null || !_c.Office.TryPlace(instance, spot.A, spot.B))
                {
                    return false;
                }

                _spentRooms += price;
                room = instance;
            }

            var index = FreeSpot(room);

            if (index < 0)
            {
                return false;
            }

            var desk = Item("desk_laptop");
            var chair = Item("office_chair");

            if (!_c.Office.TryBuy(desk, _c.Wallet))
            {
                return false;
            }

            if (!_c.Office.TryBuy(chair, _c.Wallet))
            {
                return false;
            }

            _spentFurniture += desk.Price + chair.Price;
            var (a, b) = Spots[index];
            room.Layout.TryPlace(desk, a, b, 0);
            room.Layout.TryPlace(chair, a + 1, b + 2, 0);
            return true;
        }

        private int FreeSpot(RoomInstance room)
        {
            var desk = Item("desk_laptop");
            var chair = Item("office_chair");

            for (var i = 0; i < Spots.Length; i++)
            {
                var (a, b) = Spots[i];

                if (room.Layout.CanPlace(desk, a, b, 0) && room.Layout.CanPlace(chair, a + 1, b + 2, 0))
                {
                    return i;
                }
            }

            return -1;
        }

        private static FurnitureItem Item(string id)
        {
            return FurnitureCatalog.All.First(item => item.Id == id);
        }

        private void Buy(string id)
        {
            var item = Item(id);
            _c.Office.TryBuy(item, _c.Wallet);
            _spentFurniture += item.Price;
        }

        private void PlaceWorkstations()
        {
            var room = _c.Office.Hub;
            room.Layout.TryPlace(Item("desk_computer"), 1, 1, 0);
            room.Layout.TryPlace(Item("office_chair"), 2, 3, 0);
        }

        private void Collect()
        {
            while (_c.TryTakeResult(out var result))
            {
                if (result.Reward > 0 && _c.TryCollect(result, result.Reward))
                {
                    switch (result.Kind)
                    {
                        case ResultKind.Order: _earnOrders += result.Reward; break;
                        case ResultKind.LevelUp: _earnLevels += result.Reward; break;
                        default: _earnOther += result.Reward; break;
                    }
                }

                if (result.Gold > 0)
                {
                    _c.TryCollectGold(result, result.Gold);
                }

                result.MarkCollected();
            }

            while (_c.TryTakeIncome(out var income))
            {
                if (_c.TryCollect(income, income.Reward))
                {
                    _earnProjects += income.Reward;
                }

                income.MarkCollected();
            }
        }

        private void ClaimQuests()
        {
            foreach (var quest in QuestCatalog.All)
            {
                if (_c.TryClaimQuest(quest, out var payout) && payout != null)
                {
                    _c.TryCollect(payout, payout.Reward);
                    _earnQuests += payout.Reward;
                }
            }
        }

        private void PayBills()
        {
            var total = _c.UnpaidTotal;

            if (total > 0 && _c.TryPayAllBills())
            {
                _spentBills += total;
            }
        }
    }
}
