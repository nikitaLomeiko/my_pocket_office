namespace PocketCompany.Business
{
    public static class LevelRewards
    {
        private const long DollarsPerLevel = 150;
        private const long BaseGold = 1;
        private const long MilestoneGold = 3;
        private const int MilestoneLevels = 5;

        public static long Dollars(int level)
        {
            return DollarsPerLevel * level;
        }

        public static long Gold(int level)
        {
            return level % MilestoneLevels == 0 ? MilestoneGold + level / MilestoneLevels - 1 : BaseGold;
        }
    }
}
