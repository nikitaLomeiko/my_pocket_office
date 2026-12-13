using System;
using System.Linq;

namespace PocketCompany.Business
{
    public static class StaffRules
    {
        public const float QuitRiskFatigue = 70f;
        public const float CalmFatigue = 60f;

        private const float BaseFatiguePerHour = 1.5f;
        private const float DifficultyFatigueStep = 0.12f;
        private const int CrowdFreeRoommates = 3;
        private const float CrowdFatigueStep = 0.1f;
        private const float MaxCrowdFatigue = 1.5f;
        private const float NoDeskFatigue = 1.5f;
        private const float MaxReliefShare = 0.6f;
        private const float ReliefSoftness = 60f;
        private const float MaxRoomSpeedBonus = 0.5f;
        private const float MaxLearningBonus = 0.5f;
        private const float ExperienceYearStep = 0.03f;
        private const float MaxExperienceBonus = 0.3f;
        private const float FatigueSpeedPenalty = 0.5f;
        private const float MaxQuitChancePerHour = 0.25f;
        private const float OtherRoomShare = 0.5f;

        public static float Skill(Employee employee)
        {
            if (employee.IsSuper)
            {
                return GoldItems.SuperSpeed;
            }

            return EmployeeLevelRules.BaseSpeed(employee.Level)
                * ExperienceFactor(employee.ExperienceYears)
                * AgeSpeedFactor(employee.Age)
                * TraitSpeedFactor(employee.Trait);
        }

        public static float Speed(Employee employee)
        {
            return Skill(employee) * RoomSpeedFactor(employee.Room) * FatigueSpeedFactor(employee.FatigueRatio);
        }

        public static float FatiguePerHour(Employee employee, WorkItem work, int roommates, float companyFactor = 1f)
        {
            if (employee.IsSuper)
            {
                return 0f;
            }

            var gain = BaseFatiguePerHour
                * (1f + DifficultyFatigueStep * (Math.Max(1, work.Difficulty) - 1))
                * CrowdFactor(roommates)
                * (employee.Workstation == null ? NoDeskFatigue : 1f)
                * TraitFatigueFactor(employee.Trait)
                * AgeFatigueFactor(employee.Age);

            return gain * companyFactor * (1f - Relief(employee.Room));
        }

        public static float Relief(RoomInstance room)
        {
            var points = RoomPoints(room, OfficeStat.Comfort, OfficeStat.Energy, OfficeStat.Mood, OfficeStat.Rest);
            return MaxReliefShare * (1f - (float)Math.Exp(-points / ReliefSoftness));
        }

        public static float ExperiencePerHour(Employee employee)
        {
            var learning = Math.Min(MaxLearningBonus, RoomPoints(employee.Room, OfficeStat.Learning) / 100f);
            return employee.Speed * (1f + learning);
        }

        public static float QuitChancePerHour(Employee employee)
        {
            if (employee.FatigueValue < QuitRiskFatigue)
            {
                return 0f;
            }

            var share = (employee.FatigueValue - QuitRiskFatigue) / (Employee.MaxFatigue - QuitRiskFatigue);
            return MaxQuitChancePerHour * share * share;
        }

        public static long BonusCost(BonusTier tier, long payroll)
        {
            var days = tier switch
            {
                BonusTier.Small => 1,
                BonusTier.Medium => 3,
                BonusTier.Large => 7,
                _ => throw new ArgumentOutOfRangeException(nameof(tier))
            };

            return Math.Max(1, payroll) * days;
        }

        public static int BonusRelief(BonusTier tier)
        {
            return tier switch
            {
                BonusTier.Small => 15,
                BonusTier.Medium => 35,
                BonusTier.Large => 70,
                _ => throw new ArgumentOutOfRangeException(nameof(tier))
            };
        }

        private static float ExperienceFactor(int years)
        {
            return 1f + Math.Min(MaxExperienceBonus, Math.Max(0, years) * ExperienceYearStep);
        }

        private static float AgeSpeedFactor(int age)
        {
            return age switch
            {
                <= 22 => 0.95f,
                <= 40 => 1f,
                <= 50 => 0.95f,
                _ => 0.9f
            };
        }

        private static float AgeFatigueFactor(int age)
        {
            return age switch
            {
                < 25 => 1.15f,
                > 45 => 0.95f,
                _ => 1f
            };
        }

        private static float TraitSpeedFactor(CharacterTrait trait)
        {
            return trait switch
            {
                CharacterTrait.Ambitious => 1.1f,
                CharacterTrait.Perfectionist => 0.95f,
                CharacterTrait.Lazy => 0.85f,
                _ => 1f
            };
        }

        private static float TraitFatigueFactor(CharacterTrait trait)
        {
            return trait switch
            {
                CharacterTrait.Calm => 0.75f,
                CharacterTrait.Friendly => 0.9f,
                CharacterTrait.Perfectionist => 1.1f,
                CharacterTrait.Lazy => 1.15f,
                CharacterTrait.Grumpy => 1.3f,
                _ => 1f
            };
        }

        private static float CrowdFactor(int roommates)
        {
            return Math.Min(MaxCrowdFatigue, 1f + CrowdFatigueStep * Math.Max(0, roommates - CrowdFreeRoommates));
        }

        private static float RoomSpeedFactor(RoomInstance room)
        {
            return 1f + Math.Min(MaxRoomSpeedBonus, RoomPoints(room, OfficeStat.WorkSpeed) / 100f);
        }

        private static float FatigueSpeedFactor(float fatigueRatio)
        {
            return 1f - FatigueSpeedPenalty * Math.Clamp(fatigueRatio, 0f, 1f);
        }

        private static float RoomPoints(RoomInstance room, params OfficeStat[] stats)
        {
            if (room == null || !room.IsPlaced)
            {
                return 0f;
            }

            var own = LayoutPoints(room.Layout, stats);

            if (room.Owner == null)
            {
                return own;
            }

            var others = room.Owner.Placed
                .Where(other => other != room)
                .Sum(other => LayoutPoints(other.Layout, stats));

            return own + others * OtherRoomShare;
        }

        private static float LayoutPoints(RoomLayout layout, OfficeStat[] stats)
        {
            var furniture = layout.Items.SelectMany(placed => placed.Item.Bonuses);
            var wall = layout.WallItems.SelectMany(placed => placed.Item.Bonuses);

            return furniture.Concat(wall)
                .Where(bonus => stats.Contains(bonus.Stat))
                .Sum(bonus => bonus.Value);
        }
    }
}
