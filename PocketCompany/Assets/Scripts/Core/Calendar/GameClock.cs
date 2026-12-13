using System;

namespace PocketCompany.Core.Calendar
{
    public sealed class GameClock
    {
        public const float RealSecondsPerGameHour = 60f;
        public const int HoursPerDay = 24;
        public const int MinutesPerHour = 60;

        private static readonly DateTime StartDate = new(2026, 1, 1);

        private readonly int _dayStartHour;
        private readonly int _nightStartHour;
        private double _totalGameHours;

        public GameClock(int dayStartHour = 6, int nightStartHour = 22, double startHour = 8.0)
        {
            _dayStartHour = dayStartHour;
            _nightStartHour = nightStartHour;
            _totalGameHours = startHour;
        }

        public event Action<int> HourChanged;
        public event Action<DayPhase> PhaseChanged;
        public event Action<int> DayStarted;

        public bool IsPaused { get; private set; }

        public double TotalHours => _totalGameHours;

        public int Day => (int)Math.Floor(_totalGameHours / HoursPerDay) + 1;

        public int Hour => (int)Math.Floor(_totalGameHours) % HoursPerDay;

        public int Minute => (int)Math.Floor(_totalGameHours * MinutesPerHour) % MinutesPerHour;

        public DateTime Date => StartDate.AddDays(Day - 1);

        public DayPhase Phase => ResolvePhase(Hour);

        public void Tick(float realDeltaSeconds)
        {
            if (IsPaused)
            {
                return;
            }

            var previousHour = Hour;
            var previousPhase = Phase;
            var previousDay = Day;

            _totalGameHours += realDeltaSeconds / RealSecondsPerGameHour;

            NotifyChanges(previousHour, previousPhase, previousDay);
        }

        public static DayOfWeek DayOfWeekOf(int day)
        {
            return StartDate.AddDays(day - 1).DayOfWeek;
        }

        public void SkipHours(int hours)
        {
            for (var i = 0; i < hours; i++)
            {
                var previousHour = Hour;
                var previousPhase = Phase;
                var previousDay = Day;

                _totalGameHours = Math.Floor(_totalGameHours) + 1;
                NotifyChanges(previousHour, previousPhase, previousDay);
            }
        }

        public void SetPaused(bool isPaused)
        {
            IsPaused = isPaused;
        }

        public bool TrySkipNight()
        {
            if (Phase != DayPhase.Night)
            {
                return false;
            }

            var previousHour = Hour;
            var previousPhase = Phase;
            var previousDay = Day;

            var hoursUntilDawn = (_dayStartHour - Hour + HoursPerDay) % HoursPerDay;
            _totalGameHours = Math.Floor(_totalGameHours) + hoursUntilDawn;

            NotifyChanges(previousHour, previousPhase, previousDay);
            return true;
        }

        private void NotifyChanges(int previousHour, DayPhase previousPhase, int previousDay)
        {
            if (Hour != previousHour)
            {
                HourChanged?.Invoke(Hour);
            }

            if (Phase != previousPhase)
            {
                PhaseChanged?.Invoke(Phase);
            }

            if (Day != previousDay)
            {
                DayStarted?.Invoke(Day);
            }
        }

        private DayPhase ResolvePhase(int hour)
        {
            var isNight = hour >= _nightStartHour || hour < _dayStartHour;
            return isNight ? DayPhase.Night : DayPhase.Day;
        }
    }
}
