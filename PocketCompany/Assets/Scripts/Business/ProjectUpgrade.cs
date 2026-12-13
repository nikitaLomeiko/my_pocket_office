using System;

namespace PocketCompany.Business
{
    public sealed class ProjectUpgrade : WorkItem
    {
        private const int MinEffortHours = 8;
        private const float BaseEffortShare = 0.4f;
        private const float EffortShareStep = 0.2f;

        public ProjectUpgrade(Project project)
            : base(
                $"Upgrade {project.Title}",
                "A new version with more features. Income grows when it is done.",
                Math.Max(MinEffortHours, (int)Math.Round(project.EffortHours * (BaseEffortShare + EffortShareStep * project.UpgradeLevel))),
                project.Requirements)
        {
            Project = project;
        }

        public Project Project { get; }

        public override int Difficulty => Project.Difficulty;
    }
}
