using System;
using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business.Save;

namespace PocketCompany.Business
{
    public sealed partial class Company
    {
        public CompanySave ToSave()
        {
            var save = new CompanySave
            {
                dollars = Wallet.GetBalance(Economy.CurrencyType.Dollars),
                gold = Wallet.GetBalance(Economy.CurrencyType.GoldCoins),
                companyName = Owner.CompanyName,
                reputation = ReputationPoints,
                day = _day,
                hour = _hour,
                powerWasOff = _powerWasOff,
                scheduleVersion = ScheduleVersion,
                startHour = Schedule.StartHour,
                endHour = Schedule.EndHour,
                snacks = (int)Policies.Snacks,
                style = (int)Policies.Style,
                learning = (int)Policies.Learning,
                office = Office.ToSave(),
                boostHours = BoostHoursLeft,
                superHours = _super != null ? SuperHoursLeft : 0,
                stats = new StatsSave
                {
                    ordersAccepted = Stats.OrdersAccepted,
                    ordersCompleted = Stats.OrdersCompleted,
                    projectsStarted = Stats.ProjectsStarted,
                    projectsReleased = Stats.ProjectsReleased,
                    bonusesPaid = Stats.BonusesPaid,
                    billsPaid = Stats.BillsPaid,
                    promotions = Stats.Promotions,
                    repairs = Stats.Repairs,
                    outsourcingDone = Stats.OutsourcingDone,
                    totalEarned = Stats.TotalEarned,
                    vipOrdersDone = Stats.VipOrdersDone,
                    rushOnTime = Stats.RushOnTime,
                    hardOrdersDone = Stats.HardOrdersDone,
                    upgrades = Stats.Upgrades,
                    stockTrades = Stats.StockTrades,
                    stockProfit = Stats.StockProfit,
                    spins = Stats.Spins,
                    adsWatched = Stats.AdsWatched
                }
            };

            save.claimedQuests.AddRange(_claimedQuests);
            save.onboarding = (int)Onboarding;
            save.tutorialStep = TutorialStep;
            save.ownerName = Owner.Name;
            save.ownerAvatar = Owner.AvatarName;

            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                if (Schedule.IsWorkingDay(day))
                {
                    save.workDays.Add((int)day);
                }
            }

            save.pool.AddRange(_pool.Select(ProfileOf));
            save.candidates.AddRange(_candidates.Select(ProfileOf));
            save.employees.AddRange(_employees.Where(employee => !employee.IsSuper).Select(SaveEmployee));
            save.availableOrders.AddRange(_availableOrders.Select(SaveOrder));
            save.activeOrders.AddRange(_activeOrders.Select(SaveOrder));
            save.projects.AddRange(_projects.Select(SaveProject));
            save.results.AddRange(_results.Select(SaveResult));
            save.income.AddRange(_income.Select(SaveResult));
            save.inbox.AddRange(Inbox.Messages.Select(message => new MessageSave { day = message.Day, hour = message.Hour, text = message.Text, kind = (int)message.Kind }));
            save.bills.AddRange(_bills.Select(bill => new BillSave { day = bill.Day, amount = bill.Amount, paid = bill.IsPaid }));
            save.collection.AddRange(_collection);
            save.tickets = Tickets;
            save.pendingPrize = _pendingPrize;
            save.pendingMoney = _pendingMoney;
            save.jackpot = _jackpot;
            save.luckMeter = LuckMeter;
            save.adsToday = SaveAds();
            save.bankruptcyAdUsed = BankruptcyAdUsed;
            save.stocks.AddRange(Market.Stocks.Select(stock => new StockSave
            {
                ticker = stock.Listing.Ticker,
                price = stock.Price,
                history = stock.History.ToList(),
                shares = stock.Shares,
                cost = stock.Cost,
                trend = stock.Trend,
                trendLeft = stock.TrendLeft,
                buyAge = stock.BuyAge
            }));

