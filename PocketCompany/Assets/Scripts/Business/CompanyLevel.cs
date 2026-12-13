namespace PocketCompany.Business
{
    public static class CompanyLevel
    {
        private const int PointsStep = 10;

        public static int Level(int reputation)
        {
            var level = 1;

            while (reputation >= PointsToReach(level + 1))
            {
                level++;
            }

            return level;
        }

        public static int PointsToReach(int level)
        {
            return PointsStep * level * (level - 1) / 2;
        }

        public static (int Current, int Needed) Progress(int reputation)
        {
            var level = Level(reputation);
            var start = PointsToReach(level);
            return (reputation - start, PointsToReach(level + 1) - start);
        }
    }
}
