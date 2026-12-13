using System;
using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business
{
    public abstract class WorkItem
    {
        private const float MinSpeedUpHours = 1f;

        private readonly List<Employee> _staff = new();
        private readonly List<SpeedBoost> _boosts = new();

        protected WorkItem(string title, string description, int effortHours, StaffRequirement[] requirements)
        {
            Title = title;
            Description = description;
            EffortHours = effortHours;
            Requirements = requirements;
        }

        public string Title { get; }

        public string Description { get; }

        public int EffortHours { get; }

        public StaffRequirement[] Requirements { get; }

        public abstract int Difficulty { get; }

        public virtual bool IsTimeBased => false;

        public float Progress { get; private set; }

        public bool AdUsed { get; private set; }

        public void UseAd()
        {
            AdUsed = true;
        }

        public IReadOnlyList<Employee> Staff => _staff;

        public bool IsInProgress { get; private set; }

        public bool IsWaitingForStaff => IsInProgress && MissingRequirements().Count > 0;

        public bool IsFinished => Progress >= EffortHours;

        public float ProgressRatio => Progress / EffortHours;

        public float TeamSpeed => _staff.Sum(employee => employee.Speed) * BoostFactor;

        public float BoostFactor => _boosts.Aggregate(1f, (factor, boost) => factor * boost.Factor);

        public IReadOnlyList<SpeedBoost> Boosts => _boosts;

        public void AddBoost(float factor, float hours)
        {
            _boosts.Add(new SpeedBoost(factor, hours));
        }

        public void RestoreBoosts(IEnumerable<SpeedBoost> boosts)
        {
            _boosts.Clear();
            _boosts.AddRange(boosts);
        }

        public void AddProgress(float hours)
        {
            Progress = Math.Clamp(Progress + hours, 0f, EffortHours);
        }

        public int RemainingHours => IsTimeBased
            ? (int)Math.Ceiling(Math.Max(0f, EffortHours - Progress))
            : (int)Math.Ceiling(Math.Max(0f, EffortHours - Progress) / Math.Max(0.01f, TeamSpeed));

        public void Start(IEnumerable<Employee> staff)
        {
            _staff.Clear();
            IsInProgress = true;
            Join(staff);
        }

        public void RestoreProgress(float progress, bool inProgress)
        {
            Progress = progress;
            IsInProgress = inProgress;
        }

        public void Join(IEnumerable<Employee> staff)
        {
            foreach (var employee in staff)
            {
                _staff.Add(employee);
                employee.AssignTo(this);
            }
        }

        public void Drop(Employee employee)
        {
            if (_staff.Remove(employee))
            {
                employee.Release();
            }
        }

        public List<StaffRequirement> MissingRequirements()
        {
            var free = _staff.ToList();
            var missing = new List<StaffRequirement>();

            foreach (var requirement in Requirements.OrderByDescending(requirement => requirement.MinLevel))
            {
                var match = free.FirstOrDefault(requirement.IsMetBy);

                if (match == null)
                {
                    missing.Add(requirement);
                }
                else
                {
                    free.Remove(match);
                }
            }

            return missing;
        }

        public void WorkOneHour()
        {
            Advance(TeamSpeed);

            for (var i = _boosts.Count - 1; i >= 0; i--)
            {
                _boosts[i] = new SpeedBoost(_boosts[i].Factor, _boosts[i].Hours - 1f);

                if (_boosts[i].Hours <= 0f)
                {
                    _boosts.RemoveAt(i);
                }
            }
        }

        public void SpeedUpOneHour()
        {
            Advance(IsTimeBased ? MinSpeedUpHours : Math.Max(MinSpeedUpHours, TeamSpeed));
        }

        public void PassHour()
        {
            Advance(1f);
        }

        public void ReleaseStaff()
        {
            foreach (var employee in _staff)
            {
                employee.Release();
            }

            _staff.Clear();
            IsInProgress = false;
        }

        private void Advance(float hours)
        {
            Progress = Math.Min(EffortHours, Progress + hours);
        }
    }
}