            return save;
        }

        public void Restore(CompanySave save)
        {
            Wallet.Restore(save.dollars, save.gold);
            Owner.TryRename(save.companyName);
            ReputationPoints = save.reputation;
            _day = save.day;
            _hour = save.hour;
            _powerWasOff = save.powerWasOff;
            RestoreSchedule(save);
            Policies.Snacks = SnackBudget.None;
            Policies.Style = WorkStyle.Balanced;
            Policies.Learning = LearningTime.None;

            if (save.office != null)
            {
                Office.Restore(save.office);
            }

            _pool.Clear();
            _pool.AddRange(save.pool.Select(ProfileAt).Where(employee => employee != null));
            _candidates.Clear();
            _candidates.AddRange(save.candidates.Select(ProfileAt).Where(employee => employee != null));
            CandidatesVersion++;
            RestoreEmployees(save.employees);
            BoostHoursLeft = save.boostHours;
            _super = null;
            SuperHoursLeft = save.superHours;

            if (SuperHoursLeft > 0)
            {
                SummonSuper();
            }

            _availableOrders.Clear();
            _availableOrders.AddRange(save.availableOrders.Select(RestoreOrder));
            _activeOrders.Clear();
            _activeOrders.AddRange(save.activeOrders.Select(RestoreOrder));
            RestoreProjects(save.projects);

            _results.Clear();

            foreach (var result in save.results)
            {
                _results.Enqueue(RestoreResult(result));
            }

            _income.Clear();

            foreach (var income in save.income)
            {
                _income.Enqueue(RestoreResult(income));
            }

            Inbox.Clear();

            foreach (var message in save.inbox.AsEnumerable().Reverse())
            {
                Inbox.Add(new InboxMessage(message.day, message.hour, message.text, (InboxKind)message.kind));
            }

            _bills.Clear();

            foreach (var billSave in save.bills)
            {
                var bill = new UtilityBill(billSave.day, billSave.amount);

                if (billSave.paid)
                {
                    bill.MarkPaid();
                }

                _bills.Add(bill);
            }

            RestoreQuests(save.claimedQuests);
            RestoreCollection(save.collection);
            RestoreLottery(save.tickets, save.pendingPrize, save.pendingMoney, save.jackpot, save.luckMeter);
            RestoreAds(save.adsToday, save.bankruptcyAdUsed);

            foreach (var stockSave in save.stocks)
            {
                var stock = Market.Stocks.FirstOrDefault(item => item.Listing.Ticker == stockSave.ticker);
                stock?.Restore(stockSave.price, stockSave.history, stockSave.shares, stockSave.cost, stockSave.trend, stockSave.trendLeft, stockSave.buyAge);
            }
            RestoreOnboarding(save);

            if (save.stats != null)
            {
                Stats.OrdersAccepted = save.stats.ordersAccepted;
                Stats.OrdersCompleted = save.stats.ordersCompleted;
                Stats.ProjectsStarted = save.stats.projectsStarted;
                Stats.ProjectsReleased = save.stats.projectsReleased;
                Stats.BonusesPaid = save.stats.bonusesPaid;
                Stats.BillsPaid = save.stats.billsPaid;
                Stats.Promotions = save.stats.promotions;
                Stats.Repairs = save.stats.repairs;
                Stats.OutsourcingDone = save.stats.outsourcingDone;
                Stats.TotalEarned = save.stats.totalEarned;
                Stats.VipOrdersDone = save.stats.vipOrdersDone;
                Stats.RushOnTime = save.stats.rushOnTime;
                Stats.HardOrdersDone = save.stats.hardOrdersDone;
                Stats.Upgrades = save.stats.upgrades;
                Stats.StockTrades = save.stats.stockTrades;
                Stats.StockProfit = save.stats.stockProfit;
                Stats.Spins = save.stats.spins;
                Stats.AdsWatched = save.stats.adsWatched;
            }

            ApplyPolicies();
            UpdateSeats();
        }

