namespace PocketCompany.UI
{
    public static class ShopRedirect
    {
        private static bool _pending;

        public static void Request()
        {
            _pending = true;
        }

        public static bool Consume()
        {
            var pending = _pending;
            _pending = false;
            return pending;
        }

        public static void Pay(bool affordable, System.Action action)
        {
            if (affordable)
            {
                action();
            }
            else
            {
                Request();
            }
        }
    }
}
