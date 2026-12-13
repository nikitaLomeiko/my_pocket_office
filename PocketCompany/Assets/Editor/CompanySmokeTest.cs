using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Core.Calendar;
using PocketCompany.Economy;
using UnityEditor;
using UnityEngine;

namespace PocketCompany.EditorTools
{
    public static class CompanySmokeTest
    {
        [MenuItem("PocketCompany/Run Company Smoke Test")]
        public static void Run()
        {
            var company = NewCompany(42);
            Expect("start dollars", company.Wallet.GetBalance(CurrencyType.Dollars) == Company.StartingDollars);

            var junior = company.Candidates.First(c => c.Level == EmployeeLevel.Junior);
            Expect("no hire without workplace", !company.TryHire(junior));

            var start = SetUpWorkstation(company);
            Expect("one workstation", company.Office.Workstations().Count == 1);
            Expect("hire junior", company.TryHire(junior));
            Expect("junior in team", company.Employees.Contains(junior));
            Expect("junior seated", junior.Workstation != null);
            Expect("hire cost paid", company.Wallet.GetBalance(CurrencyType.Dollars) == start - junior.HireCost);

            var second = company.Candidates.First(c => c.Level == EmployeeLevel.Junior);
            Expect("no second hire on one workplace", !company.TryHire(second));

            var light = company.AvailableOrders.First(o => o.Difficulty == 1 && o.Requirements[0].IsMetBy(junior));
            company.SyncTime(1, 10);
            Expect("accept light order", company.TryAccept(light));
            Expect("junior busy", junior.IsBusy);

            Expect("junior has a work speed", junior.Speed > 0f && light.TeamSpeed > 0f);

            var fatigueBefore = junior.FatigueValue;
            company.OnHourChanged(9);
            Expect("work makes junior tired", junior.FatigueValue > fatigueBefore || junior.FatigueValue >= Employee.MaxFatigue);
            Expect("work gives experience", junior.Experience > 0f || junior.Level > EmployeeLevel.Junior);

            for (var hour = 0; hour < 48; hour++)
            {
                company.OnHourChanged(hour);
            }

            Expect("light order finished", light.IsCompleted);
            Expect("junior free after order", !junior.IsBusy);
            Expect("reward waits for the player", company.Wallet.GetBalance(CurrencyType.Dollars) == start - junior.HireCost);
            Expect("order result announced", company.TryTakeResult(out var result) && result.Title == light.Title && result.Reward == light.Reward && !result.IsProject);
            Expect("collect reward in parts", company.TryCollect(result, light.Reward / 2) && company.TryCollect(result, light.Reward - light.Reward / 2));
            result.MarkCollected();
            Expect("reward cannot be collected twice", !company.TryCollect(result, light.Reward));
            Expect("reward paid", company.Wallet.GetBalance(CurrencyType.Dollars) == start - junior.HireCost + light.Reward);
            Expect("reputation gained", company.ReputationPoints == light.ReputationReward);

            var before = company.Wallet.GetBalance(CurrencyType.Dollars);
            company.OnDayStarted(2);
            Expect("daily wage paid", company.Wallet.GetBalance(CurrencyType.Dollars) == before - junior.DailyWage);

            var bonusCost = company.BonusCost(BonusTier.Small);
            var tired = junior.FatigueValue;
            var money = company.Wallet.GetBalance(CurrencyType.Dollars);
            Expect("bonus costs one day of payroll", bonusCost == company.Payroll);
            Expect("pay small bonus", company.TryPayBonus(BonusTier.Small));
            Expect("bonus paid from dollars", company.Wallet.GetBalance(CurrencyType.Dollars) == money - bonusCost);
            Expect("bonus lowers fatigue", junior.FatigueValue == System.Math.Max(0f, tired - StaffRules.BonusRelief(BonusTier.Small)));

            var landing = company.Projects.First(p => p.Type == ProjectType.Landing);
            company.SyncTime(1, 10);
            Expect("start landing project", company.TryStartProject(landing));
            Expect("junior on project", junior.CurrentWork == landing);

            for (var day = 0; day < 8; day++)
            {
                for (var hour = 0; hour < 24; hour++)
                {
                    company.OnHourChanged(hour);
                }
            }

            company.TryPayBonus(BonusTier.Large);
            Expect("landing released", landing.Status == ProjectStatus.Released || landing.IsBroken);

            if (landing.IsBroken)
            {
                landing.FinishRepair();
            }

            Expect("project release announced", company.TryTakeResult(out var released) && released.IsProject && released.HourlyIncome == landing.HourlyIncome);
            Expect("junior free after project", !junior.IsBusy);

            var beforeIncome = company.Wallet.GetBalance(CurrencyType.Dollars);
            company.OnHourChanged(2);
            while (company.TryTakeIncome(out _))
            {
            }

            company.OnHourChanged(2);
            Expect("hourly income waits for the coins", company.Wallet.GetBalance(CurrencyType.Dollars) == beforeIncome);
            Expect("hourly income queued", company.TryTakeIncome(out var income) && income.Reward == landing.HourlyIncome);
            Expect("hourly income collected", company.TryCollect(income, income.Reward) && company.Wallet.GetBalance(CurrencyType.Dollars) == beforeIncome + landing.HourlyIncome);
            income.MarkCollected();

            landing.Break();
            var brokenIncome = company.Wallet.GetBalance(CurrencyType.Dollars);
            company.OnHourChanged(3);
            Expect("broken project earns nothing", company.Wallet.GetBalance(CurrencyType.Dollars) == brokenIncome && !company.TryTakeIncome(out _));
            company.SyncTime(1, 10);
            Expect("start repair with the same specialists", company.CanRepair(landing) && company.TryStartRepair(landing) && junior.CurrentWork == landing.Repair);

            for (var day = 0; day < 3 && landing.IsBroken; day++)
            {
                for (var hour = 0; hour < 24; hour++)
                {
                    company.OnHourChanged(hour);
                }
            }

            Expect("repair brings the project back", landing.Status == ProjectStatus.Released && landing.Repair == null && !junior.IsBusy);

            var gold = company.Wallet.GetBalance(CurrencyType.GoldCoins);
            var locked = company.Projects.First(p => p.RequiredReputation > company.ReputationPoints);
            company.SyncTime(1, 10);
            Expect("locked project cannot start", !company.TryStartProject(locked));

            RunOnboardingChecks();
            RunQuestChecks();
            RunEventChecks();
            RunGoldItemChecks();
            RunOutsourcingChecks();
            RunSaveChecks();
            RunEconomyChecks();
            RunFeatureChecks();
            RunMarketChecks();
            RunDebtChecks();
            RunCollectionChecks();
            RunLotteryChecks();
            RunAdChecks();
            RunDailyChecks();
            RunScheduleChecks();
            RunLevelUpChecks();
            RunStarterOfficeChecks();
            RunStaffRuleChecks();
            RunOfficeLayoutChecks();
            RunRoomPlacementChecks();
            RunWallChecks();

            Debug.Log($"Smoke test finished. Gold untouched: {company.Wallet.GetBalance(CurrencyType.GoldCoins) == gold}");
        }

