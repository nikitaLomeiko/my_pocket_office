using System;
using System.Collections.Generic;
using System.Linq;
using PocketCompany.Core.Calendar;
using PocketCompany.Economy;

namespace PocketCompany.Business
{
    public sealed partial class Company
    {
        public const long StartingDollars = 1200;
        public const long StartingGoldCoins = 20;
        public const long GoldPerSpeedUpHour = 1;
        public const int StartingOrders = 5;
        public const int CandidatesPerDay = 8;
        public const int HardDifficulty = 3;
        public const long MinDebtLimit = 1000;
        public const int DebtLimitDays = 3;
        private const float MaxLiveShare = 0.995f;
        public const int DailyRefreshHour = 8;
        public const long RefreshGold = 3;
        public const int PowerCutBills = 3;

        private const long BillBase = 40;
        private const long BillPerEmployee = 12;
        private const long BillPerRoom = 25;
        private const long BaseDollarsPerGold = 30;
        private const long DollarsPerGoldPerLevel = 15;
        public const int ClosedHoursPerGold = 3;
        public const float RestPerDayOff = 12f;

        private const int HoursPerWeek = 7 * GameClock.HoursPerDay;

        private readonly List<Employee> _employees = new();
        private readonly List<Employee> _everyone = CandidatePool.Create();
        private readonly List<Employee> _pool = new();
        private readonly List<Employee> _candidates = new();
        private readonly List<UtilityBill> _bills = new();
        private bool _powerWasOff;
        private readonly List<Order> _availableOrders = new();
        private readonly List<Order> _activeOrders = new();
        private readonly List<Project> _projects = ProjectCatalog.CreateAll();
        private readonly Queue<string> _news = new();
        private readonly Queue<WorkResult> _results = new();
        private readonly List<Repair> _repairs = new();
        private readonly List<ProjectUpgrade> _upgrades = new();
        private readonly Queue<WorkResult> _income = new();
        private readonly Queue<long> _expenses = new();

        public bool TryTakeExpense(out long amount)
        {
            return _expenses.TryDequeue(out amount);
        }
        private int _breakdowns;
        private int _day = 1;
        private Employee _super;
        private float _superTotalHours;
        private int _hour;
        private readonly Random _random;

        public Company(WorkSchedule schedule, int seed)
        {
            Schedule = schedule;
            Wallet = new Wallet();
            _random = new Random(seed);
            _pool.AddRange(_everyone);

            Wallet.Add(CurrencyType.Dollars, StartingDollars);
            Wallet.Add(CurrencyType.GoldCoins, StartingGoldCoins);

            _availableOrders.Add(OrderCatalog.CreateStarter(_random));

            for (var i = 1; i < StartingOrders; i++)
            {
                _availableOrders.Add(OrderCatalog.CreateRandom(_random, ReputationPoints));
            }

            RollCandidates();
        }

        public Wallet Wallet { get; }

        public PlayerProfile Owner { get; } = PlayerProfile.Placeholder();

        public Office Office { get; } = new();

        public WorkSchedule Schedule { get; }

        public int ReputationPoints { get; private set; }

        public IReadOnlyList<Employee> Employees => _employees;

        public IReadOnlyList<Employee> Candidates => _candidates;

        public int CandidatesVersion { get; private set; }

        public Inbox Inbox { get; } = new();

        public IReadOnlyList<UtilityBill> Bills => _bills;

        public IEnumerable<UtilityBill> UnpaidBills => _bills.Where(bill => !bill.IsPaid);

        public int UnpaidBillCount => _bills.Count(bill => !bill.IsPaid);

        public long UnpaidTotal => _bills.Where(bill => !bill.IsPaid).Sum(bill => bill.Amount);

        public bool IsPowerOff => UnpaidBillCount >= PowerCutBills;

        public int OrdersPerDay => Reputation.OrdersPerDay(ReputationPoints);

        public long Debt => Math.Max(0, -Wallet.GetBalance(CurrencyType.Dollars));

        public long DebtLimit => Math.Max(MinDebtLimit, Payroll * DebtLimitDays);

        public bool IsBankrupt => Debt > DebtLimit;

        public long GoldToClearDebt => Debt == 0 ? 0 : (Debt + DollarsPerGold - 1) / DollarsPerGold;

        public bool TryClearDebtWithGold()
        {
            var gold = GoldToClearDebt;

            if (gold <= 0 || !Wallet.TrySpend(CurrencyType.GoldCoins, gold))
            {
                return false;
            }

            Wallet.Add(CurrencyType.Dollars, gold * DollarsPerGold);
            Notify("The debt is paid with gold. The company is saved!", InboxKind.Good);
            return true;
        }

        public int Level => CompanyLevel.Level(ReputationPoints);

