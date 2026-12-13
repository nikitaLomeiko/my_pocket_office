using System;
using System.Collections.Generic;

namespace PocketCompany.Business.Save
{
    [Serializable]
    public sealed class GameSave
    {
        public int version;
        public double totalHours;
        public CompanySave company;
    }

    [Serializable]
    public sealed class CompanySave
    {
        public long dollars;
        public long gold;
        public string companyName;
        public int reputation;
        public int day;
        public int hour;
        public bool powerWasOff;
        public int startHour;
        public int endHour;
        public List<int> workDays = new();
        public int scheduleVersion;
        public int snacks;
        public int style;
        public int learning;
        public List<int> pool = new();
        public List<int> candidates = new();
        public List<EmployeeSave> employees = new();
        public List<OrderSave> availableOrders = new();
        public List<OrderSave> activeOrders = new();
        public List<ProjectSave> projects = new();
        public List<ResultSave> results = new();
        public List<ResultSave> income = new();
        public List<MessageSave> inbox = new();
        public List<BillSave> bills = new();
        public OfficeSave office;
        public float boostHours;
        public float superHours;
        public List<string> claimedQuests = new();
        public int onboarding = 3;
        public int tutorialStep;
        public bool testGrantsPending;
        public string ownerName;
        public string ownerAvatar;
        public StatsSave stats = new();
        public List<StockSave> stocks = new();
        public List<string> collection = new();
        public int tickets;
        public int pendingPrize = -1;
        public long jackpot;
        public int luckMeter;
        public long pendingMoney;
        public List<int> adsToday = new();
        public bool bankruptcyAdUsed;
    }

    [Serializable]
    public sealed class StockSave
    {
        public string ticker;
        public float price;
        public List<float> history = new();
        public int shares;
        public long cost;
        public int trend;
        public int trendLeft;
        public int buyAge = -1;
    }

    [Serializable]
    public sealed class StatsSave
    {
        public int ordersAccepted;
        public int ordersCompleted;
        public int projectsStarted;
        public int projectsReleased;
        public int bonusesPaid;
        public int billsPaid;
        public int promotions;
        public int repairs;
        public int outsourcingDone;
        public long totalEarned;
        public int vipOrdersDone;
        public int rushOnTime;
        public int hardOrdersDone;
        public int upgrades;
        public int stockTrades;
        public long stockProfit;
        public int spins;
        public int adsWatched;
    }

    [Serializable]
    public sealed class EmployeeSave
    {
        public int profile;
        public int level;
        public float fatigue;
        public float experience;
        public bool warned;
        public int roomId = -1;
        public int deskA;
        public int deskB;
        public float sickHours;
        public string sickReason;
    }

    [Serializable]
    public sealed class RequirementSave
    {
        public int specialty;
        public int minLevel;
    }

    [Serializable]
    public sealed class OrderSave
    {
        public int type;
        public string title;
        public string description;
        public int difficulty;
        public int effort;
        public long reward;
        public List<RequirementSave> requirements = new();
        public float progress;
        public bool inProgress;
        public List<int> staff = new();
        public List<BoostSave> boosts = new();
        public int perk;
        public int deadline;
        public int hoursTaken;
        public bool late;
        public bool adUsed;
    }

    [Serializable]
    public sealed class ProjectSave
    {
        public int status;
        public float progress;
        public bool inProgress;
        public List<int> staff = new();
        public int daysLive;
        public int hoursSinceFix;
        public bool repairing;
        public float repairProgress;
        public List<int> repairStaff = new();
        public int upgradeLevel;
        public bool upgrading;
        public float upgradeProgress;
        public List<int> upgradeStaff = new();
        public List<BoostSave> boosts = new();
        public float incomeFactor = 1f;
        public float incomeHours;
        public bool adUsed;
    }

    [Serializable]
    public sealed class ResultSave
    {
        public int kind;
        public string title;
        public string icon;
        public long reward;
        public long gold;
        public long hourlyIncome;
        public int reputation;
        public string avatar;
        public string detail;
        public long salary;
        public bool good = true;
    }

    [Serializable]
    public sealed class BoostSave
    {
        public float factor;
        public float hours;
    }

    [Serializable]
    public sealed class MessageSave
    {
        public int day;
        public int hour;
        public string text;
        public int kind;
    }

    [Serializable]
    public sealed class BillSave
    {
        public int day;
        public long amount;
        public bool paid;
    }

    [Serializable]
    public sealed class OfficeSave
    {
        public int hubId;
        public int activeId;
        public int nextRoomId;
        public List<RoomSave> rooms = new();
        public List<CountSave> furniture = new();
        public List<CountSave> wallItems = new();
        public List<string> finishes = new();
    }

    [Serializable]
    public sealed class RoomSave
    {
        public int id;
        public string roomItem;
        public bool placed;
        public int gridA;
        public int gridB;
        public string wallpaper;
        public string floor;
        public List<FurnitureSave> furniture = new();
        public List<WallItemSave> wallItems = new();
    }

    [Serializable]
    public sealed class FurnitureSave
    {
        public string item;
        public int cellA;
        public int cellB;
        public int facing;
    }

    [Serializable]
    public sealed class WallItemSave
    {
        public string item;
        public int wall;
        public int cell;
    }

    [Serializable]
    public sealed class CountSave
    {
        public string id;
        public int count;
    }
}
