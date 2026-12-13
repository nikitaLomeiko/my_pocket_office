using System;

namespace PocketCompany.Business
{
    public enum Specialty
    {
        Frontend,
        Backend,
        Designer,
        Qa,
        DevOps,
        GameDev,
        Seo,
        Manager
    }

    public static class SpecialtyNames
    {
        public static string Short(Specialty specialty)
        {
            return specialty switch
            {
                Specialty.Frontend => "Frontend",
                Specialty.Backend => "Backend",
                Specialty.Designer => "Designer",
                Specialty.Qa => "QA",
                Specialty.DevOps => "DevOps",
                Specialty.GameDev => "GameDev",
                Specialty.Seo => "SEO",
                Specialty.Manager => "Manager",
                _ => throw new ArgumentOutOfRangeException(nameof(specialty))
            };
        }

        public static string Title(Specialty specialty)
        {
            return specialty switch
            {
                Specialty.Frontend => "Frontend Developer",
                Specialty.Backend => "Backend Developer",
                Specialty.Designer => "Designer",
                Specialty.Qa => "QA Engineer",
                Specialty.DevOps => "DevOps Engineer",
                Specialty.GameDev => "Game Developer",
                Specialty.Seo => "SEO Specialist",
                Specialty.Manager => "Project Manager",
                _ => throw new ArgumentOutOfRangeException(nameof(specialty))
            };
        }
    }
}
