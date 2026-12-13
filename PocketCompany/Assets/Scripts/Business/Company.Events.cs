using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PocketCompany.Business.Events;
using PocketCompany.Economy;

namespace PocketCompany.Business
{
    public sealed partial class Company
    {
        public const double WorkEventChance = 0.08;
        public const double LiveEventChance = 0.015;
        public const double OfficeEventChance = 0.05;
        private const double EarlyOfficeBoost = 1.6;
        private const int EarlyLevel = 3;

        private const double BaseBadChance = 0.5;
        private const double OfficeBadShare = 0.7;
        private const double MinHarshness = 0.25;
        private const int FullHarshnessLevel = 6;
        private const double YouthBadBonus = 0.3;
        private const int YoungAge = 25;

        public bool EventsEnabled { get; set; } = true;

        public bool TestWorkEvent(bool project, bool good)
        {
            var work = project
                ? _projects.Where(item => item.Status == ProjectStatus.InDevelopment && item.Staff.Count > 0).Cast<WorkItem>().ToList()
                : _activeOrders.Where(item => !item.IsOutsourcing && item.Staff.Count > 0).Cast<WorkItem>().ToList();

            if (work.Count == 0)
            {
                return false;
            }

            ApplyWorkEvent(work[_random.Next(work.Count)], good);
            return true;
        }

        public bool TestLiveEvent(int kind)
        {
            var live = _projects.Where(project => project.Status == ProjectStatus.Released).ToList();

            if (live.Count == 0)
            {
                return false;
            }

            ApplyLiveEvent(live[_random.Next(live.Count)], kind);
            return true;
        }

        public bool TestSickness()
        {
            return Sickness(_employees.Where(employee => !employee.IsSuper && !employee.IsAway).ToList(), "Caught the flu", "the flu", 2f, 3f);
        }

        public bool TestBreakage()
        {
            return Breakage(item => !item.IsSeat, "Something broke", "A piece of furniture broke for good.");
        }

        public bool TestGoodOfficeEvent()
        {
            var present = _employees.Where(employee => !employee.IsSuper && !employee.IsAway).ToList();
            return TeamPerk(present, "Pizza party", "Someone ordered pizza for everybody. Team fatigue -10%.", employee => employee.AddFatigue(-10f))
                || Gift("Found money", "Someone found an envelope of cash behind the server rack.", 250, 0);
        }

        public bool TestRandomEvent()
        {
            var work = _activeOrders.Where(order => !order.IsOutsourcing && order.Staff.Count > 0).Cast<WorkItem>()
                .Concat(_projects.Where(project => project.Status == ProjectStatus.InDevelopment && project.Staff.Count > 0))
                .ToList();

            if (work.Count > 0 && _random.NextDouble() < 0.5)
            {
                ApplyWorkEvent(work[_random.Next(work.Count)]);
                return true;
            }

            return TryOfficeEvent() || TryLiveEvent();
        }

        private void RollWorkEvents(IEnumerable<WorkItem> work)
        {
            if (!EventsEnabled || IsOnboarding)
            {
                return;
            }

            foreach (var item in work.Where(item => item is Order or Project && item.Staff.Count > 0 && !item.IsFinished).ToArray())
            {
                if (_random.NextDouble() < WorkEventChance)
                {
                    ApplyWorkEvent(item);
                }
            }
        }

        private void ApplyWorkEvent(WorkItem work)
        {
            var staff = work.Staff.ToList();
            var young = staff.Count(employee => !employee.IsSuper && (employee.Age < YoungAge || employee.Level <= EmployeeLevel.Junior));
            var badChance = (BaseBadChance + YouthBadBonus * young / Math.Max(1, staff.Count)) * Harshness;
            ApplyWorkEvent(work, _random.NextDouble() >= badChance);
        }

        private void ApplyWorkEvent(WorkItem work, bool good)
        {
            var staff = work.Staff.ToList();
            var pool = (work is Project ? EventCatalog.ProjectEvents : EventCatalog.OrderEvents).Where(item => item.Good == good).ToList();
            var picked = pool[_random.Next(pool.Count)];
            var hero = staff.Count > 0 ? staff[_random.Next(staff.Count)] : null;
            var effects = new List<string>();
            long payout = 0;

            if (Math.Abs(picked.SpeedFactor - 1f) > 0.001f)
            {
                work.AddBoost(picked.SpeedFactor, picked.SpeedHours);
                effects.Add($"Speed {Signed((picked.SpeedFactor - 1f) * 100f)}% for {picked.SpeedHours:0} h");
            }

            if (Math.Abs(picked.ProgressShare) > 0.001f)
            {
                work.AddProgress(picked.ProgressShare * work.EffortHours);
                effects.Add($"Progress {Signed(picked.ProgressShare * 100f)}%");
            }

            if (Math.Abs(picked.RewardShare) > 0.001f && work is Order order)
            {
                var delta = (long)Math.Round(order.Reward * picked.RewardShare / 10.0) * 10;
                order.AdjustReward(delta);
                effects.Add($"Reward {(delta >= 0 ? "+" : "-")}{Money(Math.Abs(delta))}");
            }

            if (Math.Abs(picked.Fatigue) > 0.001f)
            {
                foreach (var employee in staff)
                {
                    employee.AddFatigue(picked.Fatigue);
                }

                effects.Add($"Team fatigue {Signed(picked.Fatigue)}%");
            }

            if (picked.Reputation != 0)
            {
                ReputationPoints = Math.Max(0, ReputationPoints + picked.Reputation);
                effects.Add($"Reputation {Signed(picked.Reputation)}");
            }

            if (picked.Money > 0)
            {
                payout = picked.Money;
                effects.Add($"+{Money(payout)}");
            }
            else if (picked.Money < 0)
            {
                Wallet.SpendUpTo(CurrencyType.Dollars, -picked.Money);
                effects.Add($"-{Money(-picked.Money)}");
            }

            var text = picked.Text.Replace("{name}", hero?.Name ?? "Someone");
            var icon = work is Order taken ? OrderTypeInfo.IconName(taken.Type) : (work as Project)?.IconName;
            PushResult(WorkResult.ForEvent(picked.Title, $"{work.Title}: {text}\n{string.Join(". ", effects)}.", good, icon, hero?.AvatarName, payout, 0));
        }