        public long DollarsPerGold => BaseDollarsPerGold + DollarsPerGoldPerLevel * (Level - 1);

        public long NextBillAmount => BillBase + BillPerEmployee * _employees.Count + BillPerRoom * Office.Placed.Count();

        public bool TryRefreshCandidates()
        {
            if (!Wallet.TrySpend(CurrencyType.GoldCoins, RefreshGold))
            {
                return false;
            }

            RollCandidates();
            return true;
        }

        public bool TryRefreshOrders()
        {
            if (!Wallet.TrySpend(CurrencyType.GoldCoins, RefreshGold))
            {
                return false;
            }

            RollOrders();
            return true;
        }

        public bool TryPayBill(UtilityBill bill)
        {
            if (bill.IsPaid || !Wallet.TrySpend(CurrencyType.Dollars, bill.Amount))
            {
                return false;
            }

            bill.MarkPaid();
            Stats.BillsPaid++;
            CheckPower();
            return true;
        }

        public bool TryPayAllBills()
        {
            var total = UnpaidTotal;

            if (total <= 0 || !Wallet.TrySpend(CurrencyType.Dollars, total))
            {
                return false;
            }

            foreach (var bill in _bills.Where(bill => !bill.IsPaid))
            {
                bill.MarkPaid();
                Stats.BillsPaid++;
            }

            CheckPower();
            return true;
        }

        public void TestRevealAllCandidates()
        {
            _candidates.Clear();
            _candidates.AddRange(_pool);
            CandidatesVersion++;
        }

        public void TestIssueBill()
        {
            IssueBill();
        }

        public IReadOnlyList<Order> AvailableOrders => _availableOrders;

        public IReadOnlyList<Order> ActiveOrders => _activeOrders;

        public IReadOnlyList<Project> Projects => _projects;

        public CompanyPolicies Policies { get; } = new();

        public CompanyStats Stats { get; } = new();

        public float BoostHoursLeft { get; private set; }

        public bool IsBoosted => BoostHoursLeft > 0f;

        public float TimeMultiplier => IsBoosted ? GoldItems.BoostMultiplier : 1f;

        public Employee SuperEmployee => _super;

        public float SuperHoursLeft { get; private set; }

        public float SuperTimeRatio => _super == null ? 0f : Math.Clamp(SuperHoursLeft / Math.Max(GoldItems.SuperGameHours, _superTotalHours), 0f, 1f);

        public string SuperTimeCaption
        {
            get
            {
                var seconds = (int)Math.Ceiling(SuperHoursLeft * GameClock.RealSecondsPerGameHour);
                return $"Time left {seconds / 60}:{seconds % 60:00}";
            }
        }

        public void ConsumeTime(float gameHours)
        {
            BoostHoursLeft = Math.Max(0f, BoostHoursLeft - gameHours);

            if (_super == null)
            {
                return;
            }

            SuperHoursLeft -= gameHours;

            if (SuperHoursLeft <= 0f)
            {
                DismissSuper();
            }
        }

        public bool TryBuyBoost()
        {
            if (!Wallet.TrySpend(CurrencyType.GoldCoins, GoldItems.BoostPrice))
            {
                return false;
            }

            ActivateBoost();
            return true;
        }

        private void ActivateBoost()
        {
            BoostHoursLeft += GoldItems.BoostGameHours;
            Log($"Time booster on: everything runs x{GoldItems.BoostMultiplier:0} for {GoldItems.BoostGameHours:0} game hours.", InboxKind.Good);
        }

        public bool TryBuySuper()
        {
            if (!Wallet.TrySpend(CurrencyType.GoldCoins, GoldItems.SuperPrice))
            {
                return false;
            }

            ActivateSuper();
            return true;
        }

        private void ActivateSuper()
        {
            SuperHoursLeft += GoldItems.SuperGameHours;
            _superTotalHours = Math.Max(_superTotalHours, SuperHoursLeft);

            if (_super == null)
            {
                SummonSuper();
                Notify($"{_super.Name} flew in! Any job, any skill, x{GoldItems.SuperSpeed:0} speed.", InboxKind.Good);
            }
        }

        public bool CanUseElixir(Employee employee)
        {
            return _employees.Contains(employee) && !employee.IsSuper && !EmployeeLevelRules.IsTop(employee.Level);
        }

        public bool TryUseElixir(Employee employee)
        {
            if (!CanUseElixir(employee) || !Wallet.TrySpend(CurrencyType.GoldCoins, GoldItems.ElixirPrice))
            {
                return false;
            }

            GainExperience(employee, employee.ExperienceToNext - employee.Experience);
            return true;
        }

        public bool CanUseEnergy(Employee employee)
        {
            return _employees.Contains(employee) && !employee.IsSuper && employee.FatigueValue > 0f;
        }

