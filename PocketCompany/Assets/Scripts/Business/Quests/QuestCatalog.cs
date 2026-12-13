using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business.Quests
{
    public static class QuestCatalog
    {
        public static readonly IReadOnlyList<Quest> All = new[]
        {
            new Quest("first_desk", "First workplace", "Put a desk and a chair next to each other in the office.", c => c.WorkstationCount, 1, 100, 1),
            new Quest("first_hire", "First employee", "Hire anyone in the Hire tab.", Staff, 1, 100, 1),
            new Quest("first_order", "First client", "Take any order in Work > Orders.", c => c.Stats.OrdersAccepted, 1, 50, 1),
            new Quest("first_done", "Job done", "Finish your first order.", c => c.Stats.OrdersCompleted, 1, 150, 3, 1),
            new Quest("name", "Make it yours", "Give your company a new name in the Company tab.", c => c.Owner.CompanyName != PlayerProfile.Placeholder().CompanyName ? 1 : 0, 1, 100, 1),
            new Quest("bill", "Lights on", "Pay an electricity and water bill in the inbox.", c => c.Stats.BillsPaid, 1, 80, 1),
            new Quest("desks_3", "Room to grow", "Have 3 workplaces.", c => c.WorkstationCount, 3, 250, 4),
            new Quest("team_3", "Small team", "Have 3 employees.", Staff, 3, 300, 5, 1),
            new Quest("decor_3", "Cozy office", "Place 3 items that are not desks or chairs: plants, sofas, coffee...", Decor, 3, 200, 2),
            new Quest("orders_5", "Regular clients", "Finish 5 orders.", c => c.Stats.OrdersCompleted, 5, 400, 6, 1),
            new Quest("bonus", "Generous boss", "Pay your team a bonus in the Team tab.", c => c.Stats.BonusesPaid, 1, 150, 2),
            new Quest("level_3", "Getting known", "Reach company level 3.", Level, 3, 300, 0, 1),
            new Quest("project_start", "Own product", "Start your own project in Work > Projects.", c => c.Stats.ProjectsStarted, 1, 300, 4),
            new Quest("earn_5k", "First profits", "Earn $5,000 in total.", c => c.Stats.TotalEarned, 5000, 500, 5, 1),
            new Quest("project_release", "Launch day", "Release your first project.", c => c.Stats.ProjectsReleased, 1, 600, 8, 1),
            new Quest("upgrade_1", "New version", "Upgrade a released project in My projects.", c => c.Stats.Upgrades, 1, 600, 6, 1),
            new Quest("promotion", "Career ladder", "Get an employee promoted to the next grade.", c => c.Stats.Promotions, 1, 400, 6),
            new Quest("vip_1", "Star client", "Finish an order for a VIP client.", c => c.Stats.VipOrdersDone, 1, 500, 6, 1),
            new Quest("rush_1", "Just in time", "Finish an urgent order before the deadline.", c => c.Stats.RushOnTime, 1, 500, 6, 1),
            new Quest("repair", "Firefighters", "Repair a broken project.", c => c.Stats.Repairs, 1, 400, 3),
            new Quest("outsource", "Hired guns", "Finish an outsourcing order.", c => c.Stats.OutsourcingDone, 1, 500, 6),
            new Quest("stock_1", "Small investor", "Buy or sell shares on the stock market.", c => c.Stats.StockTrades, 1, 200, 2),
            new Quest("stock_1k", "Lucky trader", "Earn $1,000 of profit on the stock market.", c => c.Stats.StockProfit, 1000, 500, 5, 1),
            new Quest("rooms_2", "Expansion", "Attach a second room to your office.", Rooms, 2, 800, 8, 1),
            new Quest("team_6", "Growing studio", "Have 6 employees.", Staff, 6, 800, 8, 1),
            new Quest("hard_1", "Serious business", "Finish an order of difficulty 3 or higher.", c => c.Stats.HardOrdersDone, 1, 800, 8, 1),
            new Quest("decor_10", "Dream office", "Place 10 items that are not desks or chairs.", Decor, 10, 800, 8, 1),
            new Quest("level_5", "Respected", "Reach company level 5.", Level, 5, 1000, 0, 1),
            new Quest("all_roles", "Full stack studio", "Have every specialty in the team: frontend, backend, design, QA, DevOps, game dev, SEO and management.", Specialties, 8, 2000, 15, 2),
            new Quest("orders_20", "Busy studio", "Finish 20 orders.", c => c.Stats.OrdersCompleted, 20, 1500, 15, 2),
            new Quest("projects_3", "Product company", "Release 3 projects.", c => c.Stats.ProjectsReleased, 3, 2000, 20, 2),
            new Quest("senior", "Seasoned pro", "Have a Senior or Lead in the team.", c => TopGrade(c) >= EmployeeLevel.Senior ? 1 : 0, 1, 1500, 15, 2),
            new Quest("earn_50k", "Big money", "Earn $50,000 in total.", c => c.Stats.TotalEarned, 50000, 3000, 20, 2),
            new Quest("rooms_3", "Office complex", "Have 3 rooms in your office.", Rooms, 3, 2500, 20, 2),
            new Quest("team_10", "Real company", "Have 10 employees.", Staff, 10, 3000, 25, 3),
            new Quest("vip_5", "Premium studio", "Finish 5 orders for VIP clients.", c => c.Stats.VipOrdersDone, 5, 3000, 25, 2),
            new Quest("rush_5", "Deadline masters", "Finish 5 urgent orders before the deadline.", c => c.Stats.RushOnTime, 5, 3000, 25, 2),
            new Quest("hard_10", "Heavy lifting", "Finish 10 orders of difficulty 3 or higher.", c => c.Stats.HardOrdersDone, 10, 5000, 35, 3),
            new Quest("lead", "Tech lead", "Have a Lead in the team.", c => TopGrade(c) >= EmployeeLevel.Lead ? 1 : 0, 1, 5000, 35, 4),
            new Quest("live_5", "Portfolio", "Have 5 live projects at the same time.", c => c.Projects.Count(project => project.Status == ProjectStatus.Released), 5, 6000, 40, 4),
            new Quest("level_10", "Famous studio", "Reach company level 10.", Level, 10, 8000, 0, 4),
            new Quest("orders_50", "Order machine", "Finish 50 orders.", c => c.Stats.OrdersCompleted, 50, 8000, 50, 4),
            new Quest("team_15", "Big team", "Have 15 employees.", Staff, 15, 8000, 50, 4),
            new Quest("stock_10k", "Wolf of Pocket Street", "Earn $10,000 of profit on the stock market.", c => c.Stats.StockProfit, 10000, 3000, 20, 4),
            new Quest("collect_1", "Treasure hunter", "Buy your first valuable item in Shop > Collection.", c => c.CollectionCount, 1, 1000, 10, 2),
            new Quest("collect_5", "Collector", "Own 5 valuable items.", c => c.CollectionCount, 5, 10000, 40, 7),
            new Quest("earn_250k", "Tycoon", "Earn $250,000 in total.", c => c.Stats.TotalEarned, 250000, 15000, 70, 7),
            new Quest("projects_10", "Product empire", "Release 10 projects.", c => c.Stats.ProjectsReleased, 10, 20000, 90, 9),
            new Quest("os", "Own operating system", "Release the Operating system project.", c => c.Projects.Any(project => project.Type == ProjectType.OperatingSystem && project.Status != ProjectStatus.Available && project.Status != ProjectStatus.InDevelopment) ? 1 : 0, 1, 30000, 120, 18),
            new Quest("collect_all", "Living legend", "Own all 20 valuable items.", c => c.CollectionCount, 20, 100000, 200, 70),
            new Quest("earn_1m", "Millionaire", "Earn $1,000,000 in total.", c => c.Stats.TotalEarned, 1000000, 50000, 150, 18)
        };

        private static long Staff(Company company)
        {
            return company.Employees.Count(employee => !employee.IsSuper);
        }

        private static long Decor(Company company)
        {
            return company.Office.Placed.Sum(room => room.Layout.Items.Count(placed => !placed.Item.IsDesk && !placed.Item.IsSeat));
        }

        private static long Specialties(Company company)
        {
            return company.Employees.Where(employee => !employee.IsSuper).Select(employee => employee.Specialty).Distinct().Count();
        }

        private static long Rooms(Company company)
        {
            return company.Office.Placed.Count();
        }

        private static long Level(Company company)
        {
            return CompanyLevel.Level(company.ReputationPoints);
        }

        private static EmployeeLevel TopGrade(Company company)
        {
            return company.Employees.Where(employee => !employee.IsSuper).Select(employee => employee.Level).DefaultIfEmpty(EmployeeLevel.Intern).Max();
        }
    }
}
