using System.Linq;
using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class InboxTab : ITab
    {
        private const float BarHeightUnits = 4f;
        private const float RowButtonUnits = 7f;

        private static readonly Color GoodColor = new(0.36f, 0.88f, 0.54f, 1f);
        private static readonly Color BadColor = new(1f, 0.42f, 0.38f, 1f);
        private static readonly Color BillColor = new(1f, 0.84f, 0.3f, 1f);

        private int _section;

        public string Title => Loc.T("Inbox");

        public string IconName => "inbox";

        public void Draw(UiContext context)
        {
            var style = context.Style;

            DrawSections(style, context.Company);
            GUILayout.Space(style.FontSize);

            if (_section == 0)
            {
                DrawNews(style, context.Company);
            }
            else
            {
                DrawBills(style, context.Company);
            }
        }

        private void DrawSections(UiStyle style, Company company)
        {
            var height = Mathf.Round(style.FontSize * BarHeightUnits);
            var unpaid = company.UnpaidBillCount;
            var captions = new[] { Loc.T("NEWS"), unpaid > 0 ? Loc.T($"BILLS ({unpaid})") : Loc.T("BILLS") };

            GUILayout.BeginHorizontal();

            for (var i = 0; i < captions.Length; i++)
            {
                if (i > 0)
                {
                    GUILayout.Space(style.PixelScale);
                }

                if (UiButton.Flexible(captions[i], i == _section ? style.FilterSelectedButton : style.FilterButton, height))
                {
                    _section = i;
                }

                if (i == 1 && _section != 1)
                {
                    Spotlight.Mark("bills_tab", GUILayoutUtility.GetLastRect());
                }
            }

            GUILayout.EndHorizontal();
        }

        private static void DrawNews(UiStyle style, Company company)
        {
            var messages = company.Inbox.Messages;

            if (messages.Count == 0)
            {
                GUILayout.Label(Loc.T("No messages yet."), style.MutedCenteredLabel);
                return;
            }

            foreach (var message in messages)
            {
                GUILayout.BeginVertical(style.Card);
                GUILayout.BeginHorizontal();
                DrawTag(style, message.Kind);
                GUILayout.FlexibleSpace();
                GUILayout.Label(Loc.T($"Day {message.Day}, {message.Hour:00}:00"), style.SmallMutedLabel);
                GUILayout.EndHorizontal();
                GUILayout.Label(Loc.T(message.Text), style.BodyLabel);
                GUILayout.EndVertical();
                GUILayout.Space(style.FontSize * 0.4f);
            }
        }

        private static void DrawTag(UiStyle style, InboxKind kind)
        {
            var (caption, color) = kind switch
            {
                InboxKind.Good => (Loc.T("GOOD NEWS"), GoodColor),
                InboxKind.Bad => (Loc.T("WARNING"), BadColor),
                InboxKind.Bill => (Loc.T("BILL"), BillColor),
                _ => (Loc.T("INFO"), style.SmallMutedLabel.normal.textColor)
            };
            var previous = style.SmallValueLabel.normal.textColor;

            style.SmallValueLabel.normal.textColor = color;
            GUILayout.Label(caption, style.SmallValueLabel);
            style.SmallValueLabel.normal.textColor = previous;
        }

        private static void DrawBills(UiStyle style, Company company)
        {
            var unpaid = company.UnpaidBills.ToArray();
            var rowHeight = GUILayout.Height(style.FontSize * 3f);

            GUILayout.BeginVertical(style.Card);
            GUILayout.Label(Loc.T("A bill for electricity and water comes every morning."), style.SmallMutedLabel);
            GUILayout.Label(Loc.T($"{Company.PowerCutBills} unpaid bills cut the power: the team stays home until you pay."), style.SmallMutedLabel);
            GUILayout.Space(style.FontSize * 0.5f);

            var stateStyle = company.IsPowerOff ? style.WarningValueLabel : style.ValueLabel;
            GUILayout.Label(company.IsPowerOff ? Loc.T("POWER IS OFF") : Loc.T($"Unpaid: {unpaid.Length} of {Company.PowerCutBills}"), stateStyle);
            GUILayout.Label(Loc.T($"Next bill about {WorkCard.FormatMoney(company.NextBillAmount)}"), style.SmallMutedLabel);

            if (unpaid.Length > 1)
            {
                GUILayout.Space(style.FontSize * 0.5f);
                if (UiButton.Layout(Loc.T($"PAY ALL  {WorkCard.FormatMoney(company.UnpaidTotal)}"), style.Button, rowHeight))
                {
                    ShopRedirect.Pay(company.Wallet.CanAfford(CurrencyType.Dollars, company.UnpaidTotal), () => company.TryPayAllBills());
                }
            }

            GUILayout.EndVertical();
            GUILayout.Space(style.FontSize * 0.6f);

            if (company.Bills.Count == 0)
            {
                GUILayout.Label(Loc.T("No bills yet. The first one comes tomorrow morning."), style.MutedCenteredLabel);
                return;
            }

            foreach (var bill in company.Bills.Reverse())
            {
                GUILayout.BeginHorizontal(style.Card);
                GUILayout.BeginVertical();
                GUILayout.Label(Loc.T($"Electricity and water, day {bill.Day}"), style.Label);
                if (bill.IsPaid)
                {
                    GUILayout.Label(WorkCard.FormatMoney(bill.Amount), style.SmallMutedLabel);
                }
                else
                {
                    GUILayout.BeginHorizontal();
                    WorkCard.DrawMoney(style, bill.Amount);
                    GUILayout.FlexibleSpace();
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndVertical();
                GUILayout.FlexibleSpace();

                if (bill.IsPaid)
                {
                    GUILayout.Label(Loc.T("PAID"), style.SmallMutedLabel, rowHeight);
                }
                else
                {
                    var pay = UiButton.Layout(Loc.T("PAY"), style.Button, GUILayout.Width(style.FontSize * RowButtonUnits), rowHeight);
                    Spotlight.Mark("pay_button", GUILayoutUtility.GetLastRect());

                    if (pay)
                    {
                        ShopRedirect.Pay(company.Wallet.CanAfford(CurrencyType.Dollars, bill.Amount), () => company.TryPayBill(bill));
                    }
                }

                GUILayout.EndHorizontal();
                GUILayout.Space(style.FontSize * 0.4f);
            }
        }
    }
}