        public bool TryUseEnergy(Employee employee)
        {
            if (!CanUseEnergy(employee) || !Wallet.TrySpend(CurrencyType.GoldCoins, GoldItems.EnergyPrice))
            {
                return false;
            }

            employee.AddFatigue(-Employee.MaxFatigue);
            Log($"{employee.Name} drank an energy drink. Fatigue 0%.", InboxKind.Good);
            return true;
        }

        private void SummonSuper()
        {
            _superTotalHours = Math.Max(_superTotalHours, SuperHoursLeft);
            _super = new Employee(GoldItems.SuperProfile());
            _super.MarkSuper();
            _super.SetWorkModifier(1f);
            _super.LeaveWorkstation(Office.Hub);
            _employees.Add(_super);
        }

        private void DismissSuper()
        {
            _super.CurrentWork?.Drop(_super);
            _employees.Remove(_super);
            _super.LeaveWorkstation(null);
            Notify($"{_super.Name} finished the mission and flew away.", InboxKind.Info);
            _super = null;
            SuperHoursLeft = 0f;
            _superTotalHours = 0f;
        }

        public DayOfWeek Today => GameClock.DayOfWeekOf(_day);

        public float HourFraction { get; private set; }

        public bool WorksNextHour => !IsPowerOff && (_hour + 1 < GameClock.HoursPerDay
            ? Schedule.IsWorkingTime(Today, _hour + 1)
            : Schedule.IsWorkingTime(GameClock.DayOfWeekOf(_day + 1), 0));

        public void SetHourFraction(float fraction)
        {
            HourFraction = Math.Clamp(fraction, 0f, 1f);
        }

        public float LiveProgressRatio(WorkItem work)
        {
            if (work.IsFinished || !work.IsInProgress)
            {
                return work.ProgressRatio;
            }

            var pending = work.IsTimeBased
                ? HourFraction
                : WorksNextHour && !work.IsWaitingForStaff ? work.TeamSpeed * HourFraction : 0f;

            return Math.Max(work.Progress, Math.Min(work.Progress + pending, work.EffortHours * MaxLiveShare)) / work.EffortHours;
        }

        public bool IsOfficeOpen => !IsPowerOff && Schedule.IsWorkingTime(Today, _hour);

        public float FatigueFactor => Schedule.FatigueFactor * Policies.FatigueFactor;

        public void SyncTime(int day, int hour)
        {
            _day = day;
            _hour = hour;
        }

        public int HoursUntilOpen()
        {
            for (var step = 1; step <= HoursPerWeek; step++)
            {
                var total = _hour + step;
                var day = _day + total / GameClock.HoursPerDay;

                if (Schedule.IsWorkingTime(GameClock.DayOfWeekOf(day), total % GameClock.HoursPerDay))
                {
                    return step;
                }
            }

            return 0;
        }

        public long SkipCost(int hours)
        {
            return Math.Max(1, (hours + ClosedHoursPerGold - 1) / ClosedHoursPerGold);
        }

        public void ApplyPolicies()
        {
            foreach (var employee in _employees)
            {
                employee.SetWorkModifier(employee.IsSuper ? 1f : Policies.SpeedFactor);
            }
        }

        public long Payroll => _employees.Sum(employee => employee.DailyWage);

        public bool TryTakeNews(out string message)
        {
            return _news.TryDequeue(out message);
        }

        public bool TestBurnOut()
        {
            var employee = _employees.OrderByDescending(candidate => candidate.FatigueValue).FirstOrDefault();

            if (employee == null)
            {
                return false;
            }

            employee.AddFatigue(Employee.MaxFatigue);
            Quit(employee);
            return true;
        }

        public bool TestPromote()
        {
            var employee = _employees
                .Where(candidate => !EmployeeLevelRules.IsTop(candidate.Level))
                .OrderBy(candidate => candidate.Level)
                .FirstOrDefault();

            if (employee == null)
            {
                return false;
            }

            GainExperience(employee, employee.ExperienceToNext - employee.Experience);
            return true;
        }

        public bool TestBreakProject()
        {
            var project = _projects.FirstOrDefault(candidate => candidate.Status == ProjectStatus.Released);

            if (project == null)
            {
                return false;
            }

            BreakDown(project);
            return true;
        }

        public void TestLevelUp()
        {
            var next = CompanyLevel.Level(ReputationPoints) + 1;

            ReputationPoints = Math.Max(ReputationPoints, CompanyLevel.PointsToReach(next));
            PushResult(WorkResult.ForLevel(next));
        }

        public void AddTestOrders(int count)
        {
            var types = (OrderType[])Enum.GetValues(typeof(OrderType));

            for (var i = 0; i < count; i++)
            {
                var difficulty = i % Reputation.MaxDifficulty + 1;
                _availableOrders.Add(OrderCatalog.Create(_random, types[i % types.Length], difficulty, ReputationPoints));
            }
        }

