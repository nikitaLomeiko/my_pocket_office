using System;

namespace PocketCompany.Business.Quests
{
    public sealed class Quest
    {
        public Quest(string id, string title, string description, Func<Company, long> progress, long target, long money, int experience, long gold = 0)
        {
            Gold = gold;
            Id = id;
            Title = title;
            Description = description;
            Progress = progress;
            Target = target;
            Money = money;
            Experience = experience;
        }

        public string Id { get; }

        public string Title { get; }

        public string Description { get; }

        public Func<Company, long> Progress { get; }

        public long Target { get; }

        public long Money { get; }

        public int Experience { get; }

        public long Gold { get; }
    }
}