        private static void RunLevelUpChecks()
        {
            var company = NewCompany(21);
            company.Office.GrantWorkstations(1);
            company.AddTestOrders(400);

            var solo = company.AvailableOrders.First(o => o.Requirements.Length == 1).Requirements[0];
            var junior = company.Candidates
                .Where(c => c.Specialty == solo.Specialty && c.Level >= solo.MinLevel)
                .OrderBy(c => c.Level)
                .First();
            company.Wallet.Add(CurrencyType.Dollars, junior.HireCost);
            Expect("hire worker for level up", company.TryHire(junior));

            while (company.TryTakeResult(out _))
            {
            }

            for (var round = 0; round < 12 && CompanyLevel.Level(company.ReputationPoints) < 2; round++)
            {
                var order = company.AvailableOrders.FirstOrDefault(o => o.Requirements.Length == 1 && o.Requirements[0].IsMetBy(junior));

                company.SyncTime(1, 10);
                if (order == null || !company.TryAccept(order))
                {
                    break;
                }

                for (var i = 0; i < 400 && !order.IsCompleted; i++)
                {
                    company.Wallet.Add(CurrencyType.GoldCoins, 1);
                    company.TrySpeedUp(order);
                }

                junior.AddFatigue(-100f);
            }

            Expect("company reached level 2", CompanyLevel.Level(company.ReputationPoints) >= 2);

            var levels = 0;
            WorkResult level = null;

            while (company.TryTakeResult(out var result))
            {
                if (result.Kind == ResultKind.LevelUp)
                {
                    levels++;
                    level = result;
                }
            }

            var expected = CompanyLevel.Level(company.ReputationPoints) - 1;
            Expect("one popup per new level", levels == expected);

            if (level != null)
            {
                var before = company.Wallet.GetBalance(CurrencyType.GoldCoins);
                Expect("level gives money and gold", level.Reward > 0 && level.Gold >= 1);
                Expect("collect level gold", company.TryCollectGold(level, level.Gold) && company.Wallet.GetBalance(CurrencyType.GoldCoins) == before + level.Gold);
            }
        }

        private static void RunScheduleChecks()
        {
            var company = NewCompany(31);

            company.SyncTime(1, 10);
            Expect("office open on a weekday morning", company.IsOfficeOpen);
            company.SyncTime(3, 10);
            Expect("office open on saturday by default", company.IsOfficeOpen);
            company.Schedule.TrySetDay(System.DayOfWeek.Saturday, false);
            company.Schedule.TrySetDay(System.DayOfWeek.Sunday, false);
            Expect("office closed on a chosen day off", !company.IsOfficeOpen);
            Expect("opens on monday at nine", company.HoursUntilOpen() == 47);
            Expect("skip costs one gold per three hours", company.SkipCost(47) == 16 && company.SkipCost(1) == 1);
            Expect("days off lower fatigue", company.Schedule.FatigueFactor < 1f);
            Expect("default week has normal fatigue", Mathf.Approximately(new WorkSchedule(9, 18).FatigueFactor, 1f));

            company.Schedule.Set(8, 20);

            foreach (System.DayOfWeek day in System.Enum.GetValues(typeof(System.DayOfWeek)))
            {
                company.Schedule.TrySetDay(day, true);
            }

            Expect("12 hours a day tires people faster", company.Schedule.FatigueFactor > 1.3f);
            Expect("strict style speeds up and tires more", CompanyPolicies.StyleSpeed(WorkStyle.Strict) > 1f && CompanyPolicies.StyleFatigue(WorkStyle.Strict) > 1f);
            Expect("cannot remove the last work day", RemoveAllDays(company.Schedule) == 1);
            Expect("rename company", company.Owner.TryRename("  Pixel Forge  ") && company.Owner.CompanyName == "Pixel Forge");
            Expect("empty name rejected", !company.Owner.TryRename("   "));

            var rested = NewCompany(33);
            rested.Office.GrantWorkstations(1);
            var worker = rested.Candidates.First();
            rested.TryHire(worker);
            worker.AddFatigue(50f);
            rested.Schedule.TrySetDay(System.DayOfWeek.Sunday, false);
            var before = worker.FatigueValue;
            rested.OnDayStarted(5);
            Expect("day off restores fatigue", Mathf.Approximately(worker.FatigueValue, before - Company.RestPerDayOff));
        }

        private static int RemoveAllDays(WorkSchedule schedule)
        {
            foreach (System.DayOfWeek day in System.Enum.GetValues(typeof(System.DayOfWeek)))
            {
                schedule.TrySetDay(day, false);
            }

            return schedule.WorkDays;
        }

        private static void RunStarterOfficeChecks()
        {
            var company = NewCompany(23);
            Expect("nothing to burn out without staff", !company.TestBurnOut());
            Expect("nothing to break without live projects", !company.TestBreakProject());
            Expect("six starter workstations built", company.Office.GrantWorkstations(6) == 6 && company.WorkstationCount == 6);
            Expect("starter desks are owned, not stored", company.Office.StoredCountOf(FurnitureCatalog.All.First(item => item.Id == FurnitureCatalog.StarterDeskId)) == 0);

            company.Office.GrantWorkstations(1);
            var worker = company.Candidates.First(c => c.Level == EmployeeLevel.Intern);
            company.TryHire(worker);
            var wage = worker.DailyWage;
            Expect("test promotion raises the grade", company.TestPromote() && worker.Level == EmployeeLevel.Junior && worker.DailyWage > wage);
            Expect("experience bar starts again from zero", worker.Experience == 0f);
            Expect("promotion popup announced", company.TryTakeResult(out var promotion) && promotion.Kind == ResultKind.Promotion && promotion.Salary == worker.DailyWage);
            Expect("test burn out removes the employee", company.TestBurnOut() && !company.Employees.Contains(worker));
            Expect("quit popup announced", company.TryTakeResult(out var quit) && quit.Kind == ResultKind.Quit && quit.Title == worker.Name && quit.AvatarName == worker.AvatarName);
        }

