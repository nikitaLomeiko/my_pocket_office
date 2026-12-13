using System.Linq;

namespace PocketCompany.Business
{
    public enum OnboardingStage
    {
        Intro,
        Names,
        Tutorial,
        Done
    }

    public sealed partial class Company
    {
        public const int MaxOwnerNameLength = 20;
        public const long TutorialOrderReward = 300;
        public const long TutorialRewardMoney = 600;
        public const long TutorialRewardGold = 10;

        public OnboardingStage Onboarding { get; private set; } = OnboardingStage.Done;

        public int TutorialStep { get; private set; }

        public bool IsOnboarding => Onboarding != OnboardingStage.Done;

        public void BeginOnboarding()
        {
            Onboarding = OnboardingStage.Intro;
            TutorialStep = 0;
        }

        public void FinishIntro()
        {
            if (Onboarding == OnboardingStage.Intro)
            {
                Onboarding = OnboardingStage.Names;
            }
        }

        public bool TrySetNames(string ownerName, string companyName)
        {
            if (!Owner.TryRenameOwner(ownerName) || !Owner.TryRename(companyName))
            {
                return false;
            }

            Onboarding = OnboardingStage.Tutorial;
            TutorialStep = 0;
            return true;
        }

        public void AdvanceTutorial()
        {
            TutorialStep++;
        }

        public void FinishOnboarding()
        {
            Onboarding = OnboardingStage.Done;
        }

        public void AnnounceTutorialDone()
        {
            Log("Training complete! Your team is on the job. Check Tasks for rewards and keep an eye on fatigue.", InboxKind.Good);
            _results.Enqueue(WorkResult.ForTutorial(TutorialRewardMoney, TutorialRewardGold));
        }

        public void GrantTutorialKit()
        {
            Office.GrantItem(FurnitureCatalog.All.First(item => item.Id == FurnitureCatalog.StarterDeskId));
            Office.GrantItem(FurnitureCatalog.All.First(item => item.Id == FurnitureCatalog.ChairId));
        }

        public void AddTutorialOrder(Employee employee)
        {
            var order = new Order(
                OrderType.Development,
                "First client",
                "A neighbor wants a tiny page for his shop. A perfect first job for a new team.",
                1,
                3,
                TutorialOrderReward,
                new[] { new StaffRequirement(employee.Specialty, EmployeeLevel.Intern) });

            _availableOrders.Insert(0, order);
        }

        private void RestoreOnboarding(Save.CompanySave save)
        {
            Onboarding = (OnboardingStage)save.onboarding;
            TutorialStep = save.tutorialStep;

            Owner.ChangeAvatar(save.ownerAvatar);

            if (!string.IsNullOrEmpty(save.ownerName))
            {
                Owner.TryRenameOwner(save.ownerName);
            }
        }
    }
}