        public void AddCustomOrder(Order order)
        {
            _availableOrders.Add(order);
        }

        public bool TryTakeIncome(out WorkResult income)
        {
            return _income.TryDequeue(out income);
        }

        public bool TryTakeBreakdown()
        {
            if (_breakdowns == 0)
            {
                return false;
            }

            _breakdowns = 0;
            return true;
        }

        public bool CanRepair(Project project)
        {
            return IsOfficeOpen && project.IsBroken && project.Repair == null && TryFindStaff(project.Requirements, out _);
        }

        public bool TryStartRepair(Project project)
        {
            if (!IsOfficeOpen || !project.IsBroken || project.Repair != null || !TryFindStaff(project.Requirements, out var staff))
            {
                return false;
            }

            var repair = new Repair(project);
            repair.Start(staff);
            project.StartRepair(repair);
            _repairs.Add(repair);
            return true;
        }

        public bool CanUpgrade(Project project)
        {
            return IsOfficeOpen && project.CanBeUpgraded && TryFindStaff(project.Requirements, out _);
        }

        public bool TryStartUpgrade(Project project)
        {
            if (!IsOfficeOpen || !project.CanBeUpgraded || !TryFindStaff(project.Requirements, out var staff))
            {
                return false;
            }

            var upgrade = new ProjectUpgrade(project);
            upgrade.Start(staff);
            project.StartUpgrade(upgrade);
            _upgrades.Add(upgrade);
            return true;
        }

        public bool TryTakeResult(out WorkResult result)
        {
            return _results.TryDequeue(out result);
        }

        public bool TryCollect(WorkResult result, long amount)
        {
            if (result.IsCollected || amount <= 0)
            {
                return false;
            }

            Wallet.Add(CurrencyType.Dollars, amount);
            Stats.TotalEarned += amount;
            return true;
        }

        public bool TryCollectGold(WorkResult result, long amount)
        {
            if (result.IsCollected || amount <= 0)
            {
                return false;
            }

            Wallet.Add(CurrencyType.GoldCoins, amount);
            return true;
        }

        public long BonusCost(BonusTier tier)
        {
            return StaffRules.BonusCost(tier, Payroll);
        }

        public bool TryPayBonus(BonusTier tier)
        {
            if (_employees.Count == 0 || !Wallet.TrySpend(CurrencyType.Dollars, BonusCost(tier)))
            {
                return false;
            }

            foreach (var employee in _employees)
            {
                employee.AddFatigue(-StaffRules.BonusRelief(tier));
            }

            Stats.BonusesPaid++;

            return true;
        }

        public bool TryHire(Employee candidate)
        {
            if (!_candidates.Contains(candidate))
            {
                return false;
            }

            UpdateSeats();

            var workstation = FreeWorkstations()
                .OrderByDescending(free => free.Room == Office.ActiveInstance)
                .FirstOrDefault();

            if (workstation == null || !Wallet.TrySpend(CurrencyType.Dollars, candidate.HireCost))
            {
                return false;
            }

            _candidates.Remove(candidate);
            _pool.Remove(candidate);
            CandidatesVersion++;
            _employees.Add(candidate);
            candidate.SitAt(workstation);
            candidate.SetWorkModifier(Policies.SpeedFactor);
            RefillWaitingWork();
            return true;
        }

        public bool CanFire(Employee employee)
        {
            return _employees.Contains(employee) && !employee.IsBusy && !employee.IsSuper;
        }

        public bool TryFire(Employee employee)
        {
            if (!CanFire(employee))
            {
                return false;
            }

            _employees.Remove(employee);
            employee.LeaveWorkstation(null);
            return true;
        }

        public int WorkstationCount => Office.Workstations().Count;

        public int SeatedCount => _employees.Count(employee => employee.Workstation != null);

        public bool HasFreeWorkstation()
        {
            UpdateSeats();
            return FreeWorkstations().Count > 0;
        }

        private int _seatsRevision = -1;
        private int _seatsStaff = -1;

        public void UpdateSeats()
        {
            var workstations = Office.Workstations();

            if (_seatsRevision == RoomLayout.Revision && _seatsStaff == _employees.Count && !NeedsSeat(workstations.Count))
            {
                return;
            }

            _seatsRevision = RoomLayout.Revision;
            _seatsStaff = _employees.Count;

            foreach (var employee in _employees.Where(employee => !employee.IsSuper))
            {
                var current = workstations.FirstOrDefault(workstation => workstation.SameAs(employee.Workstation));

                if (current != null)
                {
                    employee.SitAt(current);
                }
                else if (employee.Workstation != null || employee.Room == null || !employee.Room.IsPlaced)
                {
                    employee.LeaveWorkstation(Office.Hub);
                }
            }

            var free = new Queue<Workstation>(FreeWorkstations(workstations));

            foreach (var employee in _employees.Where(employee => employee.Workstation == null && !employee.IsSuper))
            {
                if (free.Count == 0)
                {
                    break;
                }

                employee.SitAt(free.Dequeue());
            }
        }

