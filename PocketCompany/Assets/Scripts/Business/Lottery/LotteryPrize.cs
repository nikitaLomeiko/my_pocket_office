namespace PocketCompany.Business.Lottery
{
    public enum PrizeKind
    {
        Money,
        Gold,
        Boost,
        Hero,
        Energy,
        Elixir,
        Tickets,
        Fame,
        Jackpot
    }

    public sealed class LotteryPrize
    {
        public LotteryPrize(PrizeKind kind, float amount, double weight, string iconName)
        {
            Kind = kind;
            Amount = amount;
            Weight = weight;
            IconName = iconName;
        }

        public PrizeKind Kind { get; }

        public float Amount { get; }

        public double Weight { get; }

        public string IconName { get; }

        public bool IsRare => Kind != PrizeKind.Money || Amount >= LotteryCatalog.BigWinShare;

        public bool IsWin => Kind != PrizeKind.Money || Amount >= 1f;
    }
}
