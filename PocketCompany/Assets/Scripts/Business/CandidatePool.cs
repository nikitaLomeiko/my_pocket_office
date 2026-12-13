using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business
{
    public static class CandidatePool
    {
        public static List<Employee> Create()
        {
            return Profiles().Concat(GeneratedCandidates.All()).Select(profile => new Employee(profile)).ToList();
        }

        private static IEnumerable<EmployeeProfile> Profiles()
        {
            yield return new EmployeeProfile(
                name: "Tom Hayes",
                role: "Frontend Developer",
                specialty: Specialty.Frontend,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_01_dev_hoodie",
                age: 23,
                experienceYears: 1,
                trait: CharacterTrait.Ambitious,
                bio: "Builds landing pages fast and knows modern frameworks well. Still learns architecture and sometimes skips tests. Wants to grow into a senior role within two years.",
                fatigue: 10);

            yield return new EmployeeProfile(
                name: "Greg Morrison",
                role: "Backend Developer",
                specialty: Specialty.Backend,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_02_senior_flannel",
                age: 41,
                experienceYears: 15,
                trait: CharacterTrait.Grumpy,
                bio: "Has seen every database crash there is and fixed most of them. Writes solid, well-tested code that rarely breaks. Short temper with juniors and hates meetings.",
                fatigue: 35);

            yield return new EmployeeProfile(
                name: "Daniel Park",
                role: "Project Manager",
                specialty: Specialty.Manager,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_03_manager_tie",
                age: 32,
                experienceYears: 6,
                trait: CharacterTrait.Calm,
                bio: "Keeps deadlines under control and never raises his voice. Great at splitting big orders into small tasks. Clients love his weekly reports.",
                fatigue: 20);

            yield return new EmployeeProfile(
                name: "Maya Lind",
                role: "Designer",
                specialty: Specialty.Designer,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_04_designer_dress",
                age: 27,
                experienceYears: 4,
                trait: CharacterTrait.Perfectionist,
                bio: "Designs pixel-perfect interfaces and clean brand styles. Will redo a button ten times until it feels right. Works slower, but her designs rarely need fixes.",
                fatigue: 25);

            yield return new EmployeeProfile(
                name: "Helen Vance",
                role: "Product Manager",
                specialty: Specialty.Manager,
                level: EmployeeLevel.Lead,
                avatarName: "avatar_05_ceo_blazer",
                age: 38,
                experienceYears: 13,
                trait: CharacterTrait.Ambitious,
                bio: "Launched three startups and sold two of them. Sees the market clearly and picks profitable projects. Expects the same drive from everyone on the team.",
                fatigue: 30);

            yield return new EmployeeProfile(
                name: "Ana Silva",
                role: "QA Tester",
                specialty: Specialty.Qa,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_06_qa_sweater",
                age: 25,
                experienceYears: 2,
                trait: CharacterTrait.Perfectionist,
                bio: "Finds bugs nobody else can reproduce. Writes clear reports with steps and screenshots. Gets bored on repetitive checks without automation.",
                fatigue: 15);

            yield return new EmployeeProfile(
                name: "Irina Volkova",
                role: "DevOps Engineer",
                specialty: Specialty.DevOps,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_07_devops_turtle",
                age: 30,
                experienceYears: 7,
                trait: CharacterTrait.Calm,
                bio: "Servers stay up when she is on call. Automates deployments and cuts hosting costs. Prefers quiet nights and calm, planned releases.",
                fatigue: 40);

            yield return new EmployeeProfile(
                name: "Kenji Sato",
                role: "Intern",
                specialty: Specialty.Frontend,
                level: EmployeeLevel.Intern,
                avatarName: "avatar_08_junior_tshirt",
                age: 19,
                experienceYears: 0,
                trait: CharacterTrait.Friendly,
                bio: "Fresh out of coding school and eager to learn anything. Makes rookie mistakes but fixes them quickly. Cheap to hire and grows fast with a good mentor.",
                fatigue: 5);

            yield return new EmployeeProfile(
                name: "Lucas Berg",
                role: "Game Developer",
                specialty: Specialty.GameDev,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_09_gamer_hoodie",
                age: 22,
                experienceYears: 1,
                trait: CharacterTrait.Lazy,
                bio: "Talented game developer with a few indie titles. Needs a clear deadline to start working. At his best when the project is fun.",
                fatigue: 5);

            yield return new EmployeeProfile(
                name: "Aisha Okafor",
                role: "SEO Specialist",
                specialty: Specialty.Seo,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_10_hr_tshirt_skirt",
                age: 26,
                experienceYears: 3,
                trait: CharacterTrait.Friendly,
                bio: "Gets sites to the first page of search results. Tracks every metric and explains them simply. Also gets the whole office out to lunch together.",
                fatigue: 20);

            yield return new EmployeeProfile(
                name: "Victor Hale",
                role: "Lead Backend Engineer",
                specialty: Specialty.Backend,
                level: EmployeeLevel.Lead,
                avatarName: "avatar_11_boss_suit",
                age: 52,
                experienceYears: 26,
                trait: CharacterTrait.Calm,
                bio: "Built payment systems for three banks before going indie. Designs systems that survive Black Friday traffic. Speaks rarely, but everyone listens.",
                fatigue: 40);
            yield return new EmployeeProfile(
                name: "Leo Martins",
                role: "Frontend Intern",
                specialty: Specialty.Frontend,
                level: EmployeeLevel.Intern,
                avatarName: "avatar_12_intern_cap",
                age: 19,
                experienceYears: 0,
                trait: CharacterTrait.Friendly,
                bio: "Second-year student who builds tiny games in the browser at night. Asks a lot of questions and remembers every answer.",
                fatigue: 5);
            yield return new EmployeeProfile(
                name: "Ruby Collins",
                role: "SEO Analyst",
                specialty: Specialty.Seo,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_13_analyst_beanie",
                age: 28,
                experienceYears: 5,
                trait: CharacterTrait.Perfectionist,
                bio: "Knows every search algorithm update by heart. Turns messy traffic data into clear charts and rarely misses a keyword.",
                fatigue: 20);
            yield return new EmployeeProfile(
                name: "Marcus Bell",
                role: "Backend Developer",
                specialty: Specialty.Backend,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_14_backend_flannel",
                age: 30,
                experienceYears: 6,
                trait: CharacterTrait.Calm,
                bio: "Loves clean APIs and strong coffee. Writes documentation nobody asked for, and everybody later thanks him for it.",
                fatigue: 25);
            yield return new EmployeeProfile(
                name: "Helen Ward",
                role: "Product Manager",
                specialty: Specialty.Manager,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_15_pm_turtle",
                age: 44,
                experienceYears: 18,
                trait: CharacterTrait.Friendly,
                bio: "Shipped products at two big tech companies. Keeps a calm head when deadlines burn and protects the team from chaos.",
                fatigue: 30);
            yield return new EmployeeProfile(
                name: "Zoe Turner",
                role: "UI Designer",
                specialty: Specialty.Designer,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_16_designer_curly",
                age: 24,
                experienceYears: 2,
                trait: CharacterTrait.Ambitious,
                bio: "Draws icons and illustrations faster than anyone on the team. Wants her designs to win an award one day.",
                fatigue: 15);
            yield return new EmployeeProfile(
                name: "Oliver Stone",
                role: "QA Engineer",
                specialty: Specialty.Qa,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_17_qa_shirt_glasses",
                age: 31,
                experienceYears: 7,
                trait: CharacterTrait.Perfectionist,
                bio: "Finds bugs where nobody thinks to look. Writes tidy test plans and never lets a broken build ship.",
                fatigue: 20);
            yield return new EmployeeProfile(
                name: "Boris Petrov",
                role: "DevOps Engineer",
                specialty: Specialty.DevOps,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_18_devops_beard",
                age: 38,
                experienceYears: 14,
                trait: CharacterTrait.Grumpy,
                bio: "Automates everything he touches. Servers stay up for months, but he hates manual work and pointless meetings.",
                fatigue: 45);
            yield return new EmployeeProfile(
                name: "Kimi Sato",
                role: "Game Developer",
                specialty: Specialty.GameDev,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_19_gamedev_twin",
                age: 22,
                experienceYears: 1,
                trait: CharacterTrait.Ambitious,
                bio: "Made three small games at game jams. Dreams of building a hit mobile game and never stops prototyping.",
                fatigue: 10);
            yield return new EmployeeProfile(
                name: "Clara Reyes",
                role: "SEO Specialist",
                specialty: Specialty.Seo,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_20_seo_blazer",
                age: 29,
                experienceYears: 5,
                trait: CharacterTrait.Calm,
                bio: "Grows organic traffic slowly but surely. Speaks with clients easily and explains SEO without boring anyone.",
                fatigue: 20);
            yield return new EmployeeProfile(
                name: "Jake Rivers",
                role: "Frontend Developer",
                specialty: Specialty.Frontend,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_21_frontend_mohawk",
                age: 27,
                experienceYears: 5,
                trait: CharacterTrait.Lazy,
                bio: "Writes beautiful animations when he is in the mood. Fast when inspired, slow on Mondays.",
                fatigue: 15);
            yield return new EmployeeProfile(
                name: "Emma Lind",
                role: "QA Intern",
                specialty: Specialty.Qa,
                level: EmployeeLevel.Intern,
                avatarName: "avatar_22_intern_bob",
                age: 20,
                experienceYears: 0,
                trait: CharacterTrait.Friendly,
                bio: "Curious and careful. Clicks every button twice and writes the cutest bug reports in the office.",
                fatigue: 5);
            yield return new EmployeeProfile(
                name: "Samuel Brooks",
                role: "DevOps Lead",
                specialty: Specialty.DevOps,
                level: EmployeeLevel.Lead,
                avatarName: "avatar_23_lead_bald",
                age: 49,
                experienceYears: 24,
                trait: CharacterTrait.Calm,
                bio: "Has run infrastructure since before the cloud existed. Mentors juniors patiently and sleeps well during releases.",
                fatigue: 35);
            yield return new EmployeeProfile(
                name: "Ivy Green",
                role: "Senior Designer",
                specialty: Specialty.Designer,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_24_designer_bun_dress",
                age: 35,
                experienceYears: 12,
                trait: CharacterTrait.Perfectionist,
                bio: "Creates design systems that the whole team loves to use. Every pixel has a reason in her mockups.",
                fatigue: 30);
            yield return new EmployeeProfile(
                name: "Ryan Cole",
                role: "Backend Developer",
                specialty: Specialty.Backend,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_25_backend_long_hoodie",
                age: 23,
                experienceYears: 1,
                trait: CharacterTrait.Lazy,
                bio: "Knows databases well for his age, but needs a push to finish tasks. Brilliant when the problem is interesting.",
                fatigue: 10);
            yield return new EmployeeProfile(
                name: "Nadia Khan",
                role: "Project Manager",
                specialty: Specialty.Manager,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_26_manager_shirt",
                age: 33,
                experienceYears: 8,
                trait: CharacterTrait.Friendly,
                bio: "Keeps every task on the board and every client happy. Great at planning sprints and solving team conflicts.",
                fatigue: 25);
            yield return new EmployeeProfile(
                name: "Pete Walsh",
                role: "Game Developer",
                specialty: Specialty.GameDev,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_27_gamedev_cap",
                age: 29,
                experienceYears: 6,
                trait: CharacterTrait.Friendly,
                bio: "Works on game physics and tools. Plays every game the team makes and gives honest feedback.",
                fatigue: 20);
            yield return new EmployeeProfile(
                name: "Liam Foster",
                role: "Senior Frontend Developer",
                specialty: Specialty.Frontend,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_28_frontend_curly_glasses",
                age: 34,
                experienceYears: 11,
                trait: CharacterTrait.Ambitious,
                bio: "Builds fast, accessible interfaces and reviews code with care. Wants to lead a frontend team soon.",
                fatigue: 30);
            yield return new EmployeeProfile(
                name: "Maya Johnson",
                role: "QA Engineer",
                specialty: Specialty.Qa,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_29_qa_afro_hoodie",
                age: 25,
                experienceYears: 2,
                trait: CharacterTrait.Calm,
                bio: "Tests with music in her headphones and a smile. Patient with flaky tests and kind in bug reports.",
                fatigue: 15);
            yield return new EmployeeProfile(
                name: "Noah Kim",
                role: "SEO Intern",
                specialty: Specialty.Seo,
                level: EmployeeLevel.Intern,
                avatarName: "avatar_30_seo_beanie",
                age: 19,
                experienceYears: 0,
                trait: CharacterTrait.Ambitious,
                bio: "Runs his own blog about games and knows how to make it rank. Hungry to learn real SEO.",
                fatigue: 5);

            yield return new EmployeeProfile(
                name: "Max Fischer",
                role: "Frontend Developer",
                specialty: Specialty.Frontend,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_31_frontend_spiky",
                age: 24,
                experienceYears: 2,
                trait: CharacterTrait.Ambitious,
                bio: "Learns a new framework every month and builds side projects on weekends. Wants to become the go-to React expert.",
                fatigue: 10);
            yield return new EmployeeProfile(
                name: "Lily Evans",
                role: "Graphic Designer",
                specialty: Specialty.Designer,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_32_designer_braid",
                age: 28,
                experienceYears: 6,
                trait: CharacterTrait.Friendly,
                bio: "Designs logos and posters with a warm, playful style. Always ready to help teammates with a quick sketch.",
                fatigue: 20);
            yield return new EmployeeProfile(
                name: "Hugo Silva",
                role: "Backend Developer",
                specialty: Specialty.Backend,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_33_backend_polo",
                age: 39,
                experienceYears: 15,
                trait: CharacterTrait.Calm,
                bio: "Writes boring code on purpose: simple, readable and fast. Production incidents somehow never happen on his services.",
                fatigue: 30);
            yield return new EmployeeProfile(
                name: "Amara Diallo",
                role: "QA Engineer",
                specialty: Specialty.Qa,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_34_qa_braid_hoodie",
                age: 27,
                experienceYears: 5,
                trait: CharacterTrait.Perfectionist,
                bio: "Automates test suites and hunts flaky tests. Every release she signs off ships without surprises.",
                fatigue: 20);
            yield return new EmployeeProfile(
                name: "Kenji Mori",
                role: "DevOps Engineer",
                specialty: Specialty.DevOps,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_35_devops_spiky",
                age: 30,
                experienceYears: 6,
                trait: CharacterTrait.Lazy,
                bio: "Writes scripts so he never has to do the same thing twice. Quiet, efficient and a bit slow to reply on chat.",
                fatigue: 15);
            yield return new EmployeeProfile(
                name: "Sophie Laurent",
                role: "Product Manager",
                specialty: Specialty.Manager,
                level: EmployeeLevel.Lead,
                avatarName: "avatar_36_manager_bun_blazer",
                age: 42,
                experienceYears: 19,
                trait: CharacterTrait.Ambitious,
                bio: "Turned two startups into profitable products. Sets bold goals and pushes the team to reach them.",
                fatigue: 35);
            yield return new EmployeeProfile(
                name: "Andre Lopez",
                role: "Game Developer",
                specialty: Specialty.GameDev,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_37_gamedev_curly_hoodie",
                age: 26,
                experienceYears: 4,
                trait: CharacterTrait.Friendly,
                bio: "Makes game levels that players never forget. Brings snacks to every playtest and laughs the loudest.",
                fatigue: 20);
            yield return new EmployeeProfile(
                name: "Priya Nair",
                role: "SEO Specialist",
                specialty: Specialty.Seo,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_38_seo_glasses_polo",
                age: 36,
                experienceYears: 12,
                trait: CharacterTrait.Calm,
                bio: "Has ranked hundreds of sites on the first page. Explains complex SEO with simple drawings.",
                fatigue: 25);
            yield return new EmployeeProfile(
                name: "Finn Murphy",
                role: "Frontend Intern",
                specialty: Specialty.Frontend,
                level: EmployeeLevel.Intern,
                avatarName: "avatar_39_intern_spiky_tshirt",
                age: 18,
                experienceYears: 0,
                trait: CharacterTrait.Ambitious,
                bio: "Self-taught coder who built his first website at twelve. Fast learner who sometimes rushes too much.",
                fatigue: 5);
            yield return new EmployeeProfile(
                name: "Grace Whitman",
                role: "Design Lead",
                specialty: Specialty.Designer,
                level: EmployeeLevel.Lead,
                avatarName: "avatar_40_lead_silver_bob",
                age: 50,
                experienceYears: 27,
                trait: CharacterTrait.Perfectionist,
                bio: "Led design teams for famous brands. Small details matter to her, and her reviews make everyone better.",
                fatigue: 35);
            yield return new EmployeeProfile(
                name: "Erik Larsen",
                role: "Backend Developer",
                specialty: Specialty.Backend,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_41_backend_beard_flannel",
                age: 33,
                experienceYears: 8,
                trait: CharacterTrait.Grumpy,
                bio: "Loves Linux, hates bloat. Rewrites slow queries in his head while everyone else is still reading the logs.",
                fatigue: 30);
            yield return new EmployeeProfile(
                name: "Mia Hoffmann",
                role: "UI Designer",
                specialty: Specialty.Designer,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_42_designer_twin_dress",
                age: 21,
                experienceYears: 1,
                trait: CharacterTrait.Friendly,
                bio: "Fresh from design school with a portfolio full of bright, cheerful apps. Loves pastel colors.",
                fatigue: 10);
            yield return new EmployeeProfile(
                name: "Daniel Osei",
                role: "QA Engineer",
                specialty: Specialty.Qa,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_43_qa_cap_polo",
                age: 37,
                experienceYears: 13,
                trait: CharacterTrait.Calm,
                bio: "Built QA processes for big mobile apps. Nothing gets past his checklists, and he never panics.",
                fatigue: 25);
            yield return new EmployeeProfile(
                name: "Yuna Choi",
                role: "DevOps Engineer",
                specialty: Specialty.DevOps,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_44_devops_pony_hoodie",
                age: 24,
                experienceYears: 2,
                trait: CharacterTrait.Ambitious,
                bio: "Loves containers and dashboards. Already automated the coffee machine schedule at her last job.",
                fatigue: 10);
            yield return new EmployeeProfile(
                name: "Jamal Carter",
                role: "Project Manager",
                specialty: Specialty.Manager,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_45_manager_afro_shirt",
                age: 34,
                experienceYears: 9,
                trait: CharacterTrait.Friendly,
                bio: "Makes sure meetings are short and tasks are clear. The team trusts him to keep clients happy.",
                fatigue: 20);
            yield return new EmployeeProfile(
                name: "Alex Rivera",
                role: "Game Developer",
                specialty: Specialty.GameDev,
                level: EmployeeLevel.Senior,
                avatarName: "avatar_46_gamedev_mohawk_flannel",
                age: 32,
                experienceYears: 10,
                trait: CharacterTrait.Ambitious,
                bio: "Shipped five indie games and one viral hit. Dreams big and codes fast, sometimes too fast.",
                fatigue: 30);
            yield return new EmployeeProfile(
                name: "Olivia Hart",
                role: "SEO Analyst",
                specialty: Specialty.Seo,
                level: EmployeeLevel.Junior,
                avatarName: "avatar_47_seo_curly_sweater",
                age: 25,
                experienceYears: 2,
                trait: CharacterTrait.Perfectionist,
                bio: "Checks every page for broken links and slow images. Keeps a spreadsheet for absolutely everything.",
                fatigue: 15);
            yield return new EmployeeProfile(
                name: "Chloe Martin",
                role: "Frontend Developer",
                specialty: Specialty.Frontend,
                level: EmployeeLevel.Middle,
                avatarName: "avatar_48_frontend_beanie_hoodie",
                age: 28,
                experienceYears: 5,
                trait: CharacterTrait.Lazy,
                bio: "Builds clean interfaces with almost no bugs. Works best late at night with lo-fi music.",
                fatigue: 15);
            yield return new EmployeeProfile(
                name: "Sara Novak",
                role: "QA Intern",
                specialty: Specialty.Qa,
                level: EmployeeLevel.Intern,
                avatarName: "avatar_49_intern_braid_tshirt",
                age: 19,
                experienceYears: 0,
                trait: CharacterTrait.Friendly,
                bio: "Plays every game and app she can find and loves breaking them. Eager to learn test automation.",
                fatigue: 5);
            yield return new EmployeeProfile(
                name: "Robert Grant",
                role: "Engineering Lead",
                specialty: Specialty.Backend,
                level: EmployeeLevel.Lead,
                avatarName: "avatar_50_lead_beard_shirt",
                age: 55,
                experienceYears: 30,
                trait: CharacterTrait.Grumpy,
                bio: "Wrote code before the internet was cool. Brilliant architect with zero patience for sloppy pull requests.",
                fatigue: 45);
        }
    }
}
