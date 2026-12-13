using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI
{
    public sealed class BankruptcyScreen
    {
        private const float CardWidthUnits = 34f;
        private const float ButtonHeightUnits = 3.2f;
        private const float ConfirmSeconds = 3f;

        private static readonly Color DimColor = new(0f, 0f, 0f, 0.7f);

        private Rect _card;
        private float _confirmTime = float.NegativeInfinity;

        public void HandleInput()
        {
            var current = Event.current;

            if ((current.isMouse || current.type == EventType.ScrollWheel) && !_card.Contains(current.mousePosition))
            {
                current.Use();
            }
        }

        public void Draw(UiContext context, System.Action openGoldShop)
        {
            var style = context.Style;
            var company = context.Company;
            var unit = style.FontSize;
            var width = Mathf.Min(unit * CardWidthUnits, Screen.width * 0.9f);
            var inner = width - style.Card.padding.horizontal;
            var gold = company.GoldToClearDebt;
            var canPay = company.Wallet.CanAfford(CurrencyType.GoldCoins, gold);
            var title = new GUIContent(Loc.T("BANKRUPTCY!"));
            var text = Loc.T($"Salaries pushed the company {WorkCard.FormatMoney(company.Debt)} into debt. The limit is {WorkCard.FormatMoney(company.DebtLimit)}. The office is frozen until you decide.");
            var titleHeight = style.Header.CalcHeight(title, inner);
            var textHeight = UiWidgets.SpacedHeight(text, style.MutedCenteredLabel, inner);
            var buttonHeight = Mathf.Round(unit * ButtonHeightUnits);
            var gap = Mathf.Round(unit * 0.8f);
            var canAd = company.CanWatchAd(Business.AdPlacement.Bankruptcy);
            var height = style.Card.padding.vertical + titleHeight + textHeight + buttonHeight * (canAd ? 3f : 2f) + gap * (canAd ? 5f : 4f);

            _card = UiWidgets.Snap(new Rect(Screen.width / 2f - width / 2f, Screen.height / 2f - height / 2f, width, height));

            var previous = GUI.color;
            GUI.color = DimColor;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = previous;

            GUI.Box(_card, GUIContent.none, style.Card);

            var x = _card.x + style.Card.padding.left;
            var y = _card.y + style.Card.padding.top;
            var centered = UiWidgets.Derive(style.Header, "center", derived => derived.alignment = TextAnchor.MiddleCenter);

            GUI.Label(new Rect(x, y, inner, titleHeight), title, centered);
            y += titleHeight + gap;
            UiWidgets.DrawSpaced(new Rect(x, y, inner, textHeight), text, style.MutedCenteredLabel);
            y += textHeight + gap;

            var payCaption = canPay
                ? Loc.T($"PAY THE DEBT  {gold}")
                : Loc.T($"GET GOLD  ({gold} needed)");

            if (UiButton.Draw(new Rect(x, y, inner, buttonHeight), new GUIContent(payCaption, style.Icon("coin_gold")), style.Button))
            {
                if (canPay)
                {
                    company.TryClearDebtWithGold();
                }
                else
                {
                    openGoldShop();
                }
            }

            y += buttonHeight + gap;

            if (canAd)
            {
                if (UiButton.Draw(new Rect(x, y, inner, buttonHeight), new GUIContent(Loc.T($"WATCH AD: DEBT + {WorkCard.FormatMoney(company.RescueCapital)} (ONCE)"), style.Icon("ad")), style.Button))
                {
                    Ads.AdService.ShowRewarded(() => company.RewardAd(Business.AdPlacement.Bankruptcy));
                }

                y += buttonHeight + gap;
            }

            var confirming = Time.unscaledTime - _confirmTime < ConfirmSeconds;

            if (UiButton.Draw(new Rect(x, y, inner, buttonHeight), confirming ? Loc.T("TAP AGAIN TO START OVER") : Loc.T("START OVER"), style.Button))
            {
                if (confirming)
                {
                    context.GameLoop.StartNewGame();
                }
                else
                {
                    _confirmTime = Time.unscaledTime;
                }
            }
        }
    }
}
