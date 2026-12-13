using System;

namespace PocketCompany.Business
{
    public enum EmployeeLevel
    {
        Intern,
        Junior,
        Middle,
        Senior,
        Lead
    }

    public static class EmployeeLevelRules
    {
        public static long DailyWage(EmployeeLevel level)
        {
            return level switch
            {
                EmployeeLevel.Intern => 55,
                EmployeeLevel.Junior => 90,
                EmployeeLevel.Middle => 150,
                EmployeeLevel.Senior => 230,
                EmployeeLevel.Lead => 330,
                _ => throw new ArgumentOutOfRangeException(nameof(level))
            };
        }

        public static long HireCost(EmployeeLevel level)
        {
            return level switch
            {
                EmployeeLevel.Intern => 120,
                EmployeeLevel.Junior => 250,
                EmployeeLevel.Middle => 550,
                EmployeeLevel.Senior => 1200,
                EmployeeLevel.Lead => 2000,
                _ => throw new ArgumentOutOfRangeException(nameof(level))
            };
        }

        public static float BaseSpeed(EmployeeLevel level)
        {
            return level switch
            {
                EmployeeLevel.Intern => 0.6f,
                EmployeeLevel.Junior => 0.8f,
                EmployeeLevel.Middle => 1f,
                EmployeeLevel.Senior => 1.3f,
                EmployeeLevel.Lead => 1.5f,
                _ => throw new ArgumentOutOfRangeException(nameof(level))
            };
        }

        public static float ExperienceToNext(EmployeeLevel level)
        {
            return level switch
            {
                EmployeeLevel.Intern => 10f,
                EmployeeLevel.Junior => 35f,
                EmployeeLevel.Middle => 90f,
                EmployeeLevel.Senior => 200f,
                EmployeeLevel.Lead => float.PositiveInfinity,
                _ => throw new ArgumentOutOfRangeException(nameof(level))
            };
        }

        public static bool IsTop(EmployeeLevel level)
        {
            return level == EmployeeLevel.Lead;
        }
    }
}