        private void RollLiveEvents()
        {
            if (!EventsEnabled || IsOnboarding)
            {
                return;
            }

            foreach (var project in _projects.Where(project => project.Status == ProjectStatus.Released).ToArray())
            {
                if (_random.NextDouble() < LiveEventChance)
                {
                    ApplyLiveEvent(project);
                }
            }
        }

        private bool TryLiveEvent()
        {
            var live = _projects.Where(project => project.Status == ProjectStatus.Released).ToList();

            if (live.Count == 0)
            {
                return false;
            }

            ApplyLiveEvent(live[_random.Next(live.Count)]);
            return true;
        }

        public double Harshness => Math.Clamp((Level - 1) / (double)(FullHarshnessLevel - 1), MinHarshness, 1.0);

        private void ApplyLiveEvent(Project project)
        {
            var kind = _random.Next(6);

            if (kind >= 3 && _random.NextDouble() >= Harshness)
            {
                kind = _random.Next(3);
            }

            ApplyLiveEvent(project, kind);
        }

        private void ApplyLiveEvent(Project project, int kind)
        {
            switch (kind)
            {
                case 0:
                    project.SetIncomeFactor(3f, 24f);
                    LiveResult(project, "Gone viral!", "Everyone is sharing it. Income x3 for 24 h.", true);
                    break;
                case 1:
                    project.SetIncomeFactor(2f, 48f);
                    LiveResult(project, "Featured in the store", "The store put it on the front page. Income x2 for 48 h.", true);
                    break;
                case 2:
                    ReputationPoints += 3;
                    LiveResult(project, "Glowing review", "A famous blogger praised it. Reputation +3.", true);
                    break;
                case 3:
                    project.Break();
                    _breakdowns++;
                    LiveResult(project, "Hacked!", "Hackers broke in and took it down. Send developers to repair it in My Projects.", false);
                    break;
                case 4:
                    var fine = Math.Max(200, project.HourlyIncome * 10);
                    Wallet.SpendUpTo(CurrencyType.Dollars, fine);
                    LiveResult(project, "Lawsuit", $"Someone sued over the name and logo. The court fine is {Money(fine)}.", false);
                    break;
                default:
                    project.SetIncomeFactor(0.5f, 48f);
                    LiveResult(project, "A copycat appeared", "A competitor released a cheap clone. Income x0.5 for 48 h.", false);
                    break;
            }
        }

        private void LiveResult(Project project, string title, string text, bool good)
        {
            PushResult(WorkResult.ForEvent(title, $"{project.Title}: {text}", good, project.IconName, null, 0, 0));
        }

        private void RollOfficeEvents()
        {
            if (!EventsEnabled || IsOnboarding)
            {
                return;
            }

            var chance = OfficeEventChance * (Level <= EarlyLevel ? EarlyOfficeBoost : 1.0);

            if (_random.NextDouble() < chance)
            {
                TryOfficeEvent();
            }
        }