        private bool NeedsSeat(int workstations)
        {
            var seated = 0;
            var waiting = false;

            foreach (var employee in _employees)
            {
                if (employee.IsSuper)
                {
                    continue;
                }

                if (employee.Workstation != null)
                {
                    seated++;
                }
                else
                {
                    waiting = true;
                }
            }

            return waiting && seated < workstations;
        }

        private List<Workstation> FreeWorkstations(IReadOnlyList<Workstation> workstations = null)
        {
            return (workstations ?? Office.Workstations())
                .Where(workstation => _employees.All(employee => !workstation.SameAs(employee.Workstation)))
                .ToList();
        }

        public bool TryExchangeGold(long gold)
        {
            if (gold <= 0 || !Wallet.TrySpend(CurrencyType.GoldCoins, gold))
            {
                return false;
            }

            Wallet.Add(CurrencyType.Dollars, gold * DollarsPerGold);
            return true;
        }

        public bool CanStaff(WorkItem work)
        {
            return TryFindStaff(work, out _);
        }

        public bool IsUnlocked(Project project)
        {
            return ReputationPoints >= project.RequiredReputation;
        }

        public bool TryAccept(Order order)
        {
            if (!IsOfficeOpen || !_availableOrders.Contains(order) || !TryFindStaff(order, out var staff))
            {
                return false;
            }

            _availableOrders.Remove(order);
            order.Start(staff);
            Stats.OrdersAccepted++;
            _activeOrders.Add(order);
            return true;
        }

        public bool TryStartProject(Project project)
        {
            if (!IsOfficeOpen || project.Status != ProjectStatus.Available || !IsUnlocked(project) || !TryFindStaff(project, out var staff))
            {
                return false;
            }

            project.Start(staff);
            project.BeginDevelopment();
            Stats.ProjectsStarted++;
            return true;
        }

        public bool TrySpeedUp(WorkItem work)
        {
            if (!work.IsInProgress || !Wallet.TrySpend(CurrencyType.GoldCoins, GoldPerSpeedUpHour))
            {
                return false;
            }

            work.SpeedUpOneHour();
            FinishIfDone(work);
            return true;
        }

        public void OnHourChanged(int hour)
        {
            _hour = hour;
            ApplyPolicies();
            CollectHourlyIncome();
            TickBreakdowns();
            RollLiveEvents();
            TickSickness();

            foreach (var order in _activeOrders.Where(order => order.IsOutsourcing).ToArray())
            {
                order.PassHour();
                FinishIfDone(order);
            }

            if (hour == DailyRefreshHour)
            {
                RollCandidates();
                RollOrders();
                Notify("New candidates and orders are in. Check Hire and Work.", InboxKind.Info);
            }

            if (!IsOfficeOpen)
            {
                return;
            }

            var activeWork = _activeOrders
                .Where(order => !order.IsOutsourcing)
                .Cast<WorkItem>()
                .Concat(_projects.Where(project => project.Status == ProjectStatus.InDevelopment))
                .Concat(_repairs)
                .Concat(_upgrades)
                .ToArray();

            foreach (var work in activeWork)
            {
                RefillStaff(work);
            }

            foreach (var work in activeWork.Where(work => !work.IsWaitingForStaff))
            {
                Advance(work);
            }

            TickDeadlines();
            RollWorkEvents(activeWork);
            RollOfficeEvents();
            CheckQuitting();
        }

        public void OnDayStarted(int day)
        {
            _day = day;
            ResetDailyAds();
            IssueBill();

            var wages = _employees.Sum(employee => employee.DailyWage);

            if (wages > 0)
            {
                Wallet.ForceSpend(CurrencyType.Dollars, wages);
                _expenses.Enqueue(wages);
                Notify($"Salaries paid: {WorkCardMoney(wages)}.", InboxKind.Info);

                if (Debt > 0)
                {
                    Notify($"Not enough money for salaries! The company owes {WorkCardMoney(Debt)}. Over {WorkCardMoney(DebtLimit)} of debt means bankruptcy.", InboxKind.Bad);
                }
            }

            if (Schedule.IsWorkingDay(Today) && Policies.SnackCostPerEmployee > 0)
            {
                Wallet.SpendUpTo(CurrencyType.Dollars, Policies.SnackCostPerEmployee * _employees.Count);
            }

            if (!Schedule.IsWorkingDay(GameClock.DayOfWeekOf(day - 1)) && _employees.Count > 0)
            {
                foreach (var employee in _employees)
                {
                    employee.AddFatigue(-RestPerDayOff);
                }

                Notify($"The team rested on a day off. Fatigue -{RestPerDayOff:0}%", InboxKind.Good);
            }

            foreach (var project in _projects.Where(project => project.Status == ProjectStatus.Released))
            {
                project.AdvanceLiveDay();
            }
        }

