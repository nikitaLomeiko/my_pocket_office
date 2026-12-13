using System;
using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business.Quests;
using PocketCompany.Economy;

namespace PocketCompany.Business
{
    public sealed partial class Company
    {
        private readonly HashSet<string> _claimedQuests = new();

        public IReadOnlyCollection<string> ClaimedQuests => _claimedQuests;

        public int ClaimableQuestCount => QuestCatalog.All.Count(CanClaim);

        public bool IsClaimed(Quest quest)
        {
            return _claimedQuests.Contains(quest.Id);
        }

        public long QuestProgress(Quest quest)
        {
            return Math.Min(quest.Target, Math.Max(0, quest.Progress(this)));
        }

        public bool IsQuestDone(Quest quest)
        {
            return quest.Progress(this) >= quest.Target;
        }

        public bool CanClaim(Quest quest)
        {
            return !IsClaimed(quest) && IsQuestDone(quest);
        }

        public bool TryClaimQuest(Quest quest, out WorkResult payout)
        {
            payout = null;

            if (!CanClaim(quest))
            {
                return false;
            }

            _claimedQuests.Add(quest.Id);
            Log($"Task done: {quest.Title}. Reward {Money(quest.Money)} and {quest.Experience} XP.", InboxKind.Good);

            if (quest.Money > 0)
            {
                payout = WorkResult.ForIncome(quest.Money);
            }

            if (quest.Gold > 0)
            {
                Wallet.Add(CurrencyType.GoldCoins, quest.Gold);
            }

            if (quest.Experience > 0)
            {
                AddReputation(quest.Experience);
            }

            return true;
        }

        private void RestoreQuests(IEnumerable<string> claimed)
        {
            _claimedQuests.Clear();
            _claimedQuests.UnionWith(claimed);
        }
    }
}
