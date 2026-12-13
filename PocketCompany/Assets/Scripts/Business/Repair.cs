using System;

namespace PocketCompany.Business
{
    public sealed class Repair : WorkItem
    {
        private const int MinEffortHours = 4;
        private const int EffortShare = 5;

        public Repair(Project project)
            : base(
                $"Fix {project.Title}",
                "The product is down and earns nothing until the team fixes it.",
                Math.Max(MinEffortHours, project.EffortHours / EffortShare),
                project.Requirements)
        {
            Project = project;
        }

        public Project Project { get; }

        public override int Difficulty => Project.Difficulty;
    }
}
