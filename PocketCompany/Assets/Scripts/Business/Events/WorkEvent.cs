namespace PocketCompany.Business.Events
{
    public sealed class WorkEvent
    {
        public WorkEvent(string title, string text, bool good)
        {
            Title = title;
            Text = text;
            Good = good;
        }

        public string Title { get; }

        public string Text { get; }

        public bool Good { get; }

        public float SpeedFactor { get; set; } = 1f;

        public float SpeedHours { get; set; }

        public float ProgressShare { get; set; }

        public float RewardShare { get; set; }

        public float Fatigue { get; set; }

        public int Reputation { get; set; }

        public long Money { get; set; }
    }
}
