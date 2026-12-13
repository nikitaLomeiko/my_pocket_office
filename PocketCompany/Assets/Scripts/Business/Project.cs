namespace PocketCompany.Business
{
    public sealed class Project : WorkItem
    {
        public Project(
            ProjectType type,
            string title,
            string description,
            string iconName,
            int effortHours,
            int requiredReputation,
            long hourlyIncome,
            StaffRequirement[] requirements)
            : base(title, description, effortHours, requirements)
        {
            Type = type;
            IconName = iconName;
            RequiredReputation = requiredReputation;
            HourlyIncome = hourlyIncome;
        }

        public ProjectType Type { get; }

        public string IconName { get; }

        public int RequiredReputation { get; }

        public long HourlyIncome { get; }

        public override int Difficulty => EffortHours switch
        {
            <= 48 => 1,
            <= 160 => 2,
            <= 320 => 3,
            <= 720 => 4,
            _ => 5
        };

        public ProjectStatus Status { get; private set; } = ProjectStatus.Available;

        public int DaysLive { get; private set; }

        public int HoursSinceFix { get; private set; }

        public float IncomeFactor { get; private set; } = 1f;

        public float IncomeHoursLeft { get; private set; }

        public const int MaxUpgradeLevel = 3;
        public const float UpgradeIncomeStep = 0.5f;

        public int UpgradeLevel { get; private set; }

        public bool CanBeUpgraded => Status == ProjectStatus.Released && Upgrade == null && UpgradeLevel < MaxUpgradeLevel;

        public float UpgradeMultiplier => 1f + UpgradeIncomeStep * UpgradeLevel;

        public long BaseIncome => (long)System.Math.Round(HourlyIncome * UpgradeMultiplier);

        public long NextIncome => (long)System.Math.Round(HourlyIncome * (UpgradeMultiplier + UpgradeIncomeStep));

        public long CurrentIncome => (long)System.Math.Round(BaseIncome * IncomeFactor);

        public ProjectUpgrade Upgrade { get; private set; }

        public void StartUpgrade(ProjectUpgrade upgrade)
        {
            Upgrade = upgrade;
        }

        public void FinishUpgrade()
        {
            Upgrade = null;
            UpgradeLevel++;
        }

        public void RestoreUpgradeLevel(int level)
        {
            UpgradeLevel = System.Math.Clamp(level, 0, MaxUpgradeLevel);
        }

        public void SetIncomeFactor(float factor, float hours)
        {
            IncomeFactor = factor;
            IncomeHoursLeft = hours;
        }

        public void TickIncomeFactor()
        {
            if (IncomeHoursLeft <= 0f)
            {
                return;
            }

            IncomeHoursLeft--;

            if (IncomeHoursLeft <= 0f)
            {
                IncomeFactor = 1f;
            }
        }

        public Repair Repair { get; private set; }

        public bool IsBroken => Status == ProjectStatus.Broken;

        public void RestoreState(ProjectStatus status, int daysLive, int hoursSinceFix)
        {
            Status = status;
            DaysLive = daysLive;
            HoursSinceFix = hoursSinceFix;
        }

        public void BeginDevelopment()
        {
            Status = ProjectStatus.InDevelopment;
        }

        public void Release()
        {
            Status = ProjectStatus.Released;
            ReleaseStaff();
        }

        public void AdvanceLiveDay()
        {
            DaysLive++;
        }

        public void AdvanceLiveHour()
        {
            HoursSinceFix++;
        }

        public void Break()
        {
            Status = ProjectStatus.Broken;
        }

        public void StartRepair(Repair repair)
        {
            Repair = repair;
        }

        public void FinishRepair()
        {
            Status = ProjectStatus.Released;
            Repair = null;
            HoursSinceFix = 0;
        }
    }
}
