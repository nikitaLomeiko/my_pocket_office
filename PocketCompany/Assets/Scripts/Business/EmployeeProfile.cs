namespace PocketCompany.Business
{
    public sealed class EmployeeProfile
    {
        public EmployeeProfile(
            string name,
            string role,
            Specialty specialty,
            EmployeeLevel level,
            string avatarName,
            int age,
            int experienceYears,
            CharacterTrait trait,
            string bio,
            int fatigue)
        {
            Name = name;
            Role = role;
            Specialty = specialty;
            Level = level;
            AvatarName = avatarName;
            Age = age;
            ExperienceYears = experienceYears;
            Trait = trait;
            Bio = bio;
            Fatigue = fatigue;
        }

        public string Name { get; }

        public string Role { get; }

        public Specialty Specialty { get; }

        public EmployeeLevel Level { get; }

        public string AvatarName { get; }

        public int Age { get; }

        public int ExperienceYears { get; }

        public CharacterTrait Trait { get; }

        public string Bio { get; }

        public int Fatigue { get; }
    }
}
