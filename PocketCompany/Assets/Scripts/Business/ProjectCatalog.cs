using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business
{
    public static class ProjectCatalog
    {
        private const string WebIcon = "project_web";
        private const string MobileIcon = "project_mobile";
        private const string DesktopIcon = "project_desktop";
        private const string GameIcon = "project_game";
        private const string SoftwareIcon = "project_software";
        private const string AddonIcon = "project_addon";
        private const string SystemIcon = "project_os";

        public static List<Project> CreateAll()
        {
            return Definitions().OrderBy(project => project.RequiredReputation).ToList();
        }

        private static IEnumerable<Project> Definitions()
        {
            yield return new Project(
                ProjectType.Landing,
                "Landing page",
                "A one-page promo site for the studio. Cheap to build and brings a few paid leads.",
                WebIcon,
                effortHours: 16,
                requiredReputation: 0,
                hourlyIncome: 7,
                Team((Specialty.Frontend, EmployeeLevel.Intern)));

            yield return new Project(
                ProjectType.CompanyWebsite,
                "Company website",
                "A full site with portfolio, team and contacts. Brings paid leads every hour.",
                WebIcon,
                effortHours: 64,
                requiredReputation: 10,
                hourlyIncome: 21,
                Team((Specialty.Frontend, EmployeeLevel.Junior), (Specialty.Designer, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.Addon,
                "Browser add-on",
                "A small add-on for a popular browser. Sold in the extension store.",
                AddonIcon,
                effortHours: 40,
                requiredReputation: 0,
                hourlyIncome: 17,
                Team((Specialty.Frontend, EmployeeLevel.Junior)));

            yield return new Project(
                ProjectType.WebProcessApp,
                "Process automation web app",
                "A web service that automates paperwork for small businesses. Paid by subscription.",
                WebIcon,
                effortHours: 140,
                requiredReputation: 25,
                hourlyIncome: 47,
                Team((Specialty.Backend, EmployeeLevel.Middle), (Specialty.Frontend, EmployeeLevel.Junior)));

            yield return new Project(
                ProjectType.Software,
                "Utility software",
                "A handy tool for everyday tasks. Sold as a one-time license.",
                SoftwareIcon,
                effortHours: 180,
                requiredReputation: 40,
                hourlyIncome: 66,
                Team((Specialty.Backend, EmployeeLevel.Middle), (Specialty.Qa, EmployeeLevel.Junior)));

            yield return new Project(
                ProjectType.WebShop,
                "Web shop",
                "An online store of our own. Earns from every sale.",
                WebIcon,
                effortHours: 220,
                requiredReputation: 60,
                hourlyIncome: 67,
                Team(
                    (Specialty.Backend, EmployeeLevel.Middle),
                    (Specialty.Frontend, EmployeeLevel.Junior),
                    (Specialty.Designer, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.Game2D,
                "2D game",
                "A cozy pixel game for phones and PC. Sales and in-game purchases.",
                GameIcon,
                effortHours: 300,
                requiredReputation: 100,
                hourlyIncome: 92,
                Team((Specialty.GameDev, EmployeeLevel.Junior), (Specialty.Designer, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.MobileProcessApp,
                "Process automation mobile app",
                "A mobile app for field teams: tasks, reports and photos on the go.",
                MobileIcon,
                effortHours: 260,
                requiredReputation: 80,
                hourlyIncome: 79,
                Team((Specialty.Frontend, EmployeeLevel.Middle), (Specialty.Backend, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.DesktopProcessApp,
                "Process automation desktop app",
                "A desktop app for offices that still love big screens and spreadsheets.",
                DesktopIcon,
                effortHours: 320,
                requiredReputation: 120,
                hourlyIncome: 98,
                Team((Specialty.Backend, EmployeeLevel.Middle), (Specialty.Frontend, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.MobileShop,
                "Mobile shop",
                "A shopping app with push offers. Earns from sales on phones.",
                MobileIcon,
                effortHours: 360,
                requiredReputation: 150,
                hourlyIncome: 142,
                Team(
                    (Specialty.Frontend, EmployeeLevel.Middle),
                    (Specialty.Backend, EmployeeLevel.Middle),
                    (Specialty.Designer, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.WebPlatform,
                "Web platform",
                "A marketplace where other companies sell their services. Takes a fee from each deal.",
                WebIcon,
                effortHours: 480,
                requiredReputation: 220,
                hourlyIncome: 190,
                Team(
                    (Specialty.Backend, EmployeeLevel.Senior),
                    (Specialty.Frontend, EmployeeLevel.Middle),
                    (Specialty.DevOps, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.MobilePlatform,
                "Mobile platform",
                "A mobile marketplace that connects clients and contractors.",
                MobileIcon,
                effortHours: 560,
                requiredReputation: 280,
                hourlyIncome: 222,
                Team(
                    (Specialty.Backend, EmployeeLevel.Senior),
                    (Specialty.Frontend, EmployeeLevel.Middle),
                    (Specialty.DevOps, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.DesktopPlatform,
                "Desktop platform",
                "A desktop hub for plugins and tools made by other developers.",
                DesktopIcon,
                effortHours: 620,
                requiredReputation: 340,
                hourlyIncome: 245,
                Team(
                    (Specialty.Backend, EmployeeLevel.Senior),
                    (Specialty.Frontend, EmployeeLevel.Middle),
                    (Specialty.Qa, EmployeeLevel.Junior)));

            yield return new Project(
                ProjectType.SocialNetwork,
                "Social network",
                "Our own social network. Earns from ads and premium accounts.",
                WebIcon,
                effortHours: 720,
                requiredReputation: 400,
                hourlyIncome: 285,
                Team(
                    (Specialty.Backend, EmployeeLevel.Senior),
                    (Specialty.Frontend, EmployeeLevel.Middle),
                    (Specialty.Designer, EmployeeLevel.Middle),
                    (Specialty.DevOps, EmployeeLevel.Middle)));

            yield return new Project(
                ProjectType.MobileSocialApp,
                "Social network mobile app",
                "A mobile client for our social network. Ads and premium accounts.",
                MobileIcon,
                effortHours: 800,
                requiredReputation: 500,
                hourlyIncome: 375,
                Team(
                    (Specialty.Frontend, EmployeeLevel.Middle),
                    (Specialty.Backend, EmployeeLevel.Senior),
                    (Specialty.Designer, EmployeeLevel.Middle),
                    (Specialty.Qa, EmployeeLevel.Junior)));

            yield return new Project(
                ProjectType.Game3D,
                "3D game",
                "A big 3D game for PC and consoles. Risky, expensive and very profitable.",
                GameIcon,
                effortHours: 960,
                requiredReputation: 650,
                hourlyIncome: 450,
                Team(
                    (Specialty.GameDev, EmployeeLevel.Junior),
                    (Specialty.Designer, EmployeeLevel.Middle),
                    (Specialty.Backend, EmployeeLevel.Senior),
                    (Specialty.Qa, EmployeeLevel.Junior)));

            yield return new Project(
                ProjectType.OperatingSystem,
                "Operating system",
                "Our own operating system. Huge effort, but licenses pay off for years.",
                SystemIcon,
                effortHours: 1600,
                requiredReputation: 900,
                hourlyIncome: 750,
                Team(
                    (Specialty.Backend, EmployeeLevel.Senior),
                    (Specialty.DevOps, EmployeeLevel.Middle),
                    (Specialty.Qa, EmployeeLevel.Junior),
                    (Specialty.Manager, EmployeeLevel.Lead)));
        }

        private static StaffRequirement[] Team(params (Specialty Specialty, EmployeeLevel Level)[] members)
        {
            return members.Select(member => new StaffRequirement(member.Specialty, member.Level)).ToArray();
        }
    }
}
