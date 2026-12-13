using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class OrdersView
    {
        public void Draw(UiContext context)
        {
            var style = context.Style;
            var company = context.Company;
            GUILayout.BeginHorizontal();
            GUILayout.Label(Loc.T($"New orders every day at {Company.DailyRefreshHour:00}:00."), style.SmallMutedLabel, GUILayout.ExpandWidth(true));
            if (company.CanWatchAd(AdPlacement.RefreshOrders)
                && UiButton.Layout(new GUIContent(Loc.T($"NEW FOR AD ({company.AdsLeft(AdPlacement.RefreshOrders)})"), style.Icon("ad")), style.Button, GUILayout.Width(style.FontSize * 14f), GUILayout.Height(style.FontSize * 3f)))
            {
                Ads.AdService.ShowRewarded(() => company.RewardAd(AdPlacement.RefreshOrders));
            }

            GUILayout.Space(style.FontSize * 0.4f);

            if (UiButton.Layout(new GUIContent(Loc.T($"NEW  {Company.RefreshGold}"), style.Icon("coin_gold")), style.Button, GUILayout.Width(style.FontSize * 9f), GUILayout.Height(style.FontSize * 3f)))
            {
                ShopRedirect.Pay(company.Wallet.CanAfford(Economy.CurrencyType.GoldCoins, Company.RefreshGold), () => company.TryRefreshOrders());
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(style.FontSize * 0.5f);

            var orders = company.ActiveOrders.Concat(company.AvailableOrders).ToArray();

            if (orders.Length == 0)
            {
                GUILayout.Label(Loc.T("No orders right now. Clients will call soon."), style.MutedCenteredLabel);
                return;
            }

            foreach (var order in orders)
            {
                DrawOrder(context, order);
            }
        }

        private static void DrawOrder(UiContext context, Order order)
        {
            var style = context.Style;

            WorkCard.Draw(
                context,
                OrderTypeInfo.IconName(order.Type),
                Loc.T(order.Title),
                Caption(order),
                Description(order),
                order.Requirements,
                width => DrawAction(context, order, width),
                () =>
                {
                    WorkCard.DrawDifficulty(style, order.Difficulty);
                    WorkCard.DrawDuration(context, order);
                },
                () => WorkCard.DrawBigValue(style, "money", WorkCard.FormatMoney(order.Reward)));
        }

        private static string Caption(Order order)
        {
            var caption = Loc.T(OrderTypeInfo.Caption(order.Type));

            switch (order.Perk)
            {
                case OrderPerk.Vip:
                    return caption + " - " + Loc.T("VIP client");
                case OrderPerk.Rush when order.IsLate:
                    return caption + " - " + Loc.T("Deadline missed");
                case OrderPerk.Rush when order.IsInProgress:
                    return caption + " - " + Loc.T($"Deadline in {order.HoursLeft} h");
                case OrderPerk.Rush:
                    return caption + " - " + Loc.T("Urgent");
                default:
                    return caption;
            }
        }

        private static string Description(Order order)
        {
            var text = Loc.T(order.Description);

            return order.Perk switch
            {
                OrderPerk.Vip => text + " " + Loc.T("VIP client: pays 50% more and gives double reputation."),
                OrderPerk.Rush => text + " " + Loc.T($"Urgent: pays 35% more, but finish within {order.DeadlineHours} work hours or lose 40% of the reward."),
                _ => text
            };
        }

        private static void DrawAction(UiContext context, Order order, float width)
        {
            if (order.IsInProgress)
            {
                WorkCard.DrawProgress(context, order, width);
                return;
            }

            var canStaff = context.Company.CanStaff(order);

            var open = context.Company.IsOfficeOpen;
            var clicked = WorkCard.ActionButton(context.Style, !open ? Loc.T("CLOSED") : canStaff ? Loc.T("TAKE") : Loc.T("NO STAFF"), open && canStaff, width);

            if (!canStaff)
            {
                WorkCard.DrawMissing(context, order, width);
            }

            if (order.Title == "First client")
            {
                Spotlight.Mark("take_button", GUILayoutUtility.GetLastRect());
            }

            if (clicked)
            {
                context.Company.TryAccept(order);
            }
        }
    }
}
