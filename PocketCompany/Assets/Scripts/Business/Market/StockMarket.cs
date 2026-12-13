using System;
using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business.Market
{
    public sealed class StockMarket
    {
        public const float SecondsPerTick = 1f;
        public const float FeeShare = 0.01f;
        public const long BaseCap = 1000;
        public const long CapPerLevel = 1000;
        private const double CapGrowth = 1.5;

        private const float TrendShare = 0.2f;
        private const float Reversion = 0.003f;
        private const int MinTrendTicks = 15;
        private const int MaxTrendTicks = 90;
        private const double JumpChance = 0.002;
        private const float MinJump = 0.1f;
        private const float MaxJump = 0.35f;
        private const float MinPrice = 0.5f;

        private readonly Random _random;
        private readonly Queue<string> _news = new();
        private float _clock;

        public StockMarket(int seed)
        {
            _random = new Random(seed);
            Stocks = StockCatalog.All.Select(listing => new Stock(listing)).ToList();

            foreach (var stock in Stocks)
            {
                stock.SetPrice(stock.Listing.BasePrice * (0.8f + (float)_random.NextDouble() * 0.4f));
            }

            for (var i = 0; i < Stock.HistoryLength; i++)
            {
                Step();
            }

            _news.Clear();
        }

        public IReadOnlyList<Stock> Stocks { get; }

        public long Invested => Stocks.Sum(stock => stock.Cost);

        public long PortfolioValue => Stocks.Sum(stock => stock.Value);

        public static long Cap(int level)
        {
            var raw = BaseCap + CapPerLevel * Math.Pow(Math.Max(1, level), CapGrowth);
            return (long)Math.Round(raw / 500.0) * 500;
        }

        public static long BuyCost(Stock stock, int shares)
        {
            return (long)Math.Ceiling(stock.Price * shares * (1f + FeeShare));
        }

        public static long SellIncome(Stock stock, int shares)
        {
            return (long)Math.Floor(stock.Price * shares * (1f - FeeShare));
        }

        public int MaxAffordable(Stock stock, long money, int level)
        {
            var room = Math.Min(money, Cap(level) - Invested);
            return room <= 0 ? 0 : (int)Math.Floor(room / (stock.Price * (1f + FeeShare)));
        }

        public bool TryTakeNews(out string message)
        {
            return _news.TryDequeue(out message);
        }

        public void Tick(float seconds)
        {
            _clock += seconds;

            while (_clock >= SecondsPerTick)
            {
                _clock -= SecondsPerTick;
                Step();
            }
        }

        private void Step()
        {
            foreach (var stock in Stocks)
            {
                Step(stock);
            }
        }

        private void Step(Stock stock)
        {
            if (stock.TrendLeft <= 0)
            {
                stock.Trend = _random.Next(4) switch
                {
                    0 => -1,
                    3 => 1,
                    _ => 0
                };
                stock.TrendLeft = _random.Next(MinTrendTicks, MaxTrendTicks + 1);
            }

            stock.TrendLeft--;

            var sigma = stock.Listing.Volatility;
            var drift = stock.Trend * TrendShare * sigma - Reversion * (float)Math.Log(stock.Price / stock.Listing.BasePrice);

            if (_random.NextDouble() < JumpChance)
            {
                var jump = MinJump + (float)_random.NextDouble() * (MaxJump - MinJump);
                var up = _random.Next(2) == 0;
                drift += up ? jump : -jump;

                if (stock.Shares > 0)
                {
                    _news.Enqueue(up
                        ? $"{stock.Listing.Name} shares jump after great news!"
                        : $"{stock.Listing.Name} shares crash after bad news!");
                }
            }

            var price = stock.Price * (float)Math.Exp(drift + sigma * Gaussian() - sigma * sigma / 2f);
            stock.SetPrice(Math.Max(MinPrice, price));
        }

        private float Gaussian()
        {
            var u1 = 1.0 - _random.NextDouble();
            var u2 = _random.NextDouble();
            return (float)(Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2));
        }
    }
}