        private void RollCandidates()
        {
            var free = _pool.Where(candidate => !_employees.Contains(candidate)).ToList();

            _candidates.Clear();

            while (_candidates.Count < CandidatesPerDay && free.Count > 0)
            {
                var level = RollCandidateLevel(free);
                var options = free.Where(candidate => candidate.Level == level).ToList();
                var shown = _candidates.Select(candidate => candidate.Specialty).ToList();
                var fewest = options.Min(candidate => shown.Count(specialty => specialty == candidate.Specialty));
                var fresh = options.Where(candidate => shown.Count(specialty => specialty == candidate.Specialty) == fewest).ToList();
                var pick = fresh[_random.Next(fresh.Count)];

                _candidates.Add(pick);
                free.Remove(pick);
            }

            CandidatesVersion++;
        }

        private EmployeeLevel RollCandidateLevel(List<Employee> free)
        {
            var levels = free.Select(candidate => candidate.Level).Distinct().ToList();
            var tier = Reputation.Tier(ReputationPoints);
            var total = levels.Sum(level => CandidateLevelWeight(level, tier));
            var roll = _random.NextDouble() * total;

            foreach (var level in levels)
            {
                roll -= CandidateLevelWeight(level, tier);

                if (roll <= 0)
                {
                    return level;
                }
            }

            return levels[levels.Count - 1];
        }

        private static readonly double[][] CandidateWeights =
        {
            new[] { 58.0, 36, 5, 0.8, 0.2 },
            new[] { 45.0, 40, 13, 1.6, 0.4 },
            new[] { 30.0, 40, 25, 4, 1 },
            new[] { 20.0, 34, 34, 10, 2 },
            new[] { 14.0, 28, 38, 15, 5 }
        };

        private static double CandidateLevelWeight(EmployeeLevel level, int tier)
        {
            return CandidateWeights[Math.Clamp(tier, 0, CandidateWeights.Length - 1)][(int)level];
        }

        private void RollOrders()
        {
            _availableOrders.Clear();

            var count = OrdersPerDay;
            var preferred = _employees.Where(employee => !employee.IsSuper).Select(employee => employee.Specialty).Distinct().ToList();

            for (var i = 0; i < count; i++)
            {
                _availableOrders.Add(OrderCatalog.CreateRandom(_random, ReputationPoints, preferred));
            }
        }

        private void IssueBill()
        {
            var bill = new UtilityBill(_day, NextBillAmount);
            _bills.Add(bill);
            Notify($"Electricity and water bill: {WorkCardMoney(bill.Amount)}. Pay it in the inbox.", InboxKind.Bill);
            CheckPower();
        }

        private void CheckPower()
        {
            if (IsPowerOff && !_powerWasOff)
            {
                Notify($"The power is cut! {PowerCutBills} bills are unpaid. The team stays home until you pay.", InboxKind.Bad);
            }
            else if (!IsPowerOff && _powerWasOff)
            {
                Notify("The power is back on. The team can work again.", InboxKind.Good);
            }

            _powerWasOff = IsPowerOff;
        }

        private static string WorkCardMoney(long amount)
        {
            return "$" + amount.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }

        private void Notify(string text, InboxKind kind)
        {
            Log(text, kind);
            _news.Enqueue(text);
        }

        private void Log(string text, InboxKind kind)
        {
            Inbox.Add(new InboxMessage(_day, _hour, text, kind));
        }

        private void PushResult(WorkResult result)
        {
            _results.Enqueue(result);

            switch (result.Kind)
            {
                case ResultKind.Order:
                    Log($"Order done: {result.Title}. +{WorkCardMoney(result.Reward)}, +{result.ReputationReward} reputation.", InboxKind.Good);
                    break;
                case ResultKind.Project:
                    Log($"Project released: {result.Title}. Earns {WorkCardMoney(result.HourlyIncome)} per hour.", InboxKind.Good);
                    break;
                case ResultKind.LevelUp:
                    Log($"{result.Title}! Reward {WorkCardMoney(result.Reward)} and {result.Gold} gold.", InboxKind.Good);
                    break;
                case ResultKind.Promotion:
                    Log($"{result.Title} got a promotion: {result.Detail}", InboxKind.Good);
                    break;
                case ResultKind.Quit:
                    Log($"{result.Title} burned out and left the company.", InboxKind.Bad);
                    break;
                case ResultKind.Event:
                    Log($"{result.Title}. {result.Detail?.Replace("\n", " ")}", result.IsGood ? InboxKind.Good : InboxKind.Bad);
                    break;
            }
        }

