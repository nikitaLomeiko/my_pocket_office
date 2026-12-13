using System;
using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business
{
    public static class OrderCatalog
    {
        private const double VipChance = 0.08;
        private const double RushChance = 0.15;
        private const double RushSlack = 1.3;
        private const int MinRushHours = 6;

        private static readonly int[] EffortByDifficulty = { 3, 9, 36, 80, 160 };
        private static readonly long[] RatePerEffort = { 30, 32, 36, 40, 46 };
        private const int DifficultySpread = 3;
        private const double PreferredChance = 0.75;

        private static readonly EmployeeLevel[][] LevelsByDifficulty =
        {
            new[] { EmployeeLevel.Intern },
            new[] { EmployeeLevel.Junior },
            new[] { EmployeeLevel.Junior, EmployeeLevel.Middle },
            new[] { EmployeeLevel.Junior, EmployeeLevel.Middle, EmployeeLevel.Senior },
            new[] { EmployeeLevel.Middle, EmployeeLevel.Middle, EmployeeLevel.Senior, EmployeeLevel.Senior }
        };

        private static readonly Dictionary<OrderType, Specialty[]> TeamByType = new()
        {
            [OrderType.Development] = new[] { Specialty.Frontend, Specialty.Backend, Specialty.Designer, Specialty.Qa, Specialty.Manager, Specialty.GameDev },
            [OrderType.Support] = new[] { Specialty.Backend, Specialty.DevOps, Specialty.Qa, Specialty.Frontend, Specialty.Manager },
            [OrderType.FeatureRework] = new[] { Specialty.Frontend, Specialty.Backend, Specialty.Qa, Specialty.Designer, Specialty.Manager },
            [OrderType.Seo] = new[] { Specialty.Seo, Specialty.Designer, Specialty.Frontend, Specialty.Manager, Specialty.Qa }
        };

        private static readonly Dictionary<OrderType, Brief[]> BriefsByType = new()
        {
            [OrderType.Development] = new[]
            {
                new Brief("Bakery landing page", "A local bakery wants a bright one-page site with a menu and an order form."),
                new Brief("Booking widget", "A barber shop needs an online booking widget for its website."),
                new Brief("Event registration site", "A small conference wants a site where guests can sign up and pay."),
                new Brief("Inventory tracker", "A warehouse asks for a simple web tool to track stock on shelves."),
                new Brief("Clinic web portal", "A private clinic wants a portal where patients see visits and results."),
                new Brief(
                    "Fitness studio app",
                    "A fitness studio wants a web app with class schedules, payments and a trainer chat.",
                    Specialty.Designer, Specialty.Frontend, Specialty.Backend, Specialty.Qa),
                new Brief(
                    "Food delivery service",
                    "A restaurant chain needs its own delivery site with live courier tracking.",
                    Specialty.Manager, Specialty.Designer, Specialty.Frontend, Specialty.Backend, Specialty.DevOps),
                new Brief(
                    "Promo mini-game",
                    "A soda brand wants a fun browser mini-game for its summer campaign.",
                    Specialty.GameDev, Specialty.Designer, Specialty.Frontend),
                new Brief(
                    "E-learning portal",
                    "A school network orders a portal with courses, tests and video lessons.",
                    Specialty.Manager, Specialty.Designer, Specialty.Frontend, Specialty.Backend, Specialty.Qa, Specialty.DevOps),
                new Brief("Wedding invitation site", "A young couple wants a cute site with their story, a map and an RSVP form."),
                new Brief("Pet shelter catalog", "An animal shelter needs a site where people can find and adopt pets."),
                new Brief("Crypto price bot", "A trader wants a bot that posts price alerts to a chat every minute."),
                new Brief(
                    "Smart farm dashboard",
                    "A farm wants a dashboard that shows sensors in greenhouses and waters plants remotely.",
                    Specialty.Backend, Specialty.Frontend, Specialty.DevOps),
                new Brief(
                    "Museum AR tour",
                    "A city museum wants a phone tour where paintings come alive on screen.",
                    Specialty.GameDev, Specialty.Designer, Specialty.Frontend, Specialty.Qa)
            },
            [OrderType.Support] = new[]
            {
                new Brief("Online shop upkeep", "Keep a client's web shop running: fix bugs, update plugins, watch uptime."),
                new Brief("Server monitoring", "Watch the client's servers, react to alerts and keep backups fresh."),
                new Brief("CRM maintenance", "Support an old CRM: answer tickets and patch broken reports."),
                new Brief("Mobile app hotfixes", "The client's app crashes on new phones. Find and fix the issues."),
                new Brief("Hosting migration", "Move a client's site to a new host without downtime."),
                new Brief(
                    "Marketplace 24/7 support",
                    "Keep a busy marketplace alive day and night and answer partner tickets.",
                    Specialty.DevOps, Specialty.Backend, Specialty.Qa, Specialty.Manager),
                new Brief(
                    "Security patch rollout",
                    "Patch a client's services after a security alert and test that nothing broke.",
                    Specialty.Backend, Specialty.DevOps, Specialty.Qa),
                new Brief(
                    "Game server upkeep",
                    "Keep an online game's servers stable and fix gameplay bugs from players.",
                    Specialty.GameDev, Specialty.Backend, Specialty.DevOps, Specialty.Qa),
                new Brief("Black Friday readiness", "A shop expects ten times more buyers on sale day. Make sure nothing falls."),
                new Brief("Lost database rescue", "The client deleted a table by mistake. Restore what you can from backups."),
                new Brief("Email deliverability fix", "The client's newsletters land in spam. Find out why and fix it."),
                new Brief("Project rescue plan", "A client's project is months late. Audit it and write a realistic rescue plan.", Specialty.Manager),
                new Brief(
                    "Bank app incident",
                    "A small bank's app shows wrong balances. Fix it fast and calmly.",
                    Specialty.Backend, Specialty.Qa, Specialty.Manager)
            },
            [OrderType.FeatureRework] = new[]
            {
                new Brief("New checkout flow", "Rework the checkout of a web shop so buyers finish orders faster."),
                new Brief("Dark theme", "Add a dark theme to an existing dashboard without breaking layouts."),
                new Brief("Search upgrade", "The client's catalog search is slow and dumb. Make it fast and smart."),
                new Brief("Payments integration", "Connect a new payment provider to an existing service."),
                new Brief("Admin panel rework", "Rebuild a clumsy admin panel so managers can work in half the clicks."),
                new Brief(
                    "Redesign and rebuild",
                    "Give an old web service a fresh look and rebuild screens around it.",
                    Specialty.Designer, Specialty.Frontend, Specialty.Backend, Specialty.Qa),
                new Brief(
                    "Multiplayer mode",
                    "Add online multiplayer to a client's indie game.",
                    Specialty.GameDev, Specialty.Backend, Specialty.DevOps, Specialty.Qa),
                new Brief(
                    "Loyalty program",
                    "Add bonus points, levels and rewards to a retail web shop.",
                    Specialty.Manager, Specialty.Designer, Specialty.Frontend, Specialty.Backend),
                new Brief("Accessibility pass", "Make a city services site usable for people with screen readers."),
                new Brief("Offline mode", "Teach a field app to work without internet and sync later."),
                new Brief("Old code cleanup", "A ten-year-old project scares every developer. Untangle the worst parts."),
                new Brief("Agile coaching", "A chaotic startup asks for a manager to set up sprints, boards and calm meetings.", Specialty.Manager),
                new Brief(
                    "AI support chat",
                    "Add a smart chat assistant to a client's support page.",
                    Specialty.Backend, Specialty.Frontend, Specialty.Designer, Specialty.Qa)
            },
            [OrderType.Seo] = new[]
            {
                new Brief("Local SEO audit", "Find why a dental clinic does not show up in local search results."),
                new Brief("Blog SEO support", "Optimize articles and tags of a travel blog every week."),
                new Brief("Shop SEO boost", "Raise a web shop's product pages in search results."),
                new Brief("Site speed for SEO", "Make a slow corporate site load fast to climb in search."),
                new Brief("Keyword strategy", "Collect keywords and plan content for a growing startup."),
                new Brief(
                    "Product launch campaign",
                    "Prepare a new product's site for launch: pages, speed and search rankings.",
                    Specialty.Seo, Specialty.Designer, Specialty.Frontend, Specialty.Manager),
                new Brief(
                    "Shop relaunch for search",
                    "Rebuild a web shop's catalog structure so search engines love it.",
                    Specialty.Seo, Specialty.Frontend, Specialty.Backend, Specialty.Qa),
                new Brief(
                    "Content factory",
                    "Set up a steady flow of articles and visuals that bring search traffic.",
                    Specialty.Seo, Specialty.Designer, Specialty.Manager),
                new Brief("Restaurant map listing", "Put a family restaurant on every map app with photos and reviews."),
                new Brief("Competitor research", "Find out how rivals get their traffic and write a plan to beat them."),
                new Brief("Video channel growth", "Optimize titles, tags and previews of a cooking video channel."),
                new Brief(
                    "International launch",
                    "Prepare a shop for search in five new countries: languages, pages and speed.",
                    Specialty.Seo, Specialty.Frontend, Specialty.Manager, Specialty.Qa)
            }
        };

        private static readonly long[] OutsourcingDayRate = { 90, 150, 250, 380, 550 };
        private const int MinOutsourcingDays = 1;
        private const int MaxOutsourcingDays = 3;

        private static readonly OrderType[] Types = (OrderType[])Enum.GetValues(typeof(OrderType));

        public static Order CreateRandom(Random random, int reputation, IReadOnlyCollection<Specialty> preferred = null)
        {
            var difficulty = RollDifficulty(random, Reputation.MaxOrderDifficulty(reputation));
            return Create(random, Types[random.Next(Types.Length)], difficulty, reputation, preferred);
        }

        public static Order CreateStarter(Random random)
        {
            var solo = BriefsByType[OrderType.Development].Where(brief => brief.Team == null).ToArray();
            return Create(random, OrderType.Development, solo[random.Next(solo.Length)], 1, 0, OrderPerk.None, null);
        }

        public static Order Create(Random random, OrderType type, int difficulty, int reputation, IReadOnlyCollection<Specialty> preferred = null)
        {
            if (type == OrderType.Outsourcing)
            {
                return CreateOutsourcing(random, difficulty, reputation, preferred);
            }

            var size = LevelsByDifficulty[Math.Clamp(difficulty, 1, Reputation.MaxDifficulty) - 1].Length;
            var briefs = BriefsByType[type].Where(brief => brief.Team == null || brief.Team.Length <= size + 1).ToArray();
            return Create(random, type, briefs[random.Next(briefs.Length)], difficulty, reputation, RollPerk(random), preferred);
        }

        private static Order Create(Random random, OrderType type, Brief brief, int difficulty, int reputation, OrderPerk perk, IReadOnlyCollection<Specialty> preferred)
        {
            var index = Math.Clamp(difficulty, 1, Reputation.MaxDifficulty) - 1;
            var baseLevels = LevelsByDifficulty[index];
            var team = brief.Team ?? RandomTeam(random, type, baseLevels.Length, preferred);
            var teamScale = team.Length / (double)baseLevels.Length;
            var spread = 0.85 + random.NextDouble() * 0.3;
            var effort = (int)Math.Round(EffortByDifficulty[index] * teamScale * (0.85 + random.NextDouble() * 0.3));
            var reward = effort * RatePerEffort[index] * spread * Reputation.RewardMultiplier(reputation) * PerkFactor(perk);
            var requirements = Requirements(team, TeamLevels(baseLevels, team.Length));
            var deadline = perk == OrderPerk.Rush ? RushHours(effort, requirements) : 0;

            return new Order(
                type,
                brief.Title,
                brief.Description,
                index + 1,
                effort,
                (long)Math.Round(reward / 10.0) * 10,
                requirements,
                perk,
                deadline);
        }

        private static Specialty[] RandomTeam(Random random, OrderType type, int size, IReadOnlyCollection<Specialty> preferred)
        {
            var pool = TeamByType[type].ToList();
            var team = new List<Specialty>();

            while (team.Count < size && pool.Count > 0)
            {
                var needsMaker = team.Count == size - 1 && team.All(specialty => specialty == Specialty.Manager);
                var options = needsMaker ? pool.Where(specialty => specialty != Specialty.Manager).ToList() : pool;
                var pick = Pick(random, options, preferred);
                team.Add(pick);
                pool.Remove(pick);
            }

            return team.ToArray();
        }

        private static Specialty Pick(Random random, IReadOnlyList<Specialty> pool, IReadOnlyCollection<Specialty> preferred)
        {
            var known = preferred == null ? new List<Specialty>() : pool.Where(preferred.Contains).ToList();
            var source = known.Count > 0 && random.NextDouble() < PreferredChance ? known : pool;
            return source[random.Next(source.Count)];
        }

        private static OrderPerk RollPerk(Random random)
        {
            var roll = random.NextDouble();

            if (roll < VipChance)
            {
                return OrderPerk.Vip;
            }

            return roll < VipChance + RushChance ? OrderPerk.Rush : OrderPerk.None;
        }

        private static double PerkFactor(OrderPerk perk)
        {
            return perk switch
            {
                OrderPerk.Vip => Order.VipRewardFactor,
                OrderPerk.Rush => Order.RushRewardFactor,
                _ => 1.0
            };
        }

        private static int RushHours(int effort, StaffRequirement[] requirements)
        {
            var speed = requirements.Sum(requirement => EmployeeLevelRules.BaseSpeed(requirement.MinLevel));
            return Math.Max(MinRushHours, (int)Math.Ceiling(effort / Math.Max(0.1, speed) * RushSlack));
        }

        private static Order CreateOutsourcing(Random random, int difficulty, int reputation, IReadOnlyCollection<Specialty> preferred)
        {
            var index = Math.Clamp(difficulty, 1, Reputation.MaxDifficulty) - 1;
            var level = (EmployeeLevel)Math.Min(index, (int)EmployeeLevel.Lead);
            var specialties = (Specialty[])Enum.GetValues(typeof(Specialty));
            var specialty = Pick(random, specialties, preferred);
            var days = random.Next(MinOutsourcingDays, MaxOutsourcingDays + 1);
            var spread = 0.9 + random.NextDouble() * 0.2;
            var reward = OutsourcingDayRate[index] * days * spread * Reputation.RewardMultiplier(reputation);
            var title = SpecialtyNames.Title(specialty);

            return new Order(
                OrderType.Outsourcing,
                $"{title} on loan",
                $"A client needs a {level} {title} in their office for {days} day{(days == 1 ? string.Empty : "s")}. The employee leaves your office and comes back rested or tired.",
                index + 1,
                days * 24,
                (long)Math.Round(reward / 10.0) * 10,
                new[] { new StaffRequirement(specialty, level) });
        }

        private static EmployeeLevel[] TeamLevels(EmployeeLevel[] baseLevels, int teamSize)
        {
            var extraLevel = baseLevels[0] == EmployeeLevel.Intern ? EmployeeLevel.Intern : EmployeeLevel.Junior;

            return Enumerable.Repeat(extraLevel, Math.Max(0, teamSize - baseLevels.Length))
                .Concat(baseLevels.Skip(Math.Max(0, baseLevels.Length - teamSize)))
                .ToArray();
        }

        private static int RollDifficulty(Random random, int maxDifficulty)
        {
            var low = Math.Max(1, maxDifficulty - DifficultySpread);
            var total = Enumerable.Range(low, maxDifficulty - low + 1).Sum();
            var roll = random.Next(total);

            for (var difficulty = low; difficulty <= maxDifficulty; difficulty++)
            {
                roll -= difficulty;

                if (roll < 0)
                {
                    return difficulty;
                }
            }

            return maxDifficulty;
        }

        private static StaffRequirement[] Requirements(Specialty[] team, EmployeeLevel[] levels)
        {
            return levels
                .Select((level, slot) => new StaffRequirement(team[slot], level))
                .ToArray();
        }

        private readonly struct Brief
        {
            public Brief(string title, string description, params Specialty[] team)
            {
                Title = title;
                Description = description;
                Team = team.Length == 0 ? null : team;
            }

            public string Title { get; }

            public string Description { get; }

            public Specialty[] Team { get; }
        }
    }
}
