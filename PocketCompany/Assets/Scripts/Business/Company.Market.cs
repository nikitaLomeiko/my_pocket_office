using PocketCompany.Business.Market;
using PocketCompany.Economy;

namespace PocketCompany.Business
{
    public sealed partial class Company
    {
        private StockMarket _market;

        public StockMarket Market => _market ??= new StockMarket(_random.Next());

        public long StockCap => StockMarket.Cap(Level);

        public long StockRoom => System.Math.Max(0, StockCap - Market.Invested);

        public int MaxStockToBuy(Stock stock)
        {
            return Market.MaxAffordable(stock, Wallet.GetBalance(CurrencyType.Dollars), Level);
        }

        public bool TryBuyStock(Stock stock, int shares)
        {
            if (shares <= 0 || shares > MaxStockToBuy(stock))
            {
                return false;
            }

            var cost = StockMarket.BuyCost(stock, shares);

            if (!Wallet.TrySpend(CurrencyType.Dollars, cost))
            {
                return false;
            }

            stock.AddShares(shares, cost);
            Stats.StockTrades++;
            return true;
        }

        public bool TrySellStock(Stock stock, int shares)
        {
            return TrySellStock(stock, shares, out _, out _);
        }

        public bool TrySellStock(Stock stock, int shares, out long profit, out long cost)
        {
            profit = 0;
            cost = 0;

            if (shares <= 0 || shares > stock.Shares)
            {
                return false;
            }

            var income = StockMarket.SellIncome(stock, shares);
            cost = stock.RemoveShares(shares);
            profit = income - cost;

            Wallet.Add(CurrencyType.Dollars, income);
            Stats.StockTrades++;
            Stats.StockProfit += profit;
            return true;
        }

        public void TickMarket(float seconds)
        {
            Market.Tick(seconds);

            while (Market.TryTakeNews(out var news))
            {
                Notify(news, InboxKind.Info);
            }
        }
    }
}