        private static void RunStaffRuleChecks()
        {
            var company = NewCompany(5);
            var pool = company.Candidates;
            var intern = pool.First(c => c.Level == EmployeeLevel.Intern);
            var senior = pool.First(c => c.Level == EmployeeLevel.Senior);

            Expect("senior is faster than intern", senior.Skill > intern.Skill);

            var calm = pool.FirstOrDefault(c => c.Trait == CharacterTrait.Calm);
            var grumpy = pool.FirstOrDefault(c => c.Trait == CharacterTrait.Grumpy && calm != null && c.Age == calm.Age);
            var order = OrderCatalog.CreateStarter(new System.Random(1));

            if (calm != null && grumpy != null)
            {
                Expect("grumpy gets tired faster than calm", StaffRules.FatiguePerHour(grumpy, order, 0) > StaffRules.FatiguePerHour(calm, order, 0));
            }

            var room = company.Office.Hub;
            var reliefBefore = StaffRules.Relief(room);
            var sofa = FurnitureCatalog.All.First(item => item.Id == "sofa");
            company.Office.TryBuy(sofa, company.Wallet);
            company.Office.TryPlaceFromStorage(sofa);
            Expect("sofa slows fatigue in its room", StaffRules.Relief(room) > reliefBefore);
            Expect("relief has a cap", StaffRules.Relief(room) < 0.6f);
            Expect("big bonus relieves more than small", StaffRules.BonusRelief(BonusTier.Large) > StaffRules.BonusRelief(BonusTier.Small));
        }

        private static long SetUpWorkstation(Company company)
        {
            var office = company.Office;
            var desk = FurnitureCatalog.All.First(item => item.Id == "desk_laptop");
            var chair = FurnitureCatalog.All.First(item => item.Id == FurnitureCatalog.ChairId);

            office.TryBuy(desk, company.Wallet);
            office.TryBuy(chair, company.Wallet);

            var placedDesk = office.TryPlaceFromStorage(desk);
            Expect("desk placed for workstation", placedDesk != null && office.ActiveLayout.TryMove(placedDesk, 0, 0));

            var placedChair = office.TryPlaceFromStorage(chair);
            Expect("chair placed next to desk", placedChair != null && office.ActiveLayout.TryMove(placedChair, 1, 2));

            return company.Wallet.GetBalance(CurrencyType.Dollars);
        }

        private static void RunOfficeLayoutChecks()
        {
            var company = NewCompany(7);
            var office = company.Office;
            var desk = FurnitureCatalog.All.First(item => item.Id == "desk_computer");
            var chair = FurnitureCatalog.All.First(item => item.Id == "office_chair");
            var layout = office.ActiveLayout;

            Expect("buy desk", office.TryBuy(desk, company.Wallet));
            Expect("desk in storage", office.StoredCountOf(desk) == 1);
            Expect("cannot place unbought chair", office.TryPlaceFromStorage(chair) == null);

            var placed = office.TryPlaceFromStorage(desk);
            Expect("desk placed", placed != null && office.StoredCountOf(desk) == 0);
            Expect("desk is four cells long", placed != null && placed.CellsA == 4 && placed.CellsB == 2);

            Expect("move desk to corner", layout.TryMove(placed, 0, 0));
            Expect("desk outside room rejected", !layout.TryMove(placed, layout.CellCount - 3, 0));
            Expect("desk at far wall accepted", layout.TryMove(placed, layout.CellCount - 4, 0) && layout.TryMove(placed, 0, 0));
            Expect("negative cell rejected", !layout.TryMove(placed, -1, 0));

            Expect("buy chair", office.TryBuy(chair, company.Wallet));
            var seat = office.TryPlaceFromStorage(chair);
            Expect("chair placed", seat != null);
            Expect("chair cannot overlap desk", !layout.TryMove(seat, 1, 0));
            Expect("chair centered in front of desk", layout.TryMove(seat, 1, 2));

            Expect("rotate desk only to free sides", layout.TryRotate(placed) && placed.Facing == 2 && placed.CellsA == 4);
            Expect("store chair", office.TryStore(seat) && office.StoredCountOf(chair) == 1);
            Expect("rotate desk sideways after chair stored", layout.TryRotate(placed) && placed.Facing == 3 && placed.CellsA == 2 && placed.CellsB == 4);
            Expect("rotate desk full circle", layout.TryRotate(placed) && placed.Facing == 0 && placed.CellsA == 4);
        }

        private static void RunRoomPlacementChecks()
        {
            var company = NewCompany(11);
            var office = company.Office;
            var room = RoomCatalog.All.First(item => item.Id == RoomCatalog.StartingRoomId);
            var desk = FurnitureCatalog.All.First(item => item.Id == "desk_laptop");
            var grey = WallCatalog.Find("window_grey");

            company.Wallet.Add(CurrencyType.Dollars, 50000);

            Expect("only one kind of room", RoomCatalog.All.Count == 1);
            Expect("hub is placed and active", office.Hub.IsPlaced && office.ActiveInstance == office.Hub);

            var roomA = office.TryBuy(room, company.Wallet);
            var roomB = office.TryBuy(room, company.Wallet);
            Expect("buy the same room twice", roomA != null && roomB != null && roomA != roomB);
            Expect("two rooms in storage", office.StoredCountOf(room) == 2);
            Expect("each room has its own window and door", roomA.Layout.WallItems.Count == 2 && roomB.Layout.WallItems.Count == 2);

            Expect("room cannot float away from others", !office.TryPlace(roomA, 2, 0));
            Expect("attach first room east of hub", office.TryPlace(roomA, 1, 0));
            Expect("attach second room east of first", office.TryPlace(roomB, 2, 0));
            Expect("occupied spot rejected", !office.TryPlace(office.TryBuy(room, company.Wallet), 1, 0));

            var roomC = office.FirstStored(room);
            Expect("attach third room south of first", office.TryPlace(roomC, 1, 1));
            Expect("rooms sit on a grid without overlap", office.Placed.Select(item => (item.GridA, item.GridB)).Distinct().Count() == office.Placed.Count());
            Expect("neighbour touches through one wall", roomB.OriginA - roomA.OriginA == roomA.Extent + Office.WallThickness);

            Expect("hub cannot be stored", !office.TryTakeDown(office.Hub));
            Expect("middle room cannot be stored", !office.CanTakeDown(roomA));
            Expect("edge room moves next to hub", office.TryMove(roomB, 0, 1));

            Expect("switch to second room", office.TrySetActive(roomB) && office.ActiveInstance == roomB);
            Expect("buy desk", office.TryBuy(desk, company.Wallet));
            Expect("desk goes to the active room", office.TryPlaceFromStorage(desk) != null && roomB.Layout.Items.Count == 1);

            var storedGrey = office.StoredCountOf(grey);
            Expect("store second room", office.TryTakeDown(roomB));
            Expect("its desk went back to storage", office.StoredCountOf(desk) == 1);
            Expect("its window went back to storage", office.StoredCountOf(grey) == storedGrey + 1);
            Expect("active room falls back to hub", office.ActiveInstance == office.Hub);

            RunFinishChecks(company, roomA);
        }

