using System;
using System.Collections.Generic;

namespace PocketCompany.Business.Market
{
    public sealed class Stock
    {
        public const int HistoryLength = 120;

        private readonly List<float> _history = new();

        public Stock(StockListing listing)
        {
            Listing = listing;
            Price = listing.BasePrice;
        }

        public StockListing Listing { get; }

        public float Price { get; private set; }

        public IReadOnlyList<float> History => _history;

        public int Shares { get; private set; }

        public long Cost { get; private set; }

        public int Trend { get; set; }

        public int TrendLeft { get; set; }

        public int BuyAge { get; private set; } = -1;

        public float AveragePrice => Shares == 0 ? 0f : Cost / (float)Shares;

        public float ChangeRatio => _history.Count == 0 ? 0f : Price / _history[0] - 1f;

        public long Value => (long)Math.Floor(Shares * Price);

        public void SetPrice(float price)
        {
            Price = price;
            _history.Add(price);

            if (BuyAge >= 0)
            {
                BuyAge++;
            }

            if (_history.Count > HistoryLength)
            {
                _history.RemoveAt(0);
            }
        }

        public void AddShares(int shares, long cost)
        {
            Shares += shares;
            Cost += cost;
            BuyAge = 0;
        }

        public long RemoveShares(int shares)
        {
            var removed = Shares == 0 ? 0L : (long)Math.Round(Cost * (shares / (double)Shares));
            Shares -= shares;
            Cost = Shares == 0 ? 0L : Cost - removed;

            if (Shares == 0)
            {
                BuyAge = -1;
            }

            return removed;
        }

        public void Restore(float price, IEnumerable<float> history, int shares, long cost, int trend, int trendLeft, int buyAge)
        {
            Price = price > 0f ? price : Listing.BasePrice;
            _history.Clear();
            _history.AddRange(history);
            Shares = Math.Max(0, shares);
            Cost = Math.Max(0, cost);
            Trend = trend;
            TrendLeft = trendLeft;
            BuyAge = Shares > 0 ? buyAge : -1;
        }
    }
}