        private void TickBreakdowns()
        {
            foreach (var project in _projects.Where(project => project.Status == ProjectStatus.Released))
            {
                project.AdvanceLiveHour();

                if (project.HoursSinceFix < Breakdowns.GraceHours || _random.NextDouble() >= Breakdowns.ChancePerHour * Harshness)
                {
                    continue;
                }

                BreakDown(project);
            }
        }

        private void BreakDown(Project project)
        {
            project.Break();
            _breakdowns++;
            Notify($"{project.Title} is broken and earns nothing! Fix it in My Projects", InboxKind.Bad);
        }

        private void CollectHourlyIncome()
        {
            foreach (var project in _projects)
            {
                project.TickIncomeFactor();
            }

            var income = _projects
                .Where(project => project.Status == ProjectStatus.Released)
                .Sum(project => project.CurrentIncome);

            if (income > 0)
            {
                _income.Enqueue(WorkResult.ForIncome(income));
            }
        }

        private void Advance(WorkItem work)
        {
            var staff = work.Staff.ToArray();
            var gains = staff.ToDictionary(employee => employee, employee => StaffRules.FatiguePerHour(employee, work, Roommates(employee), FatigueFactor));
            var experience = staff.ToDictionary(employee => employee, employee => StaffRules.ExperiencePerHour(employee) * Policies.ExperienceFactor);

            work.WorkOneHour();

            foreach (var employee in staff)
            {
                employee.AddFatigue(gains[employee]);

                GainExperience(employee, experience[employee]);
            }

            FinishIfDone(work);
        }

        private void TickDeadlines()
        {
            foreach (var order in _activeOrders.Where(order => !order.IsOutsourcing).ToArray())
            {
                if (order.TickDeadline())
                {
                    Notify($"{order.Title}: the deadline is missed. The client pays only {WorkCardMoney(order.Reward)}.", InboxKind.Bad);
                }
            }
        }

        private void GainExperience(Employee employee, float amount)
        {
            var previous = employee.Level;
            var previousWage = employee.DailyWage;

            if (employee.GainExperience(amount))
            {
                Stats.Promotions++;
                PushResult(WorkResult.ForPromotion(employee, previous, previousWage));
            }
        }

        private void ReturnFromClient(Order order)
        {
            foreach (var employee in order.Staff)
            {
                var restChance = Outsourcing.BaseRestChance + Outsourcing.TraitRestBonus(employee.Trait);
                var amount = Outsourcing.MinFatigueShift + (float)_random.NextDouble() * (Outsourcing.MaxFatigueShift - Outsourcing.MinFatigueShift);
                var rested = _random.NextDouble() < restChance;

                employee.AddFatigue(rested ? -amount : amount);
                GainExperience(employee, order.EffortHours * Outsourcing.ExperiencePerHour);
                Notify(rested
                    ? $"{employee.Name} is back from the client, rested. Fatigue -{amount:0}%"
                    : $"{employee.Name} is back from the client, tired. Fatigue +{amount:0}%",
                    rested ? InboxKind.Good : InboxKind.Bad);
            }
        }

        private int Roommates(Employee employee)
        {
            return _employees.Count(other => other != employee && other.Room == employee.Room);
        }

        private void RefillWaitingWork()
        {
            var waiting = _activeOrders.Where(order => !order.IsOutsourcing).Cast<WorkItem>()
                .Concat(_projects.Where(project => project.Status == ProjectStatus.InDevelopment))
                .Concat(_repairs)
                .Concat(_upgrades)
                .Where(work => work.IsWaitingForStaff)
                .ToArray();

            foreach (var work in waiting)
            {
                RefillStaff(work);
            }
        }

        private void RefillStaff(WorkItem work)
        {
            var missing = work.MissingRequirements();

            if (missing.Count == 0)
            {
                return;
            }

            var chosen = new List<Employee>();

            foreach (var requirement in missing)
            {
                var match = _employees
                    .Where(employee => !employee.IsBusy && !employee.IsSick && !chosen.Contains(employee) && requirement.IsMetBy(employee))
                    .OrderBy(employee => employee.Level)
                    .FirstOrDefault();

                if (match != null)
                {
                    chosen.Add(match);
                }
            }

            work.Join(chosen);
        }