        private static void RunFinishChecks(Company company, RoomInstance room)
        {
            var office = company.Office;
            var oak = RoomFinishCatalog.Floors.First(finish => finish.Id == "oak");
            var mint = RoomFinishCatalog.Wallpapers.First(finish => finish.Id == "mint");
            var money = company.Wallet.GetBalance(CurrencyType.Dollars);

            Expect("new rooms start as a garage", room.Wallpaper == RoomFinishCatalog.DefaultWallpaper && room.Floor == RoomFinishCatalog.DefaultFloor);
            Expect("default finishes are free and owned", office.Owns(RoomFinishCatalog.DefaultWallpaper) && office.Owns(RoomFinishCatalog.DefaultFloor));
            Expect("cannot apply a finish that is not bought", !office.Owns(oak) && !office.TryApply(room, oak));
            Expect("buy oak floor", office.TryBuy(oak, company.Wallet) && company.Wallet.GetBalance(CurrencyType.Dollars) == money - oak.Price);
            Expect("cannot buy the same finish twice", !office.TryBuy(oak, company.Wallet));
            Expect("apply oak floor", office.TryApply(room, oak) && room.Floor == oak && room.Wallpaper == RoomFinishCatalog.DefaultWallpaper);
            Expect("bought floor works in another room for free", office.TryApply(office.Hub, oak) && office.Hub.Floor == oak);
            Expect("buy and apply mint walls", office.TryBuy(mint, company.Wallet) && office.TryApply(room, mint) && room.Wallpaper == mint);
            Expect("garage look can come back for free", office.TryApply(room, RoomFinishCatalog.DefaultWallpaper));
        }

        private static void RunWallChecks()
        {
            var company = NewCompany(13);
            var office = company.Office;
            var grey = WallCatalog.Find("window_grey");
            var panoramic = WallCatalog.Find("window_panoramic");
            var dark = WallCatalog.Find("window_dark");
            var roomLayout = office.Hub.Layout;

            company.Wallet.Add(CurrencyType.Dollars, 20000);

            Expect("game starts in the garage room", office.Hub.Room.Id == "garage" && roomLayout.WallItems.Count == 2);
            Expect("default window is owned, not stored", office.CountOf(grey) == 1 && office.StoredCountOf(grey) == 0);
            Expect("buy panoramic window", office.TryBuy(panoramic, company.Wallet) && office.StoredCountOf(panoramic) == 1);
            Expect("panoramic window does not fit busy walls", office.TryPlaceFromStorage(panoramic) == null && office.StoredCountOf(panoramic) == 1);
            Expect("buy dark window", office.TryBuy(dark, company.Wallet));

            var small = office.TryPlaceFromStorage(dark);
            Expect("dark window placed", small != null && office.StoredCountOf(dark) == 0);
            Expect("window cannot overlap another", !roomLayout.TryMove(small, WallSide.Back, 4));
            Expect("window cannot leave the wall", !roomLayout.TryMove(small, WallSide.Left, roomLayout.CellCount - 2));
            Expect("window moves along the left wall", roomLayout.TryMove(small, WallSide.Left, 0));

            var door = roomLayout.WallItems.First(item => item.Item.Id == "door_metal");
            Expect("store the door", office.TryStore(door) && office.StoredCountOf(door.Item) == 1);
            Expect("door goes back to a wall", office.TryPlaceFromStorage(door.Item) != null);
        }

        private static Company NewCompany(int seed)
        {
            var company = new Company(new WorkSchedule(9, 18), seed);
            company.TestRevealAllCandidates();
            company.EventsEnabled = false;
            company.SyncTime(1, 10);
            return company;
        }

        private static void RunOnboardingChecks()
        {
            var company = NewCompany(101);
            Expect("old saves and tests skip onboarding", !company.IsOnboarding);

            company.BeginOnboarding();
            Expect("new game starts with the intro", company.Onboarding == OnboardingStage.Intro);
            company.FinishIntro();
            Expect("names come after the intro", company.Onboarding == OnboardingStage.Names);
            Expect("empty names rejected", !company.TrySetNames("  ", "Studio") && company.Onboarding == OnboardingStage.Names);
            Expect("names start the tutorial", company.TrySetNames("Kate", "Garage Labs") && company.Onboarding == OnboardingStage.Tutorial && company.Owner.Name == "Kate" && company.Owner.CompanyName == "Garage Labs");

            company.GrantTutorialKit();
            var desk = FurnitureCatalog.All.First(item => item.Id == FurnitureCatalog.StarterDeskId);
            Expect("tutorial gives a desk and a chair", company.Office.StoredCountOf(desk) == 1);

            company.Office.GrantWorkstations(1);
            var worker = company.Candidates.First();
            company.TryHire(worker);
            company.AddTutorialOrder(worker);
            var first = company.AvailableOrders[0];
            company.SyncTime(1, 20);
            Expect("no work can start after hours", !company.TryAccept(first) && !company.CanRepair(company.Projects[0]));
            company.SyncTime(1, 10);
            Expect("tutorial order fits the new employee", first.Title == "First client" && company.TryAccept(first));

            company.AdvanceTutorial();
            company.AdvanceTutorial();
            company.Owner.ChangeAvatar("avatar_02_senior_flannel");
            var loaded = new Company(new WorkSchedule(9, 18), 3);
            loaded.Restore(company.ToSave());
            Expect("tutorial progress survives a save", loaded.Onboarding == OnboardingStage.Tutorial && loaded.TutorialStep == 2 && loaded.Owner.Name == "Kate" && loaded.Owner.AvatarName == "avatar_02_senior_flannel");

            company.FinishOnboarding();
            company.AnnounceTutorialDone();
            Expect("tutorial can be finished", !company.IsOnboarding);
            Expect("tutorial ends with a reward popup", company.TryTakeResult(out var reward) && reward.Kind == ResultKind.Tutorial && reward.Reward == Company.TutorialRewardMoney && reward.Gold == Company.TutorialRewardGold);
        }

        private static void RunQuestChecks()
        {
            var company = NewCompany(91);
            var first = PocketCompany.Business.Quests.QuestCatalog.All[0];

            Expect("many tasks from easy to hard", PocketCompany.Business.Quests.QuestCatalog.All.Count >= 30 && first.Id == "first_desk");
            Expect("task not done at start", !company.CanClaim(first) && company.ClaimableQuestCount == 0);

            company.Office.GrantWorkstations(1);
            Expect("first desk completes the first task", company.CanClaim(first) && company.ClaimableQuestCount >= 1);

            var reputation = company.ReputationPoints;
            Expect("claim gives money to collect and XP", company.TryClaimQuest(first, out var payout) && payout != null && payout.Reward == first.Money && company.ReputationPoints == reputation + first.Experience);
            Expect("task cannot be claimed twice", !company.TryClaimQuest(first, out _) && company.IsClaimed(first));
            Expect("collected task money counts as earnings", company.TryCollect(payout, payout.Reward) && company.Stats.TotalEarned == first.Money);

            var hire = company.Candidates.First();
            company.TryHire(hire);
            var loaded = new Company(new WorkSchedule(9, 18), 2);
            loaded.Restore(company.ToSave());
            Expect("claimed tasks and stats survive a save", loaded.IsClaimed(first) && loaded.Stats.TotalEarned == first.Money && loaded.CanClaim(PocketCompany.Business.Quests.QuestCatalog.All[1]));
        }

