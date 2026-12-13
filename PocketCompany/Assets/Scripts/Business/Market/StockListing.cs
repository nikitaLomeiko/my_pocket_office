namespace PocketCompany.Business.Market
{
    public sealed class StockListing
    {
        public StockListing(string ticker, string name, string sector, string description, float basePrice, float volatility)
        {
            Ticker = ticker;
            Name = name;
            Sector = sector;
            Description = description;
            BasePrice = basePrice;
            Volatility = volatility;
        }

        public string Ticker { get; }

        public string Name { get; }

        public string Sector { get; }

        public string Description { get; }

        public float BasePrice { get; }

        public float Volatility { get; }
    }
}
