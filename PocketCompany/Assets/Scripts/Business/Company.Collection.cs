using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business.Collection;
using PocketCompany.Economy;

namespace PocketCompany.Business
{
    public sealed partial class Company
    {
        private readonly HashSet<string> _collection = new();

        public IReadOnlyCollection<string> Collection => _collection;

        public int CollectionCount => _collection.Count;

        public long CollectionValue => CollectibleCatalog.All.Where(item => _collection.Contains(item.Id)).Sum(item => item.Price);

        public bool Owns(Collectible item)
        {
            return _collection.Contains(item.Id);
        }

        public bool TryBuyCollectible(Collectible item)
        {
            if (Owns(item) || !Wallet.TrySpend(CurrencyType.Dollars, item.Price))
            {
                return false;
            }

            _collection.Add(item.Id);
            AddReputation(item.Prestige);
            Notify($"{item.Name} joined your collection. Reputation +{item.Prestige}.", InboxKind.Good);
            return true;
        }

        private void RestoreCollection(IEnumerable<string> owned)
        {
            _collection.Clear();
            _collection.UnionWith(owned.Where(id => CollectibleCatalog.All.Any(item => item.Id == id)));
        }
    }
}