        private static void RunEventChecks()
        {
            var company = NewCompany(81);
            company.Office.GrantWorkstations(3);
            var workers = company.Candidates.Where(c => c.Level <= EmployeeLevel.Junior).Take(3).ToList();
            workers.ForEach(worker => company.TryHire(worker));

            var events = 0;

            for (var i = 0; i < 40; i++)
            {
                if (company.TestRandomEvent())
                {
                    events++;
                }
            }

            var results = new List<WorkResult>();

            while (company.TryTakeResult(out var result))
            {
                results.Add(result);
            }

            Expect("office events happen", events > 0 && results.Any(result => result.Kind == ResultKind.Event));
            Expect("events have good and bad news", results.Any(result => result.IsGood) && results.Any(result => result.IsBad));
            Expect("events reach the inbox", company.Inbox.Messages.Count >= results.Count);

            var sick = workers.FirstOrDefault(worker => worker.IsSick);

            if (sick != null)
            {
                Expect("sick employee is away", sick.IsAway && !sick.IsBusy);

                for (var hour = 0; hour < 80; hour++)
                {
                    company.OnHourChanged(hour % 24);
                }

                Expect("sick employee recovers", !sick.IsSick);
            }

            var order = OrderCatalog.CreateStarter(new System.Random(3));
            order.AddBoost(1.5f, 2f);
            Expect("speed boost applies", Mathf.Approximately(order.BoostFactor, 1.5f));
            order.AddProgress(1000f);
            Expect("progress jump is clamped", Mathf.Approximately(order.Progress, order.EffortHours));
        }

        private static void RunGoldItemChecks()
        {
            var company = NewCompany(71);
            company.Wallet.Add(CurrencyType.GoldCoins, 500);
            company.Office.GrantWorkstations(1);
            var worker = company.Candidates.First(c => c.Level == EmployeeLevel.Junior);
            company.TryHire(worker);
            worker.AddFatigue(40f);

            Expect("energy drink resets fatigue", company.TryUseEnergy(worker) && worker.FatigueValue == 0f);
            Expect("elixir raises a grade", company.TryUseElixir(worker) && worker.Level == EmployeeLevel.Middle);
            Expect("time booster speeds the game", company.TryBuyBoost() && company.TimeMultiplier > 1f);
            company.ConsumeTime(GoldItems.BoostGameHours);
            Expect("time booster runs out", !company.IsBoosted && company.TimeMultiplier == 1f);

            Expect("summon super employee", company.TryBuySuper() && company.SuperEmployee != null && company.Employees.Contains(company.SuperEmployee));
            var hero = company.SuperEmployee;
            Expect("hero needs no desk and no salary", hero.Workstation == null && hero.DailyWage == 0 && !company.CanFire(hero));
            Expect("hero fits any job", company.AvailableOrders.All(order => order.Requirements.All(requirement => requirement.IsMetBy(hero))));
            Expect("hero works fast without fatigue", hero.Speed >= GoldItems.SuperSpeed && StaffRules.FatiguePerHour(hero, company.AvailableOrders[0], 0) == 0f);

            var saved = company.ToSave();
            var loaded = new Company(new WorkSchedule(9, 18), 3);
            loaded.Restore(saved);
            Expect("hero survives a save", loaded.SuperEmployee != null && Mathf.Approximately(loaded.SuperHoursLeft, company.SuperHoursLeft));
            Expect("hero time bar starts full", Mathf.Approximately(company.SuperTimeRatio, 1f) && company.SuperTimeCaption == "Time left 10:00");
            company.ConsumeTime(GoldItems.SuperGameHours / 2f);
            Expect("hero time bar drains", Mathf.Approximately(company.SuperTimeRatio, 0.5f));
            company.ConsumeTime(GoldItems.SuperGameHours);

            Expect("hero leaves when time is up", company.SuperEmployee == null && !company.Employees.Contains(hero));
        }

        private static void RunOutsourcingChecks()
        {
            var company = NewCompany(61);
            company.Office.GrantWorkstations(1);
            company.AddTestOrders(20);

            var order = company.AvailableOrders.First(o => o.IsOutsourcing && company.Candidates.Any(c => o.Requirements[0].IsMetBy(c)));
            var worker = company.Candidates.Where(c => order.Requirements[0].IsMetBy(c)).OrderBy(c => c.Level).First();
            company.Wallet.Add(CurrencyType.Dollars, worker.HireCost);
            company.TryHire(worker);
            worker.AddFatigue(50f - worker.FatigueValue);

            var money = company.Wallet.GetBalance(CurrencyType.Dollars);
            Expect("outsourcing lasts whole days", order.EffortHours % 24 == 0 && order.Requirements.Length == 1);
            company.SyncTime(1, 10);
            Expect("accept outsourcing", company.TryAccept(order) && worker.IsAway);

            for (var hour = 0; hour < order.EffortHours - 1; hour++)
            {
                company.OnHourChanged(hour % 24);
            }

            Expect("employee stays away until the end", worker.IsAway && !order.IsCompleted);
            company.OnHourChanged(23);
            Expect("employee returns when time is up", order.IsCompleted && !worker.IsAway && company.Employees.Contains(worker));
            Expect("employee comes back rested or tired", !Mathf.Approximately(worker.FatigueValue, 50f));
            Expect("outsourcing pays after the popup", company.TryTakeResult(out var result) && result.Reward == order.Reward && company.Wallet.GetBalance(CurrencyType.Dollars) == money);
        }

