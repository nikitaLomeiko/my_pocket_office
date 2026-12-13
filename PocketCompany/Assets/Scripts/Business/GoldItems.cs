namespace PocketCompany.Business
{
    public static class GoldItems
    {
        public const long BoostPrice = 20;
        public const float BoostGameHours = 24f;
        public const float BoostMultiplier = 3f;

        public const long SuperPrice = 40;
        public const float SuperGameHours = 10f;
        public const float SuperSpeed = 3f;

        public const long ElixirPrice = 15;
        public const long EnergyPrice = 5;

        public static EmployeeProfile SuperProfile()
        {
            return new EmployeeProfile(
                "Captain Code",
                "Superhero",
                Specialty.Manager,
                EmployeeLevel.Lead,
                "avatar_super",
                30,
                20,
                CharacterTrait.Ambitious,
                "Codes, designs, tests and ships at the speed of light. Needs no desk, no salary and never gets tired. Leaves when the job is done.",
                0);
        }
    }
}
