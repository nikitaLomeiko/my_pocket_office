namespace PocketCompany.Business
{
    public enum ResultKind
    {
        Order,
        Project,
        LevelUp,
        Income,
        Quit,
        Promotion,
        Event,
        Tutorial
    }

    public sealed class WorkResult
    {
        private WorkResult(ResultKind kind, string title, string iconName, long reward, long gold, long hourlyIncome, int reputationReward)
        {
            Kind = kind;
            Title = title;
            IconName = iconName;
            Reward = reward;
            Gold = gold;
            HourlyIncome = hourlyIncome;
            ReputationReward = reputationReward;
        }

        public ResultKind Kind { get; }

        public string Title { get; }

        public string IconName { get; }

        public string AvatarName { get; private set; }

        public string Detail { get; private set; }

        public long Salary { get; private set; }

        public bool IsGood { get; private set; } = true;

        public bool IsBad => Kind == ResultKind.Quit || (Kind == ResultKind.Event && !IsGood);

        public bool IsProject => Kind == ResultKind.Project;

        public long Reward { get; }

        public long Gold { get; }

        public long HourlyIncome { get; }

        public int ReputationReward { get; }

        public bool IsCollected { get; private set; }

        public static WorkResult ForOrder(Order order)
        {
            return new WorkResult(ResultKind.Order, order.Title, OrderTypeInfo.IconName(order.Type), order.Reward, 0, 0, order.ReputationReward);
        }

        public static WorkResult ForProject(Project project)
        {
            return new WorkResult(ResultKind.Project, project.Title, project.IconName, 0, 0, project.HourlyIncome, 0);
        }

        public static WorkResult ForLevel(int level)
        {
            return new WorkResult(ResultKind.LevelUp, $"Company level {level}", "level_star", LevelRewards.Dollars(level), LevelRewards.Gold(level), 0, 0);
        }

        public static WorkResult ForQuit(Employee employee)
        {
            return new WorkResult(ResultKind.Quit, employee.Name, string.Empty, 0, 0, 0, 0) { AvatarName = employee.AvatarName };
        }

        public static WorkResult ForPromotion(Employee employee, EmployeeLevel previous, long previousWage)
        {
            return new WorkResult(ResultKind.Promotion, employee.Name, string.Empty, 0, 0, 0, 0)
            {
                AvatarName = employee.AvatarName,
                Salary = employee.DailyWage,
                Detail = $"{previous} -> {employee.Level}. Salary ${previousWage} -> ${employee.DailyWage} per day."
            };
        }

        public static WorkResult ForEvent(string title, string detail, bool good, string iconName, string avatarName, long reward, long gold)
        {
            return new WorkResult(ResultKind.Event, title, iconName, reward, gold, 0, 0)
            {
                Detail = detail,
                IsGood = good,
                AvatarName = avatarName
            };
        }

        public static WorkResult ForTutorial(long money, long gold)
        {
            return new WorkResult(ResultKind.Tutorial, "Training complete", "quests", money, gold, 0, 0)
            {
                Detail = "You know the basics now. The company is yours, boss!"
            };
        }

        public static WorkResult ForIncome(long income)
        {
            return new WorkResult(ResultKind.Income, "Project income", string.Empty, income, 0, 0, 0);
        }

        public static WorkResult Restore(ResultKind kind, string title, string iconName, long reward, long gold, long hourlyIncome, int reputationReward, string avatarName, string detail, long salary, bool good)
        {
            return new WorkResult(kind, title, iconName, reward, gold, hourlyIncome, reputationReward)
            {
                AvatarName = string.IsNullOrEmpty(avatarName) ? null : avatarName,
                Detail = detail,
                Salary = salary,
                IsGood = good
            };
        }

        public void MarkCollected()
        {
            IsCollected = true;
        }
    }
}