        private const int SuperProfileIndex = -2;

        private int ProfileOf(Employee employee)
        {
            return employee == _super ? SuperProfileIndex : _everyone.IndexOf(employee);
        }

        private Employee ProfileAt(int index)
        {
            if (index == SuperProfileIndex)
            {
                return _super;
            }

            return index >= 0 && index < _everyone.Count ? _everyone[index] : null;
        }

        private List<Employee> StaffAt(IEnumerable<int> indices)
        {
            return indices.Select(ProfileAt).Where(employee => employee != null && _employees.Contains(employee)).ToList();
        }

        private const int ScheduleVersion = 2;

        private void RestoreSchedule(CompanySave save)
        {
            Schedule.Set(save.startHour, save.endHour);

            if (save.workDays.Count == 0 || save.scheduleVersion < ScheduleVersion)
            {
                return;
            }

            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                Schedule.TrySetDay(day, true);
            }

            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                Schedule.TrySetDay(day, save.workDays.Contains((int)day));
            }
        }

        private EmployeeSave SaveEmployee(Employee employee)
        {
            var save = new EmployeeSave
            {
                profile = ProfileOf(employee),
                level = (int)employee.Level,
                fatigue = employee.FatigueValue,
                experience = employee.Experience,
                warned = employee.IsWarnedAboutQuitting,
                sickHours = employee.SickHours,
                sickReason = employee.SickReason
            };

            if (employee.Workstation != null)
            {
                save.roomId = employee.Workstation.Room.Id;
                save.deskA = employee.Workstation.Desk.CellA;
                save.deskB = employee.Workstation.Desk.CellB;
            }

            return save;
        }

        private void RestoreEmployees(List<EmployeeSave> saves)
        {
            _employees.Clear();

            var workstations = Office.Workstations();

            foreach (var save in saves)
            {
                var employee = ProfileAt(save.profile);

                if (employee == null)
                {
                    continue;
                }

                employee.Release();
                employee.Restore((EmployeeLevel)save.level, save.fatigue, save.experience, save.warned);
                employee.RestoreSickness(save.sickHours, save.sickReason);
                _employees.Add(employee);

                var seat = workstations.FirstOrDefault(workstation =>
                    workstation.Room.Id == save.roomId
                    && workstation.Desk.CellA == save.deskA
                    && workstation.Desk.CellB == save.deskB);

                if (seat != null)
                {
                    employee.SitAt(seat);
                }
                else
                {
                    employee.LeaveWorkstation(Office.Hub);
                }
            }
        }

        private OrderSave SaveOrder(Order order)
        {
            var save = new OrderSave
            {
                type = (int)order.Type,
                title = order.Title,
                description = order.Description,
                difficulty = order.Difficulty,
                effort = order.EffortHours,
                reward = order.Reward,
                progress = order.Progress,
                inProgress = order.IsInProgress,
                perk = (int)order.Perk,
                deadline = order.DeadlineHours,
                hoursTaken = order.HoursTaken,
                late = order.IsLate,
                adUsed = order.AdUsed
            };

            save.staff.AddRange(order.Staff.Select(ProfileOf));
            save.boosts.AddRange(SaveBoosts(order));
            save.requirements.AddRange(order.Requirements.Select(requirement => new RequirementSave { specialty = (int)requirement.Specialty, minLevel = (int)requirement.MinLevel }));
            return save;
        }

        private Order RestoreOrder(OrderSave save)
        {
            var requirements = save.requirements
                .Select(requirement => new StaffRequirement((Specialty)requirement.specialty, (EmployeeLevel)requirement.minLevel))
                .ToArray();
            var order = new Order((OrderType)save.type, save.title, save.description, save.difficulty, save.effort, save.reward, requirements, (OrderPerk)save.perk, save.deadline);

            order.RestoreDeadline(save.hoursTaken, save.late);

            if (save.adUsed)
            {
                order.UseAd();
            }
            order.RestoreProgress(save.progress, save.inProgress);
            order.RestoreBoosts(save.boosts.Select(boost => new SpeedBoost(boost.factor, boost.hours)));
            order.Join(StaffAt(save.staff));
            return order;
        }

        private ProjectSave SaveProject(Project project)
        {
            var save = new ProjectSave
            {
                status = (int)project.Status,
                progress = project.Progress,
                inProgress = project.IsInProgress,
                daysLive = project.DaysLive,
                hoursSinceFix = project.HoursSinceFix,
                repairing = project.Repair != null,
                incomeFactor = project.IncomeFactor,
                incomeHours = project.IncomeHoursLeft,
                adUsed = project.AdUsed,
                upgradeLevel = project.UpgradeLevel,
                upgrading = project.Upgrade != null
            };

            if (project.Upgrade != null)
            {
                save.upgradeProgress = project.Upgrade.Progress;
                save.upgradeStaff.AddRange(project.Upgrade.Staff.Select(ProfileOf));
            }

            save.boosts.AddRange(SaveBoosts(project));

            save.staff.AddRange(project.Staff.Select(ProfileOf));

            if (project.Repair != null)
            {
                save.repairProgress = project.Repair.Progress;
                save.repairStaff.AddRange(project.Repair.Staff.Select(ProfileOf));
            }

            return save;
        }

        private void RestoreProjects(List<ProjectSave> saves)
        {
            _repairs.Clear();
            _upgrades.Clear();

            for (var i = 0; i < saves.Count && i < _projects.Count; i++)
            {
                var project = _projects[i];
                var save = saves[i];

                project.RestoreState((ProjectStatus)save.status, save.daysLive, save.hoursSinceFix);
                project.RestoreProgress(save.progress, save.inProgress);
                project.RestoreBoosts(save.boosts.Select(boost => new SpeedBoost(boost.factor, boost.hours)));
                project.SetIncomeFactor(save.incomeHours > 0f ? save.incomeFactor : 1f, save.incomeHours);
                project.Join(StaffAt(save.staff));
                project.RestoreUpgradeLevel(save.upgradeLevel);

                if (save.adUsed)
                {
                    project.UseAd();
                }

                if (save.upgrading)
                {
                    var upgrade = new ProjectUpgrade(project);
                    upgrade.RestoreProgress(save.upgradeProgress, true);
                    upgrade.Join(StaffAt(save.upgradeStaff));
                    project.StartUpgrade(upgrade);
                    _upgrades.Add(upgrade);
                }

                if (!save.repairing)
                {
                    continue;
                }

                var repair = new Repair(project);
                repair.RestoreProgress(save.repairProgress, true);
                repair.Join(StaffAt(save.repairStaff));
                project.StartRepair(repair);
                _repairs.Add(repair);
            }
        }

        private static IEnumerable<BoostSave> SaveBoosts(WorkItem work)
        {
            return work.Boosts.Select(boost => new BoostSave { factor = boost.Factor, hours = boost.Hours });
        }

        private static ResultSave SaveResult(WorkResult result)
        {
            return new ResultSave
            {
                kind = (int)result.Kind,
                title = result.Title,
                icon = result.IconName,
                reward = result.Reward,
                gold = result.Gold,
                hourlyIncome = result.HourlyIncome,
                reputation = result.ReputationReward,
                avatar = result.AvatarName,
                detail = result.Detail,
                salary = result.Salary,
                good = result.IsGood
            };
        }

        private static WorkResult RestoreResult(ResultSave save)
        {
            return WorkResult.Restore((ResultKind)save.kind, save.title, save.icon, save.reward, save.gold, save.hourlyIncome, save.reputation, save.avatar, save.detail, save.salary, save.good);
        }
    }
}