        private static void RunEconomyChecks()
        {
            var requirements = new[] { new StaffRequirement(Specialty.Frontend, EmployeeLevel.Intern) };
            var rush = new Order(OrderType.Development, "Rush job", "Fast.", 1, 100, 1000, requirements, OrderPerk.Rush, 2);
            var vip = new Order(OrderType.Development, "Vip job", "Fancy.", 2, 10, 1000, requirements, OrderPerk.Vip);

            Expect("vip order doubles reputation", vip.ReputationReward == 8);
            Expect("deadline waits for the start", !rush.TickDeadline() && rush.HoursTaken == 0);

            rush.Start(System.Array.Empty<Employee>());
            Expect("deadline counts work hours", !rush.TickDeadline() && !rush.TickDeadline() && rush.HoursLeft == 0);
            Expect("late order loses 40%", rush.TickDeadline() && rush.IsLate && rush.Reward == 600);
            Expect("penalty applies once", !rush.TickDeadline() && rush.Reward == 600);

            var company = NewCompany(61);
            var room = RoomCatalog.All[0];
            var firstPrice = company.Office.RoomPrice(room);
            company.Wallet.Add(CurrencyType.Dollars, 100000);
            company.Office.TryBuy(room, company.Wallet);
            Expect("each room costs more", company.Office.RoomPrice(room) > firstPrice);

            var rate = company.DollarsPerGold;
            company.TestLevelUp();
            Expect("gold is worth more at a higher level", company.DollarsPerGold > rate);

            var easy = new Company(new WorkSchedule(9, 18), 62);
            Expect("first orders are easy", easy.AvailableOrders.All(order => order.Difficulty == 1));
            Expect("first candidates are mostly young", easy.Candidates.Count(candidate => candidate.Level <= EmployeeLevel.Junior) >= Company.CandidatesPerDay / 2);

            var quest = PocketCompany.Business.Quests.QuestCatalog.All.First(item => item.Id == "first_done");
            var gold = company.Wallet.GetBalance(CurrencyType.GoldCoins);
            company.Stats.OrdersCompleted = 1;
            Expect("quest pays gold", company.TryClaimQuest(quest, out _) && company.Wallet.GetBalance(CurrencyType.GoldCoins) == gold + quest.Gold);

            var data = company.ToSave();
            data.availableOrders[0].perk = (int)OrderPerk.Rush;
            data.availableOrders[0].deadline = 9;
            data.availableOrders[0].hoursTaken = 4;
            var saved = new Company(new WorkSchedule(9, 18), 63);
            saved.Restore(data);
            var restored = saved.AvailableOrders[0];
            Expect("order perks survive a save", restored.Perk == OrderPerk.Rush && restored.DeadlineHours == 9 && restored.HoursLeft == 5);
            Expect("stats survive a save", saved.Stats.OrdersCompleted == 1);
        }

        private static void RunFeatureChecks()
        {
            var company = NewCompany(71);
            company.Office.GrantWorkstations(1);
            var desk = company.Office.Hub.Layout.Items.First(placed => placed.Item.IsDesk);
            var money = company.Wallet.GetBalance(CurrencyType.Dollars);
            Expect("sell furniture for half price", company.Office.TrySell(desk, company.Wallet)
                && company.Wallet.GetBalance(CurrencyType.Dollars) == money + Office.SellPrice(desk.Item.Price)
                && company.Office.CountOf(desk.Item) == 0
                && company.WorkstationCount == 0);

            var solo = Enumerable.Range(0, 400)
                .Select(i => OrderCatalog.CreateRandom(new System.Random(i), 0))
                .Where(order => !order.IsOutsourcing && order.Requirements.Length == 1)
                .ToList();
            Expect("no random manager-only orders", solo.All(order => order.Requirements[0].Specialty != Specialty.Manager || order.Title == "Agile coaching" || order.Title == "Project rescue plan"));

            var studio = NewCompany(72);
            studio.Office.GrantWorkstations(6);
            studio.Wallet.Add(CurrencyType.Dollars, 100000);
            var project = studio.Projects.First(item => item.RequiredReputation == 0 && item.Requirements.Length == 1);
            studio.TestRevealAllCandidates();
            var maker = studio.Candidates.First(candidate => project.Requirements[0].IsMetBy(candidate));

            studio.TryHire(maker);
            Expect("estimate uses real staff", studio.EstimateHours(project) == (int)System.Math.Ceiling(project.EffortHours / maker.Speed));
            studio.TryStartProject(project);

            for (var hour = 0; hour < 400 && project.Status != ProjectStatus.Released; hour++)
            {
                studio.SyncTime(1, 10);
                studio.OnHourChanged(10);
            }

            var income = project.CurrentIncome;
            Expect("released project can be upgraded", project.CanBeUpgraded && studio.TryStartUpgrade(project));

            for (var hour = 0; hour < 400 && project.Upgrade != null; hour++)
            {
                studio.SyncTime(1, 10);
                studio.OnHourChanged(10);
            }

            Expect("upgrade raises income by half", project.UpgradeLevel == 1 && project.CurrentIncome == (long)System.Math.Round(project.HourlyIncome * 1.5f) && project.CurrentIncome > income);

            var saved = new Company(new WorkSchedule(9, 18), 73);
            saved.Restore(studio.ToSave());
            Expect("upgrade level survives a save", saved.Projects.First(item => item.Type == project.Type).UpgradeLevel == 1);

            var team = NewCompany(75);
            team.Office.GrantWorkstations(3);
            team.TestRevealAllCandidates();
            var first = team.Candidates.First(candidate => candidate.Specialty == Specialty.Designer && candidate.Level == EmployeeLevel.Junior);
            var job = new Order(OrderType.Development, "Design job", "Draw.", 2, 50, 500, new[] { new StaffRequirement(Specialty.Designer, EmployeeLevel.Junior) });
            team.TryHire(first);
            first.CurrentWork?.Drop(first);
            team.AddCustomOrder(job);
            team.TryAccept(job);
            first.FallSick(48f, "a broken arm");
            var second = team.Candidates.First(candidate => candidate.Specialty == Specialty.Designer && candidate.Level >= EmployeeLevel.Junior);
            team.TryHire(second);
            Expect("new hire joins a paused order at once", job.Staff.Contains(second) && !job.IsWaitingForStaff);

            var old = studio.ToSave();
            old.scheduleVersion = 0;
            old.workDays = new List<int> { 1, 2, 3, 4, 5 };
            var migrated = new Company(new WorkSchedule(9, 18), 74);
            migrated.Restore(old);
            Expect("old saves get a week without days off", migrated.Schedule.WorkDays == 7);
        }