        private bool TryOfficeEvent()
        {
            var present = _employees.Where(employee => !employee.IsSuper && !employee.IsAway).ToList();
            var bad = new List<Func<bool>>
            {
                () => Sickness(present, "Caught the flu", "the flu", 24f, 48f),
                () => Sickness(present, "Broken arm", "a broken arm", 72f, 72f),
                () => Sickness(present, "Food poisoning", "a bad burrito", 12f, 18f),
                () => Breakage(item => item.Id.StartsWith("desk_computer"), "Computer died", "A computer burned out with a puff of smoke. The desk is gone."),
                () => Breakage(item => item.Category == FurnitureCategory.Sofa || item.Category == FurnitureCategory.Pouf, "Torn sofa", "Someone tore the sofa apart. It went to the dump."),
                () => Breakage(item => item.Id.StartsWith("kitchen_counter") || item.Id.StartsWith("vending_machine") || item.Id.StartsWith("water_cooler"), "Coffee disaster", "The coffee machine exploded. The team is in shock."),
                () => Breakage(item => item.Category == FurnitureCategory.Plant, "Plant died", "Nobody watered the plant. It is gone."),
                () => Breakage(item => item.Category == FurnitureCategory.Lamp, "Lamp smashed", "A lamp fell over and broke into pieces."),
                () => Breakage(item => item.Id.StartsWith("printer"), "Printer jam", "The printer jammed for the last time."),
                () => TeamPerk(present, "Noisy neighbors", "The neighbors started a renovation. Team fatigue +6%.", employee => employee.AddFatigue(6f), false),
                () => Fine("Office leak", "A pipe burst above the office. The plumber was not cheap.", 150),
                () => Fine("Parking ticket", "The delivery van got a parking ticket. Somebody has to pay.", 60)
            };
            var good = new List<Func<bool>>
            {
                () => TeamPerk(present, "Pizza party", "Someone ordered pizza for everybody. Team fatigue -10%.", employee => employee.AddFatigue(-10f)),
                () => TeamPerk(present, "Tech meetup", "The team went to a meetup and learned a lot. Experience +6 for everyone.", employee => GainExperience(employee, 6f)),
                () => Gift("Thank-you gift", "An old client sent a thank-you gift.", 0, 3),
                () => Gift("Found money", "Someone found an envelope of cash behind the server rack.", 250, 0),
                () => TeamPerk(present, "Team lunch", "The team had a long lunch together. Team fatigue -8%.", employee => employee.AddFatigue(-8f)),
                () => TeamPerk(present, "Fresh flowers", "Someone brought flowers. The office smells great. Team fatigue -5%.", employee => employee.AddFatigue(-5f)),
                () => TeamPerk(present, "Online course", "The team watched a great online course. Experience +4 for everyone.", employee => GainExperience(employee, 4f)),
                () => Gift("Referral bonus", "An old client recommended you and sent a referral bonus.", 300, 0),
                () => Gift("Startup award", "Your studio won a small local startup award.", 400, 1),
                () => Gift("Lucky lottery", "The team chipped in for a lottery ticket and won a little.", 150, 0),
                () => Praise("Blog mention", "A tech blog mentioned your studio. Reputation +2.", 2)
            };

            var first = _random.NextDouble() < OfficeBadShare * Harshness ? bad : good;
            var second = first == bad ? good : bad;

            return TryAny(first) || (second == good && TryAny(second));
        }

        private bool TryAny(List<Func<bool>> options)
        {
            for (var attempt = 0; attempt < options.Count; attempt++)
            {
                if (options[_random.Next(options.Count)]())
                {
                    return true;
                }
            }

            return false;
        }

        private bool Sickness(List<Employee> present, string title, string reason, float minHours, float maxHours)
        {
            if (present.Count == 0)
            {
                return false;
            }

            var employee = present[_random.Next(present.Count)];
            var hours = minHours + (float)_random.NextDouble() * (maxHours - minHours);
            employee.FallSick(hours, reason);
            PushResult(WorkResult.ForEvent(title, $"{employee.Name} is out with {reason} for {hours:0} h and will not work.", false, null, employee.AvatarName, 0, 0));
            return true;
        }

        private bool Breakage(Func<FurnitureItem, bool> match, string title, string text)
        {
            var item = Office.TryDestroy(match, _random);

            if (item == null)
            {
                return false;
            }

            UpdateSeats();
            PushResult(WorkResult.ForEvent(title, $"{text} Lost: {item.Name}.", false, null, null, 0, 0));
            return true;
        }

        private bool Fine(string title, string text, long amount)
        {
            Wallet.SpendUpTo(CurrencyType.Dollars, amount);
            PushResult(WorkResult.ForEvent(title, $"{text} -{Money(amount)}", false, null, null, 0, 0));
            return true;
        }

        private bool Praise(string title, string text, int points)
        {
            AddReputation(points);
            PushResult(WorkResult.ForEvent(title, text, true, null, null, 0, 0));
            return true;
        }

        private bool TeamPerk(List<Employee> present, string title, string text, Action<Employee> apply, bool good = true)
        {
            if (present.Count == 0)
            {
                return false;
            }

            foreach (var employee in present)
            {
                apply(employee);
            }

            PushResult(WorkResult.ForEvent(title, text, good, null, null, 0, 0));
            return true;
        }

        private bool Gift(string title, string text, long money, long gold)
        {
            PushResult(WorkResult.ForEvent(title, text, true, null, null, money, gold));
            return true;
        }

        private void TickSickness()
        {
            foreach (var employee in _employees.Where(employee => employee.IsSick).ToArray())
            {
                if (employee.TickSickness())
                {
                    Notify($"{employee.Name} is healthy and back to work.", InboxKind.Good);
                }
            }
        }

        private static string Signed(float value)
        {
            var rounded = Math.Round(value);
            return (rounded >= 0 ? "+" : "") + rounded.ToString(CultureInfo.InvariantCulture);
        }

        private static string Money(long amount)
        {
            return "$" + amount.ToString("N0", CultureInfo.InvariantCulture);
        }
    }
}
