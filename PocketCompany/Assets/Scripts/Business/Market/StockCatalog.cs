using System.Collections.Generic;

namespace PocketCompany.Business.Market
{
    public static class StockCatalog
    {
        private const string Tech = "Tech";
        private const string Games = "Games";
        private const string Food = "Food";
        private const string Energy = "Energy";
        private const string Space = "Space";
        private const string Finance = "Finance";
        private const string Retail = "Retail";
        private const string Transport = "Transport";
        private const string Health = "Health";
        private const string Media = "Media";

        public static readonly IReadOnlyList<StockListing> All = new[]
        {
            new StockListing("PKL", "Pixel Pickle Labs", Games, "Makes cozy pixel games about pickled vegetables.", 24f, 0.016f),
            new StockListing("QPIE", "Quantum Pie", Tech, "Claims its pies are baked by a quantum computer.", 180f, 0.02f),
            new StockListing("CCTS", "Cloudy Cactus", Tech, "Cloud hosting that never needs watering.", 95f, 0.011f),
            new StockListing("BNBT", "Banana Byte", Tech, "Laptops shaped like bananas. Weirdly popular.", 42f, 0.014f),
            new StockListing("RSTR", "Rusty Rocket", Space, "Cheap rockets. Most of them land in one piece.", 310f, 0.024f),
            new StockListing("MNDL", "Moon Noodle", Food, "Instant noodles for astronauts and students.", 18f, 0.009f),
            new StockListing("SLTH", "Sleepy Sloth", Retail, "Mattresses so soft that buyers forget to pay.", 56f, 0.008f),
            new StockListing("TRTL", "Turbo Turtle", Transport, "Delivery service. Slow start, fast finish.", 33f, 0.01f),
            new StockListing("LAVA", "Lava Lamp Energy", Energy, "Turns lava lamps into a power plant.", 120f, 0.017f),
            new StockListing("MGOT", "Mega Goat Software", Tech, "Office software with a goat as the mascot.", 210f, 0.012f),
            new StockListing("CRSP", "Crispy Cloud", Food, "Chips that taste like rain. Nobody knows how.", 12f, 0.013f),
            new StockListing("NRWL", "Neon Narwhal", Media, "A streaming service for glowing sea documentaries.", 75f, 0.015f),
            new StockListing("WFLW", "Waffle Works", Food, "Waffles with a monthly subscription.", 28f, 0.007f),
            new StockListing("PPBK", "Purple Penguin Bank", Finance, "A bank for people who love the cold.", 150f, 0.008f),
            new StockListing("SNAL", "Solar Snail", Energy, "Solar panels that slowly crawl after the sun.", 64f, 0.012f),
            new StockListing("HMST", "Happy Hamster Pets", Retail, "Wheels, snacks and tiny hats for hamsters.", 21f, 0.01f),
            new StockListing("DDRN", "Doodle Drone", Tech, "Drones that draw pictures in the sky.", 88f, 0.019f),
            new StockListing("BBTK", "Bubble Tea Kingdom", Food, "Bubble tea in every corner of the city.", 37f, 0.011f),
            new StockListing("IOWL", "Iron Owl Security", Tech, "Watches your servers at night.", 140f, 0.01f),
            new StockListing("FIZZ", "Fizzy Fox Drinks", Food, "Soda with very loud bubbles.", 16f, 0.012f),
            new StockListing("CSMC", "Cosmic Carrot", Space, "Wants to grow carrots on Mars.", 260f, 0.026f),
            new StockListing("LLMA", "Laser Llama", Tech, "Laser printers with a stubborn attitude.", 48f, 0.013f),
            new StockListing("PPLA", "Paper Plane Air", Transport, "A tiny airline with origami seats.", 67f, 0.016f),
            new StockListing("MNGO", "Mint Mango Health", Health, "Vitamins that taste like a vacation.", 82f, 0.009f),
            new StockListing("VLCN", "Velvet Volcano", Energy, "Geothermal power with a fancy logo.", 175f, 0.018f),
            new StockListing("RBRD", "Robo Radish", Tech, "Farming robots that talk to plants.", 59f, 0.017f),
            new StockListing("TNDO", "Tiny Tornado Wind", Energy, "Pocket wind turbines for balconies.", 26f, 0.015f),
            new StockListing("GUMY", "Gummy Giraffe", Food, "Very tall gummy candies.", 14f, 0.01f),
            new StockListing("SSPN", "Silver Spoon Dining", Food, "Fancy restaurants for fancy people.", 230f, 0.007f),
            new StockListing("CSQL", "Cyber Squirrel", Tech, "Stores your data in many small nuts.", 112f, 0.021f),
            new StockListing("PLPX", "Polar Pixel Studios", Games, "Makes snowy adventure games.", 71f, 0.018f),
            new StockListing("TTST", "Thunder Toast", Food, "A toaster that makes toast in one second.", 39f, 0.012f),
            new StockListing("GLTC", "Glitch Garden", Games, "A game where the bugs are features.", 19f, 0.022f),
            new StockListing("HIVE", "Honey Hive Finance", Finance, "Savings accounts as sweet as honey.", 96f, 0.009f),
            new StockListing("JLJT", "Jelly Jet", Transport, "Soft electric scooters for the whole city.", 44f, 0.016f),
            new StockListing("ZEBR", "Zen Zebra Yoga", Health, "Yoga studios with striped mats.", 31f, 0.008f),
            new StockListing("MFFN", "Mighty Muffin", Food, "Muffins with extra protein for coders.", 22f, 0.009f),
            new StockListing("ORBT", "Orbit Otter", Space, "Satellites that hold hands in orbit.", 340f, 0.02f),
            new StockListing("CCCL", "Cotton Candy Cloud", Tech, "A pink cloud storage for photos.", 53f, 0.014f),
            new StockListing("SNAK", "Sneaky Snake VPN", Tech, "Hides your traffic in the tall grass.", 62f, 0.015f),
            new StockListing("BRCL", "Brave Broccoli", Health, "Healthy food delivery for brave eaters.", 27f, 0.011f),
            new StockListing("RRBT", "Retro Robot Toys", Retail, "Wind-up robots for grown-up kids.", 35f, 0.012f),
            new StockListing("PYRM", "Pocket Pyramid", Finance, "An investment fund. Totally not a pyramid.", 9f, 0.028f),
            new StockListing("WBLW", "Wobbly Whale Media", Media, "News about the ocean, told by whales.", 46f, 0.013f),
            new StockListing("SOCK", "Starry Sock Co", Retail, "Socks with constellations. Never lost in pairs.", 15f, 0.009f),
            new StockListing("ECHO", "Echo Elephant Audio", Media, "Headphones with a very long memory.", 128f, 0.012f),
            new StockListing("CMET", "Crunchy Comet", Space, "Space tourism with snacks included.", 190f, 0.023f),
            new StockListing("LCKY", "Lucky Lemon Bet", Finance, "An online lottery with sour odds.", 11f, 0.025f),
            new StockListing("SPRW", "Snowy Sparrow Mail", Transport, "Mail delivered by friendly birds and trucks.", 29f, 0.008f),
            new StockListing("ATAV", "Atomic Avocado", Energy, "A small reactor shaped like an avocado.", 260f, 0.019f)
        };
    }
}