        private static void RunMarketChecks()
        {
            var company = NewCompany(81);
            var market = company.Market;
            Expect("fifty companies on the market", market.Stocks.Count == 50 && market.Stocks.All(stock => stock.History.Count == PocketCompany.Business.Market.Stock.HistoryLength));

            var stock = market.Stocks.OrderBy(item => item.Price).First();
            var money = company.Wallet.GetBalance(CurrencyType.Dollars);
            var cost = PocketCompany.Business.Market.StockMarket.BuyCost(stock, 10);
            Expect("buy shares with a fee", company.TryBuyStock(stock, 10) && stock.Shares == 10 && company.Wallet.GetBalance(CurrencyType.Dollars) == money - cost && cost > stock.Price * 10);
            var income = PocketCompany.Business.Market.StockMarket.SellIncome(stock, 10);
            Expect("instant resale loses the fee", company.TrySellStock(stock, 10) && stock.Shares == 0 && income < cost && company.Stats.StockProfit == income - cost);

            company.Wallet.Add(CurrencyType.Dollars, 1000000);
            var max = company.MaxStockToBuy(stock);
            Expect("investment limit follows the level", company.TryBuyStock(stock, max) && market.Invested <= company.StockCap && company.MaxStockToBuy(stock) == 0);
            Expect("cannot buy over the limit", !company.TryBuyStock(stock, 1));

            var saved = new Company(new WorkSchedule(9, 18), 82);
            saved.Restore(company.ToSave());
            var restored = saved.Market.Stocks.First(item => item.Listing.Ticker == stock.Listing.Ticker);
            Expect("shares survive a save", restored.Shares == stock.Shares && restored.Cost == stock.Cost && System.Math.Abs(restored.Price - stock.Price) < 0.001f);

            company.TickMarket(36000f);
            Expect("prices stay sane after ten hours", market.Stocks.All(item => item.Price > item.Listing.BasePrice * 0.05f && item.Price < item.Listing.BasePrice * 20f));
        }

        private static void RunDebtChecks()
        {
            var company = NewCompany(91);
            company.Office.GrantWorkstations(3);
            company.TestRevealAllCandidates();
            company.TryHire(company.Candidates.First());
            company.TryHire(company.Candidates.First());
            company.Wallet.ForceSpend(CurrencyType.Dollars, company.Wallet.GetBalance(CurrencyType.Dollars));
            company.OnDayStarted(2);
            Expect("salaries push money below zero", company.Wallet.GetBalance(CurrencyType.Dollars) == -company.Payroll && company.Debt == company.Payroll);
            Expect("small debt is not bankruptcy", !company.IsBankrupt);
            Expect("cannot spend with a debt", !company.Wallet.TrySpend(CurrencyType.Dollars, 1));

            company.Wallet.ForceSpend(CurrencyType.Dollars, company.DebtLimit);
            Expect("big debt means bankruptcy", company.IsBankrupt);

            company.Wallet.Add(CurrencyType.GoldCoins, 100000);
            Expect("gold clears the debt", company.TryClearDebtWithGold() && company.Debt == 0 && !company.IsBankrupt);

            var saved = new Company(new WorkSchedule(9, 18), 92);
            company.Wallet.ForceSpend(CurrencyType.Dollars, company.Wallet.GetBalance(CurrencyType.Dollars) + 500);
            saved.Restore(company.ToSave());
            Expect("debt survives a save", saved.Debt == 500);
        }

        private static void RunCollectionChecks()
        {
            var company = NewCompany(95);
            var items = PocketCompany.Business.Collection.CollectibleCatalog.All;
            var item = items[0];
            Expect("twenty valuable items", items.Count == 20 && items.Select(entry => entry.Id).Distinct().Count() == 20);
            Expect("valuables grow in price", items.Zip(items.Skip(1), (a, b) => a.Price < b.Price).All(ok => ok));
            Expect("cannot buy without money", !company.TryBuyCollectible(items[items.Count - 1]));

            company.Wallet.Add(CurrencyType.Dollars, item.Price);
            var reputation = company.ReputationPoints;
            Expect("buy a valuable item", company.TryBuyCollectible(item) && company.Owns(item) && company.ReputationPoints == reputation + item.Prestige);
            company.Wallet.Add(CurrencyType.Dollars, item.Price);
            Expect("each valuable is unique", !company.TryBuyCollectible(item));

            var saved = new Company(new WorkSchedule(9, 18), 96);
            saved.Restore(company.ToSave());
            Expect("collection survives a save", saved.Owns(item) && saved.CollectionCount == 1);
        }

        private static void RunLotteryChecks()
        {
            var prizes = PocketCompany.Business.Lottery.LotteryCatalog.All;
            var total = PocketCompany.Business.Lottery.LotteryCatalog.TotalWeight;
            var payback = prizes.Where(prize => prize.Kind != PocketCompany.Business.Lottery.PrizeKind.Money || prize.Amount >= 1f).Sum(prize => prize.Weight) / total;
            var rare = prizes.Where(prize => prize.Kind != PocketCompany.Business.Lottery.PrizeKind.Money).Sum(prize => prize.Weight) / total;
            var cashBack = prizes.Where(prize => prize.Kind == PocketCompany.Business.Lottery.PrizeKind.Money).Sum(prize => prize.Weight * prize.Amount) / total;
            Expect("a spin pays back 35-50% of the time", payback >= 0.35 && payback <= 0.5);
            Expect("gold and super items are rare", rare <= 0.13);
            Expect("the house always wins on cash", cashBack < 0.8);

            var gambler = NewCompany(96);
            gambler.Wallet.Add(CurrencyType.Dollars, 100000000);
            var spent = 0L;
            var returned = 0L;
            var longestMiss = 0;
            var miss = 0;

            for (var i = 0; i < 20000; i++)
            {
                if (gambler.Tickets == 0)
                {
                    spent += gambler.TicketPrice;
                    gambler.TryBuyTicket();
                }

                gambler.TrySpin(out var index, out _);
                returned += gambler.PendingMoney;
                miss = PocketCompany.Business.Lottery.LotteryCatalog.All[index].IsWin ? 0 : miss + 1;
                longestMiss = System.Math.Max(longestMiss, miss);
                gambler.ClaimPrize();
            }

            var cashReturn = returned / (double)spent;
            Debug.Log($"[Smoke] lottery cash return {cashReturn:0.000}, longest miss streak {longestMiss}");
            Expect("lottery cash return with jackpot stays below the ticket price", cashReturn > 0.7 && cashReturn < 0.95);
            Expect("hidden luck keeps miss streaks short but not fixed", longestMiss > 4 && longestMiss < 20);

            var company = NewCompany(97);
            company.Wallet.Add(CurrencyType.Dollars, 100000);
            var money = company.Wallet.GetBalance(CurrencyType.Dollars);
            Expect("buy a ticket", company.TryBuyTicket() && company.Tickets == 1 && company.Wallet.GetBalance(CurrencyType.Dollars) == money - company.TicketPrice);
            Expect("cannot spin twice on one ticket", company.TrySpin(out _, out _) && company.Tickets == 0 && !company.TrySpin(out _, out _));
            Expect("prize waits for the animation", company.HasPendingPrize);

            var saved = new Company(new WorkSchedule(9, 18), 98);
            saved.Restore(company.ToSave());
            Expect("pending prize is paid after a reload", !saved.HasPendingPrize);

            company.ClaimPrize();
            Expect("prize is claimed once", !company.HasPendingPrize && company.Stats.Spins == 1);
        }

