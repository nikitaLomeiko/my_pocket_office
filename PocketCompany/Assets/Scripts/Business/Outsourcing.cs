namespace PocketCompany.Business
{
    public static class Outsourcing
    {
        public const double BaseRestChance = 0.5;
        public const float MinFatigueShift = 15f;
        public const float MaxFatigueShift = 35f;
        public const float ExperiencePerHour = 0.25f;

        public static double TraitRestBonus(CharacterTrait trait)
        {
            return trait switch
            {
                CharacterTrait.Calm => 0.15,
                CharacterTrait.Friendly => 0.1,
                CharacterTrait.Grumpy => -0.15,
                CharacterTrait.Perfectionist => -0.1,
                _ => 0
            };
        }
    }
}