        private void CheckQuitting()
        {
            foreach (var employee in _employees.Where(employee => !employee.IsAway).ToArray())
            {
                if (_random.NextDouble() < StaffRules.QuitChancePerHour(employee))
                {
                    Quit(employee);
                    continue;
                }

                if (employee.FatigueValue >= StaffRules.QuitRiskFatigue && !employee.IsWarnedAboutQuitting)
                {
                    employee.MarkWarnedAboutQuitting();
                    Notify($"{employee.Name} is exhausted and may quit soon. Pay a bonus!", InboxKind.Bad);
                }
            }
        }

        private void Quit(Employee employee)
        {
            employee.CurrentWork?.Drop(employee);
            _employees.Remove(employee);
            employee.LeaveWorkstation(null);
            PushResult(WorkResult.ForQuit(employee));
        }

        private void FinishIfDone(WorkItem work)
        {
            if (!work.IsFinished)
            {
                return;
            }

            switch (work)
            {
                case Order order:
                    FinishOrder(order);
                    break;
                case Repair repair:
                    repair.ReleaseStaff();
                    repair.Project.FinishRepair();
                    Stats.Repairs++;
                    _repairs.Remove(repair);
                    Notify($"{repair.Project.Title} is fixed and earning again", InboxKind.Good);
                    break;
                case ProjectUpgrade upgrade:
                    upgrade.ReleaseStaff();
                    upgrade.Project.FinishUpgrade();
                    _upgrades.Remove(upgrade);
                    Stats.Upgrades++;
                    Notify($"{upgrade.Project.Title} is upgraded to v{upgrade.Project.UpgradeLevel + 1}. Income {WorkCardMoney(upgrade.Project.BaseIncome)}/h.", InboxKind.Good);
                    break;
                case Project project:
                    project.Release();
                    Stats.ProjectsReleased++;
                    PushResult(WorkResult.ForProject(project));
                    break;
            }
        }

        private void FinishOrder(Order order)
        {
            if (order.IsOutsourcing)
            {
                ReturnFromClient(order);
                Stats.OutsourcingDone++;
            }

            _activeOrders.Remove(order);
            order.Complete();
            Stats.OrdersCompleted++;

            if (order.Perk == OrderPerk.Vip)
            {
                Stats.VipOrdersDone++;
            }

            if (order.Perk == OrderPerk.Rush && !order.IsLate)
            {
                Stats.RushOnTime++;
            }

            if (order.Difficulty >= HardDifficulty && !order.IsOutsourcing)
            {
                Stats.HardOrdersDone++;
            }
            PushResult(WorkResult.ForOrder(order));
            AddReputation(order.ReputationReward);
        }

        private void AddReputation(int points)
        {
            var levelBefore = CompanyLevel.Level(ReputationPoints);

            ReputationPoints += points;

            for (var level = levelBefore + 1; level <= CompanyLevel.Level(ReputationPoints); level++)
            {
                PushResult(WorkResult.ForLevel(level));
            }
        }

        public int EstimateHours(WorkItem work)
        {
            var left = Math.Max(0f, work.EffortHours - work.Progress);

            if (work.IsTimeBased)
            {
                return (int)Math.Ceiling(left);
            }

            var speed = work.IsInProgress && !work.IsWaitingForStaff
                ? work.TeamSpeed
                : TryFindStaff(work, out var staff)
                    ? staff.Sum(employee => employee.Speed)
                    : work.Requirements.Sum(requirement => EmployeeLevelRules.BaseSpeed(requirement.MinLevel));

            return Math.Max(1, (int)Math.Ceiling(left / Math.Max(0.1f, speed)));
        }

        private bool TryFindStaff(WorkItem work, out List<Employee> staff)
        {
            return TryFindStaff(work.Requirements, out staff);
        }

        public List<StaffRequirement> MissingStaff(WorkItem work)
        {
            var idle = _employees.Where(employee => !employee.IsBusy && !employee.IsSick).ToList();
            var missing = new List<StaffRequirement>();

            foreach (var requirement in work.Requirements.OrderByDescending(requirement => requirement.MinLevel))
            {
                var match = idle.Where(requirement.IsMetBy).OrderBy(employee => employee.Level).FirstOrDefault();

                if (match == null)
                {
                    missing.Add(requirement);
                }
                else
                {
                    idle.Remove(match);
                }
            }

            return missing;
        }

        private bool TryFindStaff(StaffRequirement[] requirements, out List<Employee> staff)
        {
            var chosen = new List<Employee>();
            var idle = _employees
                .Where(employee => !employee.IsBusy && !employee.IsSick)
                .OrderBy(employee => employee.Level)
                .ToList();

            foreach (var requirement in requirements.OrderByDescending(requirement => requirement.MinLevel))
            {
                var match = idle.FirstOrDefault(employee => requirement.IsMetBy(employee) && !chosen.Contains(employee));

                if (match == null)
                {
                    staff = null;
                    return false;
                }

                chosen.Add(match);
            }

            staff = chosen;
            return true;
        }
    }
}
