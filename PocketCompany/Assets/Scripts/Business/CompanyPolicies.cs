using System;

namespace PocketCompany.Business
{
    public enum SnackBudget
    {
        None,
        Standard,
        Premium
    }

    public enum WorkStyle
    {
        Strict,
        Balanced,
        Relaxed
    }

    public enum LearningTime
    {
        None,
        Some,
        Lots
    }

    public sealed class CompanyPolicies
    {
        public SnackBudget Snacks { get; set; } = SnackBudget.None;

        public WorkStyle Style { get; set; } = WorkStyle.Balanced;

        public LearningTime Learning { get; set; } = LearningTime.None;

        public float FatigueFactor => SnackFatigue(Snacks) * StyleFatigue(Style);

        public float SpeedFactor => StyleSpeed(Style) * LearningSpeed(Learning);

        public float ExperienceFactor => LearningExperience(Learning);

        public long SnackCostPerEmployee => SnackCost(Snacks);

        public static long SnackCost(SnackBudget snacks)
        {
            return snacks switch
            {
                SnackBudget.None => 0,
                SnackBudget.Standard => 10,
                SnackBudget.Premium => 25,
                _ => throw new ArgumentOutOfRangeException(nameof(snacks))
            };
        }

        public static float SnackFatigue(SnackBudget snacks)
        {
            return snacks switch
            {
                SnackBudget.None => 1f,
                SnackBudget.Standard => 0.85f,
                SnackBudget.Premium => 0.7f,
                _ => throw new ArgumentOutOfRangeException(nameof(snacks))
            };
        }

        public static float StyleSpeed(WorkStyle style)
        {
            return style switch
            {
                WorkStyle.Strict => 1.15f,
                WorkStyle.Balanced => 1f,
                WorkStyle.Relaxed => 0.9f,
                _ => throw new ArgumentOutOfRangeException(nameof(style))
            };
        }

        public static float StyleFatigue(WorkStyle style)
        {
            return style switch
            {
                WorkStyle.Strict => 1.3f,
                WorkStyle.Balanced => 1f,
                WorkStyle.Relaxed => 0.75f,
                _ => throw new ArgumentOutOfRangeException(nameof(style))
            };
        }

        public static float LearningSpeed(LearningTime learning)
        {
            return learning switch
            {
                LearningTime.None => 1f,
                LearningTime.Some => 0.9f,
                LearningTime.Lots => 0.8f,
                _ => throw new ArgumentOutOfRangeException(nameof(learning))
            };
        }

        public static float LearningExperience(LearningTime learning)
        {
            return learning switch
            {
                LearningTime.None => 1f,
                LearningTime.Some => 1.5f,
                LearningTime.Lots => 2f,
                _ => throw new ArgumentOutOfRangeException(nameof(learning))
            };
        }
    }
}
