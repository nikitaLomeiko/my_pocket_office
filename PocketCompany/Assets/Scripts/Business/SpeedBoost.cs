namespace PocketCompany.Business
{
    public readonly struct SpeedBoost
    {
        public SpeedBoost(float factor, float hours)
        {
            Factor = factor;
            Hours = hours;
        }

        public float Factor { get; }

        public float Hours { get; }
    }
}