        private static void RunAdChecks()
        {
            var company = NewCompany(99);
            company.Office.GrantWorkstations(2);
            company.TestRevealAllCandidates();
            company.TryHire(company.Candidates.First());
            var money = company.Wallet.GetBalance(CurrencyType.Dollars);
            Expect("ad gives free cash", company.RewardAd(AdPlacement.FreeCash) && company.Wallet.GetBalance(CurrencyType.Dollars) == money + company.FreeCashAmount);

            var orders = company.AvailableOrders.ToArray();
            Expect("ad refreshes orders twice a day", company.RewardAd(AdPlacement.RefreshOrders) && company.RewardAd(AdPlacement.RefreshOrders) && !company.CanWatchAd(AdPlacement.RefreshOrders) && !company.AvailableOrders.SequenceEqual(orders));
            company.OnDayStarted(2);
            Expect("ad limits reset every day", company.CanWatchAd(AdPlacement.RefreshOrders));

            var job = new Order(OrderType.Development, "Ad job", "Fast.", 1, 40, 100, new[] { new StaffRequirement(Specialty.Frontend, EmployeeLevel.Intern) });
            job.Start(System.Array.Empty<Employee>());
            job.AddProgress(10f);
            Expect("ad halves the remaining work once", company.RewardAd(AdPlacement.HalfTime, job) && System.Math.Abs(job.Progress - 25f) < 0.01f && !company.CanHalveWithAd(job));

            company.Wallet.ForceSpend(CurrencyType.Dollars, company.Wallet.GetBalance(CurrencyType.Dollars) + company.DebtLimit + 1);
            Expect("bankrupt company can watch a rescue ad", company.IsBankrupt && company.CanWatchAd(AdPlacement.Bankruptcy));
            Expect("rescue ad pays the debt and gives capital", company.RewardAd(AdPlacement.Bankruptcy) && company.Wallet.GetBalance(CurrencyType.Dollars) == company.RescueCapital && !company.IsBankrupt);
            company.Wallet.ForceSpend(CurrencyType.Dollars, company.Wallet.GetBalance(CurrencyType.Dollars) + company.DebtLimit + 1);
            Expect("rescue ad works only once", !company.CanWatchAd(AdPlacement.Bankruptcy));

            var saved = new Company(new WorkSchedule(9, 18), 100);
            saved.Restore(company.ToSave());
            Expect("ad usage survives a save", saved.BankruptcyAdUsed && saved.Stats.AdsWatched == company.Stats.AdsWatched);
        }

        private static void RunSaveChecks()
        {
            var company = NewCompany(51);
            company.Office.GrantWorkstations(2);
            var order = company.AvailableOrders.First(o => !o.IsOutsourcing && o.Requirements.Length == 1 && company.Candidates.Any(c => o.Requirements[0].IsMetBy(c)));
            var first = company.Candidates.First(c => order.Requirements[0].IsMetBy(c));
            var second = company.Candidates.First(c => c != first);
            company.TryHire(first);
            company.TryHire(second);
            first.AddFatigue(33f);
            company.SyncTime(1, 10);
            company.TryAccept(order);
            company.OnHourChanged(10);
            company.Owner.TryRename("Saved Studio");
            company.Schedule.Set(10, 20);
            company.TestIssueBill();

            var save = company.ToSave();
            var loaded = new Company(new WorkSchedule(9, 18), 99);
            loaded.Restore(save);

            var loadedFirst = loaded.ActiveOrders.Count == 1 ? loaded.ActiveOrders[0].Staff.FirstOrDefault() : null;
            Expect("save keeps money", loaded.Wallet.GetBalance(CurrencyType.Dollars) == company.Wallet.GetBalance(CurrencyType.Dollars));
            Expect("save keeps the team", loaded.Employees.Count == 2 && loadedFirst != null && Mathf.Approximately(loadedFirst.FatigueValue, order.Staff[0].FatigueValue));
            Expect("save keeps seats", loaded.Employees.All(e => e.Workstation != null));
            Expect("save keeps active order progress", loaded.ActiveOrders.Count == 1 && Mathf.Approximately(loaded.ActiveOrders[0].Progress, order.Progress) && loadedFirst.CurrentWork == loaded.ActiveOrders[0]);
            Expect("save keeps company settings", loaded.Owner.CompanyName == "Saved Studio" && loaded.Schedule.StartHour == 10);
            Expect("save keeps bills and inbox", loaded.UnpaidBillCount == 1 && loaded.Inbox.Messages.Count == company.Inbox.Messages.Count);
            Expect("save keeps office", loaded.WorkstationCount == 2 && loaded.Office.Hub.Layout.Items.Count == company.Office.Hub.Layout.Items.Count);
            Expect("hired people stay out of the hiring pool", !loaded.Candidates.Any(c => loaded.Employees.Contains(c)) && loaded.Candidates.Count == company.Candidates.Count);
        }

        private static void RunDailyChecks()
        {
            var company = new Company(new WorkSchedule(9, 18), 41);
            var firstCandidates = company.Candidates.ToArray();

            Expect("eight candidates a day", firstCandidates.Length == Company.CandidatesPerDay);
            Expect("orders a day by reputation", company.AvailableOrders.Count == company.OrdersPerDay);

            company.OnHourChanged(Company.DailyRefreshHour);
            Expect("candidates change at eight", company.Candidates.Count == Company.CandidatesPerDay && !company.Candidates.SequenceEqual(firstCandidates));
            Expect("orders refreshed at eight", company.AvailableOrders.Count == company.OrdersPerDay);

            var gold = company.Wallet.GetBalance(CurrencyType.GoldCoins);
            Expect("paid candidate refresh", company.TryRefreshCandidates() && company.Wallet.GetBalance(CurrencyType.GoldCoins) == gold - Company.RefreshGold);
            Expect("paid order refresh", company.TryRefreshOrders() && company.AvailableOrders.Count == company.OrdersPerDay);
            Expect("inbox logs the morning news", company.Inbox.Messages.Count > 0);

            company.SyncTime(1, 10);
            company.OnDayStarted(2);
            company.OnDayStarted(3);
            Expect("two bills keep the power on", company.UnpaidBillCount == 2 && !company.IsPowerOff);
            company.OnDayStarted(4);
            company.SyncTime(5, 10);
            Expect("three unpaid bills cut the power", company.IsPowerOff && !company.IsOfficeOpen);
            company.Wallet.Add(CurrencyType.Dollars, 10000);
            Expect("paying all bills restores the power", company.TryPayAllBills() && !company.IsPowerOff && company.IsOfficeOpen);
        }

        private static void Expect(string name, bool condition)
        {
            Debug.Log($"[SmokeTest] {(condition ? "PASS" : "FAIL")}: {name}");
        }
    }
}
