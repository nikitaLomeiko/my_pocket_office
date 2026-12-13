using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI
{
    public static class UiPalette
    {
        private const float CalmHue = 0.33f;
        private const float AlarmHue = 0f;
        private const float MeterSaturation = 0.75f;
        private const float MeterBrightness = 0.9f;

        private static readonly Color InternColor = new(0.60f, 0.64f, 0.71f, 1f);
        private static readonly Color JuniorColor = new(0.36f, 0.88f, 0.54f, 1f);
        private static readonly Color MiddleColor = new(0.44f, 0.70f, 1f, 1f);
        private static readonly Color SeniorColor = new(0.95f, 0.78f, 0.29f, 1f);
        private static readonly Color LeadColor = new(0.88f, 0.48f, 0.66f, 1f);

        public static Color LevelColor(EmployeeLevel level)
        {
            return level switch
            {
                EmployeeLevel.Intern => InternColor,
                EmployeeLevel.Junior => JuniorColor,
                EmployeeLevel.Middle => MiddleColor,
                EmployeeLevel.Senior => SeniorColor,
                _ => LeadColor
            };
        }

        public static Color SpecialtyColor(Specialty specialty)
        {
            return specialty switch
            {
                Specialty.Frontend => new Color(0.35f, 0.85f, 0.95f, 1f),
                Specialty.Backend => new Color(1f, 0.62f, 0.3f, 1f),
                Specialty.Designer => new Color(0.95f, 0.5f, 0.85f, 1f),
                Specialty.Qa => new Color(0.72f, 0.92f, 0.35f, 1f),
                Specialty.DevOps => new Color(0.4f, 0.9f, 0.72f, 1f),
                Specialty.GameDev => new Color(0.72f, 0.58f, 1f, 1f),
                Specialty.Seo => new Color(1f, 0.86f, 0.35f, 1f),
                _ => new Color(1f, 0.5f, 0.5f, 1f)
            };
        }

        public static Color FatigueColor(float ratio)
        {
            var hue = Mathf.Lerp(CalmHue, AlarmHue, Mathf.Clamp01(ratio));
            return Color.HSVToRGB(hue, MeterSaturation, MeterBrightness);
        }
    }
}
