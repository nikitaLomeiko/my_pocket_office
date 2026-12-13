using System;
using System.Linq;

namespace PocketCompany.Core.Calendar
{
    public sealed class WorkSchedule
    {
        public const int MinShiftHours = 2;
        public const int NormalShiftHours = 9;
        public const int NormalWorkDays = 7;

        private const float LongShiftStep = 0.12f;
        private const float ShortShiftStep = 0.05f;
        private const float MinShiftFactor = 0.7f;
        private const float ExtraDayStep = 0.25f;
        private const float FewerDaysStep = 0.05f;

        private readonly bool[] _days = new bool[7];

        public WorkSchedule(int startHour, int endHour)
        {
            Set(startHour, endHour);

            for (var day = 0; day < _days.Length; day++)
            {
                _days[day] = true;
            }
        }

        public int StartHour { get; private set; }

        public int EndHour { get; private set; }

        public int ShiftHours => EndHour - StartHour;

        public int WorkDays => _days.Count(isWorking => isWorking);

        public int WeeklyHours => ShiftHours * WorkDays;

        public float FatigueFactor => ShiftFactor * DaysFactor;

        public bool IsWorkingHour(int hour)
        {
            return hour >= StartHour && hour < EndHour;
        }

        public bool IsWorkingDay(DayOfWeek day)
        {
            return _days[(int)day];
        }

        public bool IsWorkingTime(DayOfWeek day, int hour)
        {
            return IsWorkingDay(day) && IsWorkingHour(hour);
        }

        public void Set(int startHour, int endHour)
        {
            StartHour = Math.Clamp(startHour, 0, GameClock.HoursPerDay - MinShiftHours);
            EndHour = Math.Clamp(endHour, StartHour + MinShiftHours, GameClock.HoursPerDay);
        }

        public bool TrySetDay(DayOfWeek day, bool isWorking)
        {
            if (!isWorking && IsWorkingDay(day) && WorkDays == 1)
            {
                return false;
            }

            _days[(int)day] = isWorking;
            return true;
        }

        private float ShiftFactor => ShiftHours >= NormalShiftHours
            ? 1f + LongShiftStep * (ShiftHours - NormalShiftHours)
            : Math.Max(MinShiftFactor, 1f - ShortShiftStep * (NormalShiftHours - ShiftHours));

        private float DaysFactor => WorkDays >= NormalWorkDays
            ? 1f + ExtraDayStep * (WorkDays - NormalWorkDays)
            : 1f - FewerDaysStep * (NormalWorkDays - WorkDays);
    }
}
