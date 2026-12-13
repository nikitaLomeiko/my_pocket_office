namespace PocketCompany.Business
{
    public sealed class CompanyStats
    {
        public int OrdersAccepted { get; set; }

        public int OrdersCompleted { get; set; }

        public int ProjectsStarted { get; set; }

        public int ProjectsReleased { get; set; }

        public int BonusesPaid { get; set; }

        public int BillsPaid { get; set; }

        public int Promotions { get; set; }

        public int Repairs { get; set; }

        public int OutsourcingDone { get; set; }

        public long TotalEarned { get; set; }

        public int VipOrdersDone { get; set; }

        public int RushOnTime { get; set; }

        public int HardOrdersDone { get; set; }

        public int Upgrades { get; set; }

        public int StockTrades { get; set; }

        public long StockProfit { get; set; }

        public int Spins { get; set; }

        public int AdsWatched { get; set; }
    }
}
