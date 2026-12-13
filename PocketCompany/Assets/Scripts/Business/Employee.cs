using System;

namespace PocketCompany.Business
{
    public sealed class Employee
    {
        public const float MaxFatigue = 100f;

        private readonly EmployeeProfile _profile;

        public Employee(EmployeeProfile profile)
        {
            _profile = profile;
            Level = profile.Level;
            FatigueValue = profile.Fatigue;
        }

        public string Name => _profile.Name;

        public string Role => _profile.Level == EmployeeLevel.Intern && Level != EmployeeLevel.Intern
            ? SpecialtyNames.Title(Specialty)
            : _profile.Role;

        public Specialty Specialty => _profile.Specialty;

        public EmployeeLevel Level { get; private set; }

        public string AvatarName => _profile.AvatarName;

        public int Age => _profile.Age;

        public int ExperienceYears => _profile.ExperienceYears;

        public CharacterTrait Trait => _profile.Trait;

        public string Bio => _profile.Bio;

        public float FatigueValue { get; private set; }

        public int Fatigue => (int)Math.Round(FatigueValue);

        public float FatigueRatio => FatigueValue / MaxFatigue;

        public bool IsWarnedAboutQuitting { get; private set; }

        public float Experience { get; private set; }

        public float ExperienceToNext => EmployeeLevelRules.ExperienceToNext(Level);

        public float ExperienceRatio => EmployeeLevelRules.IsTop(Level) ? 1f : Experience / ExperienceToNext;

        public float Skill => StaffRules.Skill(this);

        public float Speed => StaffRules.Speed(this) * WorkModifier;

        public float WorkModifier { get; private set; } = 1f;

        public void SetWorkModifier(float modifier)
        {
            WorkModifier = modifier;
        }

        public WorkItem CurrentWork { get; private set; }

        public bool IsBusy => CurrentWork != null;

        public bool IsOutsourced => CurrentWork is Order { IsOutsourcing: true };

        public bool IsSick => SickHours > 0f;

        public bool IsAway => IsOutsourced || IsSick;

        public float SickHours { get; private set; }

        public string SickReason { get; private set; }

        public void RestoreSickness(float hours, string reason)
        {
            SickHours = hours;
            SickReason = reason;
        }

        public void FallSick(float hours, string reason)
        {
            CurrentWork?.Drop(this);
            SickHours = hours;
            SickReason = reason;
        }

        public bool TickSickness()
        {
            if (!IsSick)
            {
                return false;
            }

            SickHours = System.Math.Max(0f, SickHours - 1f);
            return !IsSick;
        }

        public RoomInstance Room { get; private set; }

        public Workstation Workstation { get; private set; }

        public long DailyWage => IsSuper ? 0 : EmployeeLevelRules.DailyWage(Level);

        public bool IsSuper { get; private set; }

        public void MarkSuper()
        {
            IsSuper = true;
        }

        public long HireCost => EmployeeLevelRules.HireCost(Level);

        public void Restore(EmployeeLevel level, float fatigue, float experience, bool warned)
        {
            Level = level;
            FatigueValue = fatigue;
            Experience = experience;
            IsWarnedAboutQuitting = warned;
        }

        public void AddFatigue(float amount)
        {
            FatigueValue = Math.Clamp(FatigueValue + amount, 0f, MaxFatigue);

            if (FatigueValue < StaffRules.CalmFatigue)
            {
                IsWarnedAboutQuitting = false;
            }
        }

        public void MarkWarnedAboutQuitting()
        {
            IsWarnedAboutQuitting = true;
        }

        public bool GainExperience(float amount)
        {
            if (EmployeeLevelRules.IsTop(Level))
            {
                return false;
            }

            Experience += amount;

            if (Experience < ExperienceToNext)
            {
                return false;
            }

            Experience = 0f;
            Level++;
            return true;
        }

        public void AssignTo(WorkItem work)
        {
            CurrentWork = work;
        }

        public void Release()
        {
            CurrentWork = null;
        }

        public void SitAt(Workstation workstation)
        {
            Workstation = workstation;
            Room = workstation.Room;
        }

        public void LeaveWorkstation(RoomInstance room)
        {
            Workstation = null;
            Room = room;
        }
    }
}
