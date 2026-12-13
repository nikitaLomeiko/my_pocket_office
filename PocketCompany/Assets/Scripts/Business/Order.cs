namespace PocketCompany.Business
{
    public sealed class Order : WorkItem
    {
        public const float VipRewardFactor = 1.5f;
        public const float RushRewardFactor = 1.35f;
        public const float LatePenaltyShare = 0.4f;

        public Order(
            OrderType type,
            string title,
            string description,
            int difficulty,
            int effortHours,
            long reward,
            StaffRequirement[] requirements,
            OrderPerk perk = OrderPerk.None,
            int deadlineHours = 0)
            : base(title, description, effortHours, requirements)
        {
            Type = type;
            Difficulty = difficulty;
            Reward = reward;
            Perk = perk;
            DeadlineHours = deadlineHours;
        }

        public OrderType Type { get; }

        public override int Difficulty { get; }

        public long Reward { get; private set; }

        public OrderPerk Perk { get; }

        public int DeadlineHours { get; }

        public int HoursTaken { get; private set; }

        public bool IsLate { get; private set; }

        public bool HasDeadline => DeadlineHours > 0;

        public int HoursLeft => System.Math.Max(0, DeadlineHours - HoursTaken);

        public void AdjustReward(long delta)
        {
            Reward = System.Math.Max(0, Reward + delta);
        }

        public int ReputationReward => Difficulty * 2 * (Perk == OrderPerk.Vip ? 2 : 1);

        public bool IsCompleted { get; private set; }

        public bool IsOutsourcing => Type == OrderType.Outsourcing;

        public override bool IsTimeBased => IsOutsourcing;

        public bool TickDeadline()
        {
            if (!HasDeadline || IsLate || !IsInProgress)
            {
                return false;
            }

            HoursTaken++;

            if (HoursTaken <= DeadlineHours)
            {
                return false;
            }

            IsLate = true;
            Reward = (long)System.Math.Round(Reward * (1f - LatePenaltyShare) / 10.0) * 10;
            return true;
        }

        public void RestoreDeadline(int hoursTaken, bool late)
        {
            HoursTaken = hoursTaken;
            IsLate = late;
        }

        public void Complete()
        {
            IsCompleted = true;
            ReleaseStaff();
        }
    }
}
