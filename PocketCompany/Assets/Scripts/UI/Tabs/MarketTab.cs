using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Business.Market;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class MarketTab : IPanelTab
    {
        private const float HeaderUnits = 4f;
        private const float GapUnits = 0.6f;
        private const float ListShare = 0.42f;
        private const float RowUnits = 4.2f;
        private const float SparkUnits = 6f;
        private const float ChartUnits = 14f;
        private const float LineUnits = 0.18f;
        private const float ButtonUnits = 3f;

        private static readonly Color UpColor = new(0.42f, 0.9f, 0.5f, 1f);
        private static readonly Color DownColor = new(1f, 0.45f, 0.42f, 1f);
        private static readonly Color GridColor = new(1f, 1f, 1f, 0.07f);
        private static readonly Color PaperColor = new(0f, 0f, 0f, 0.25f);
        private static readonly Color BuyColor = new(1f, 0.85f, 0.3f, 0.95f);
        private static readonly Color BuyShade = new(1f, 0.85f, 0.3f, 0.12f);

        private static readonly int[] Lots = { 1, 10 };

        private Stock _selected;
        private Vector2 _listScroll;
        private Vector2 _detailsScroll;
        private float _listDrag;
        private float _detailsDrag;
        private const float CheapShare = -0.08f;
        private const float PriceyShare = 0.08f;
        private const int MomentumTicks = 15;
        private const float FlatShare = 0.01f;

        private static readonly Color NormalColor = new(1f, 1f, 1f, 0.45f);
        private static readonly Color HintColor = new(0.37f, 0.82f, 0.96f, 1f);

        private bool? _help;
        private string _tutorialTrade;
        private float _tradeTargetBottom = -1f;
        private static GUIStyle _adviceSource;
        private static GUIStyle _adviceStyle;

        private const float DealSeconds = 6f;
        private const float DealUnits = 4.6f;

        private string _feedback;
        private float _feedbackTime = float.NegativeInfinity;
        private long _dealProfit;
        private long _dealCost;
        private string _dealTicker;
        private float _dealTime = float.NegativeInfinity;
        private readonly FxParticles _fx = new();
        private Rect _dealRect;
        private PocketCompany.Audio.GameAudio _audio;

        public string Title => Loc.T("Stock market");

        public string IconName => "market";

        public void Draw(UiContext context)
        {
            DrawPanel(context, new Rect(0f, 0f, context.ContentWidth, Screen.height));
        }

        public void DrawPanel(UiContext context, Rect body)
        {
            var style = context.Style;
            var company = context.Company;
            var gap = Mathf.Round(style.FontSize * GapUnits);
            var headerHeight = Mathf.Round(style.FontSize * HeaderUnits);
            var stocks = company.Market.Stocks;

            _selected ??= stocks[0];

            var tutorialTarget = TutorialOverlay.ActiveTarget;
            _tutorialTrade = tutorialTarget == "market_buy" || tutorialTarget == "market_sell" ? tutorialTarget : null;

            if (company.Onboarding == OnboardingStage.Tutorial)
            {
                _help = _tutorialTrade == null && _help == true;
            }
            else
            {
                _help ??= company.Stats.StockTrades == 0;
            }
            DrawPortfolio(context, new Rect(body.x, body.y, body.width, headerHeight));

            var top = body.y + headerHeight + gap;
            var content = new Rect(body.x, top, body.width, body.yMax - top);
            var listWidth = Mathf.Round(content.width * ListShare);
            var listRect = new Rect(content.x, content.y, listWidth, content.height);
            var detailsRect = new Rect(listRect.xMax + gap, content.y, content.width - listWidth - gap, content.height);

            DrawList(context, listRect, stocks, gap);
            DrawDetails(context, detailsRect, _selected);
        }

        private void DrawPortfolio(UiContext context, Rect area)
        {
            var style = context.Style;
            var company = context.Company;
            var market = company.Market;
            var value = market.PortfolioValue;
            var invested = market.Invested;
            var profit = value - invested;
            var padding = Mathf.Round(style.FontSize * 0.6f);
            var inner = new Rect(area.x + padding, area.y, area.width - padding * 2f, area.height);

            GUI.Box(area, GUIContent.none, style.Card);

            var left = new GUIContent(Loc.T($"PORTFOLIO {WorkCard.FormatMoney(value)}"));
            var leftSize = style.ValueLabel.CalcSize(left);
            GUI.Label(new Rect(inner.x, inner.center.y - leftSize.y / 2f, leftSize.x, leftSize.y), left, style.ValueLabel);

            var profitText = new GUIContent(Signed(profit));
            var profitSize = style.ValueLabel.CalcSize(profitText);
            var profitRect = new Rect(inner.x + leftSize.x + style.FontSize, inner.center.y - profitSize.y / 2f, profitSize.x, profitSize.y);
            DrawColored(profitRect, profitText, style.ValueLabel, profit >= 0 ? UpColor : DownColor);

            var helpWidth = Mathf.Round(style.FontSize * 9f);
            var helpRect = new Rect(inner.xMax - helpWidth, area.y + padding * 0.6f, helpWidth, area.height - padding * 1.2f);

            if (UiButton.Draw(helpRect, new GUIContent(Loc.T("HOW TO PLAY")), _help == true ? style.SelectedButton : style.Button))
            {
                _help = _help != true;
                _detailsScroll = Vector2.zero;
            }

            var capRect = new Rect(profitRect.xMax + style.FontSize, area.y, helpRect.x - profitRect.xMax - style.FontSize * 1.5f, area.height);
            var options = new[]
            {
                Loc.T($"Invested {WorkCard.FormatMoney(invested)} of {WorkCard.FormatMoney(company.StockCap)}. The limit grows with company level. Fee 1%."),
                Loc.T($"Invested {WorkCard.FormatMoney(invested)} of {WorkCard.FormatMoney(company.StockCap)}"),
                WorkCard.FormatMoney(invested) + " / " + WorkCard.FormatMoney(company.StockCap)
            };

            foreach (var option in options)
            {
                var cap = new GUIContent(option);

                if (style.SmallMutedLabel.CalcSize(cap).x <= capRect.width)
                {
                    var capSize = style.SmallMutedLabel.CalcSize(cap);
                    GUI.Label(new Rect(capRect.x, capRect.center.y - capSize.y / 2f, capRect.width, capSize.y), cap, style.SmallMutedLabel);
                    break;
                }
            }
        }

        private void DrawList(UiContext context, Rect area, IReadOnlyList<Stock> stocks, float gap)
        {
            var style = context.Style;
            var rowHeight = Mathf.Round(style.FontSize * RowUnits);

            Spotlight.Mark("market_list", area);
            UiWidgets.DragScroll(area, ref _listScroll, ref _listDrag, style);
            GUILayout.BeginArea(area);
            _listScroll = GUILayout.BeginScrollView(_listScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(area.width));

            foreach (var stock in stocks.OrderByDescending(stock => stock.Shares > 0).ThenBy(stock => stock.Listing.Name))
            {
                var rect = GUILayoutUtility.GetRect(area.width, rowHeight, GUILayout.Width(area.width), GUILayout.Height(rowHeight));
                DrawRow(style, rect, stock);
                GUILayout.Space(gap * 0.5f);
            }

            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _listScroll.x = 0f;
        }

        private void DrawRow(UiStyle style, Rect rect, Stock stock)
        {
            var selected = stock == _selected;
            var padding = Mathf.Round(style.FontSize * 0.5f);
            var inner = new Rect(rect.x + padding, rect.y + padding, rect.width - padding * 2f, rect.height - padding * 2f);
            var sparkWidth = Mathf.Round(style.FontSize * SparkUnits);
            var up = stock.ChangeRatio >= 0f;

            GUI.Box(rect, GUIContent.none, selected ? style.SelectedButton : style.Card);

            var textWidth = inner.width - sparkWidth - padding;
            var tickerText = new GUIContent(stock.Shares > 0 ? $"{stock.Listing.Ticker}  x{stock.Shares}" : stock.Listing.Ticker);
            var tickerWidth = style.Label.CalcSize(tickerText).x;
            GUI.Label(new Rect(inner.x, inner.y, textWidth, inner.height / 2f), tickerText, style.Label);
            GUI.Label(new Rect(inner.x, inner.y + inner.height / 2f, textWidth / 2f, inner.height / 2f), Price(stock.Price), style.SmallMutedLabel);
            DrawColored(new Rect(inner.x + textWidth / 2f, inner.y + inner.height / 2f, textWidth / 2f, inner.height / 2f), new GUIContent(Percent(stock.ChangeRatio)), style.SmallMutedLabel, up ? UpColor : DownColor);

            var deviation = Deviation(stock);

            if (deviation <= CheapShare || deviation >= PriceyShare)
            {
                var tagColor = deviation <= CheapShare ? UpColor : DownColor;
                var tag = new GUIContent(deviation <= CheapShare ? Loc.T("CHEAP") : Loc.T("PRICEY"));
                var tagSize = style.SmallMutedLabel.CalcSize(tag);
                var stripe = Mathf.Max(3f, Mathf.Round(style.FontSize * 0.2f));
                var previous = GUI.color;

                GUI.color = tagColor;
                GUI.DrawTexture(new Rect(rect.x, rect.y + stripe, stripe, rect.height - stripe * 2f), Texture2D.whiteTexture);
                GUI.color = previous;

                if (tickerWidth + style.FontSize * 0.6f + tagSize.x <= textWidth)
                {
                    DrawColored(new Rect(inner.x + textWidth - tagSize.x, inner.y, tagSize.x, inner.height / 2f), tag, style.SmallMutedLabel, tagColor);
                }
            }

            DrawChart(style, new Rect(inner.xMax - sparkWidth, inner.y, sparkWidth, inner.height), stock, up ? UpColor : DownColor, Mathf.Max(1f, Mathf.Round(style.FontSize * 0.1f)), false);

            if (UiButton.Draw(rect, GUIContent.none, GUIStyle.none))
            {
                _selected = stock;
                _detailsScroll = Vector2.zero;
            }
        }

        private void DrawDetails(UiContext context, Rect area, Stock stock)
        {
            var style = context.Style;
            var company = context.Company;
            var listing = stock.Listing;
            var width = area.width - style.Card.padding.horizontal;
            var up = stock.ChangeRatio >= 0f;

            GUI.Box(area, GUIContent.none, style.Card);
            var inner = new Rect(area.x + style.Card.padding.left, area.y + style.Card.padding.top, width, area.height - style.Card.padding.vertical);

            Spotlight.Mark("market_details", inner);

            if (_tutorialTrade != null && _tradeTargetBottom > 0f)
            {
                var needed = _tradeTargetBottom - inner.height + style.FontSize;

                if (_detailsScroll.y < needed)
                {
                    _detailsScroll.y = needed;
                }
            }

            UiWidgets.DragScroll(inner, ref _detailsScroll, ref _detailsDrag, style);
            GUILayout.BeginArea(inner);
            _detailsScroll = GUILayout.BeginScrollView(_detailsScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(width));

            if (_help == true)
            {
                DrawHelp(style, width);
            }

            UiWidgets.DrawParagraph($"{listing.Name}  ({listing.Ticker})", style.CardNameLabel, width);
            GUILayout.Label(Loc.T(listing.Sector).ToUpperInvariant(), style.CardRoleLabel, GUILayout.Width(width));
            GUILayout.Space(style.FontSize * 0.3f);
            UiWidgets.DrawParagraph(Loc.T(listing.Description), style.BodyLabel, width);
            GUILayout.Space(style.FontSize * 0.5f);

            GUILayout.BeginHorizontal();
            GUILayout.Label(Price(stock.Price), style.BigValueLabel, GUILayout.ExpandWidth(false));
            GUILayout.Space(style.FontSize);
            var change = new GUIContent(Loc.T($"{Percent(stock.ChangeRatio)} in 2 min"));
            var changeRect = GUILayoutUtility.GetRect(change, style.ValueLabel, GUILayout.ExpandWidth(false));
            DrawColored(changeRect, change, style.ValueLabel, up ? UpColor : DownColor);
            GUILayout.EndHorizontal();

            var chartHeight = Mathf.Round(style.FontSize * ChartUnits);
            var chart = GUILayoutUtility.GetRect(width, chartHeight, GUILayout.Width(width), GUILayout.Height(chartHeight));
            DrawChart(style, chart, stock, up ? UpColor : DownColor, Mathf.Max(2f, Mathf.Round(style.FontSize * LineUnits)), true);
            GUILayout.Space(style.FontSize * 0.5f);
            DrawAdvice(style, stock, width);
            GUILayout.Space(style.FontSize * 0.5f);

            DrawDeal(style, width);
            DrawHolding(context, stock, width);
            GUILayout.Space(style.FontSize * 0.5f);
            DrawTrade(context, stock, width);

            if (!string.IsNullOrEmpty(_feedback) && Time.unscaledTime - _feedbackTime < 2.5f)
            {
                GUILayout.Space(style.FontSize * 0.4f);
                GUILayout.Label(_feedback, style.SmallMutedCenteredLabel, GUILayout.Width(width));
            }

            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _detailsScroll.x = 0f;
        }

        private static void DrawHolding(UiContext context, Stock stock, float width)
        {
            var style = context.Style;

            if (stock.Shares == 0)
            {
                UiWidgets.DrawParagraph(Loc.T("You have no shares of this company."), style.SmallMutedLabel, width);
                return;
            }

            var profit = stock.Value - stock.Cost;
            UiWidgets.DrawParagraph(Loc.T($"You own {stock.Shares} shares, bought at {Price(stock.AveragePrice)} on average."), style.SmallMutedLabel, width);
            GUILayout.Space(style.FontSize * 0.3f);
            GUILayout.BeginHorizontal();
            GUILayout.Label(Loc.T($"Worth {WorkCard.FormatMoney(stock.Value)}"), style.ValueLabel, GUILayout.ExpandWidth(false));
            GUILayout.Space(style.FontSize);
            var text = new GUIContent(Signed(profit));
            var rect = GUILayoutUtility.GetRect(text, style.ValueLabel, GUILayout.ExpandWidth(false));
            DrawColored(rect, text, style.ValueLabel, profit >= 0 ? UpColor : DownColor);
            GUILayout.EndHorizontal();
        }

        private void DrawTrade(UiContext context, Stock stock, float width)
        {
            var style = context.Style;
            var company = context.Company;
            var gap = Mathf.Round(style.FontSize * 0.4f);
            var buttonWidth = Mathf.Floor((width - gap * 2f) / 3f);
            var height = GUILayout.Height(Mathf.Round(style.FontSize * ButtonUnits));
            var max = company.MaxStockToBuy(stock);

            GUILayout.Label(Loc.T("BUY (price + 1% fee)"), style.MutedLabel);
            GUILayout.BeginHorizontal();

            foreach (var lot in Lots)
            {
                TradeButton(style, $"x{lot}  {WorkCard.FormatMoney(StockMarket.BuyCost(stock, lot))}", lot <= max, buttonWidth, height, () => Buy(company, stock, lot));

                if (lot == 1)
                {
                    Spotlight.Mark("market_buy", GUILayoutUtility.GetLastRect());
                    RememberTradeTarget("market_buy");
                }

                GUILayout.Space(gap);
            }

            TradeButton(style, Loc.T($"MAX ({max})"), max > 0, buttonWidth, height, () => Buy(company, stock, max));
            GUILayout.EndHorizontal();

            if (max == 0)
            {
                UiWidgets.DrawParagraph(company.StockRoom <= 0 ? Loc.T("Investment limit reached. Grow the company to invest more.") : Loc.T("Not enough money."), style.SmallMutedLabel, width);
            }

            GUILayout.Space(gap);
            GUILayout.Label(Loc.T("SELL (price - 1% fee)"), style.MutedLabel);
            GUILayout.BeginHorizontal();

            foreach (var lot in Lots)
            {
                TradeButton(style, $"x{lot}  {WorkCard.FormatMoney(StockMarket.SellIncome(stock, lot))}", lot <= stock.Shares, buttonWidth, height, () => Sell(company, stock, lot));

                if (lot == 1)
                {
                    Spotlight.Mark("market_sell", GUILayoutUtility.GetLastRect());
                    RememberTradeTarget("market_sell");
                }

                GUILayout.Space(gap);
            }

            TradeButton(style, Loc.T($"ALL ({stock.Shares})"), stock.Shares > 0, buttonWidth, height, () => Sell(company, stock, stock.Shares));
            GUILayout.EndHorizontal();
        }

        private void RememberTradeTarget(string id)
        {
            if (Event.current.type == EventType.Repaint && _tutorialTrade == id)
            {
                _tradeTargetBottom = GUILayoutUtility.GetLastRect().yMax;
            }
        }

        private static void TradeButton(UiStyle style, string caption, bool enabled, float width, GUILayoutOption height, System.Action action)
        {
            GUI.enabled = enabled;

            if (UiButton.Layout(caption, style.Button, GUILayout.Width(width), height) && enabled)
            {
                action();
            }

            GUI.enabled = true;
        }

        private void Buy(Company company, Stock stock, int shares)
        {
            var cost = StockMarket.BuyCost(stock, shares);

            if (company.TryBuyStock(stock, shares))
            {
                Feedback(Loc.T($"Bought {shares} shares for {WorkCard.FormatMoney(cost)}"));
            }
        }

        private void Sell(Company company, Stock stock, int shares)
        {
            var income = StockMarket.SellIncome(stock, shares);

            if (company.TrySellStock(stock, shares, out var profit, out var cost))
            {
                Feedback(Loc.T($"Sold {shares} shares for {WorkCard.FormatMoney(income)}"));
                _dealProfit = profit;
                _dealCost = cost;
                _dealTicker = stock.Listing.Ticker;
                _dealTime = Time.unscaledTime;
                _detailsScroll = Vector2.zero;
                _fx.Clear();
                if (profit >= 0)
                {
                    Audio()?.PlayVictory();
                }
                else
                {
                    Audio()?.PlayBroken();
                }
            }
        }

        private static void DrawHelp(UiStyle style, float width)
        {
            var steps = new[]
            {
                Loc.T("1. Pick a company on the left. Its price changes every second."),
                Loc.T("2. Buy when the price is below normal (CHEAP). Prices slowly drift back to normal."),
                Loc.T("3. Wait. The gold line on the chart shows the price you paid."),
                Loc.T("4. Sell when the price is above the gold line: the difference is your profit."),
                Loc.T("Each buy and sell takes a 1% fee, so tiny moves do not pay off. News can make prices jump or crash.")
            };

            GUILayout.BeginVertical(style.Card, GUILayout.Width(width));
            GUILayout.Label(Loc.T("HOW THE STOCK MARKET WORKS"), style.GoldValueLabel);
            GUILayout.Space(style.FontSize * 0.3f);

            foreach (var step in steps)
            {
                UiWidgets.DrawParagraph(step, style.BodyLabel, width - style.Card.padding.horizontal);
                GUILayout.Space(style.FontSize * 0.2f);
            }

            GUILayout.EndVertical();
            GUILayout.Space(style.FontSize * 0.6f);
        }

        private static void DrawAdvice(UiStyle style, Stock stock, float width)
        {
            var deviation = Deviation(stock);
            var momentum = Momentum(stock);
            var normal = Loc.T($"Normal price {Price(stock.Listing.BasePrice)}") + ", " + (deviation >= 0f
                ? Loc.T($"now {Mathf.Abs(deviation) * 100f:0}% above")
                : Loc.T($"now {Mathf.Abs(deviation) * 100f:0}% below"));
            var trend = momentum > FlatShare
                ? Loc.T("Last 15 sec: rising")
                : momentum < -FlatShare ? Loc.T("Last 15 sec: falling") : Loc.T("Last 15 sec: flat");

            UiWidgets.DrawParagraph(normal + ".  " + trend + ".", style.SmallMutedLabel, width);
            GUILayout.Space(style.FontSize * 0.3f);

            string tip;
            Color color;

            if (stock.Shares > 0)
            {
                var result = StockMarket.SellIncome(stock, stock.Shares) - stock.Cost;
                tip = result >= 0
                    ? Loc.T($"Selling everything now gives a profit of {WorkCard.FormatMoney(result)}.")
                    : Loc.T($"Selling now means a loss of {WorkCard.FormatMoney(-result)}. You can wait for the price to rise.");
                color = result >= 0 ? UpColor : DownColor;
            }
            else if (deviation <= CheapShare)
            {
                tip = Loc.T("Cheaper than usual: a good moment to buy.");
                color = UpColor;
            }
            else if (deviation >= PriceyShare)
            {
                tip = Loc.T("More expensive than usual: buying now is risky.");
                color = DownColor;
            }
            else
            {
                tip = Loc.T("Around the normal price: wait for a dip or buy a little.");
                color = HintColor;
            }

            if (_adviceSource != style.ValueLabel)
            {
                _adviceSource = style.ValueLabel;
                _adviceStyle = new GUIStyle(style.ValueLabel) { wordWrap = true, clipping = TextClipping.Clip };
            }

            var content = new GUIContent(tip);
            var height = _adviceStyle.CalcHeight(content, width);
            var rect = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width), GUILayout.Height(height));

            DrawColored(rect, content, _adviceStyle, color);
            GUILayout.Space(style.FontSize * 0.4f);
        }

        private static float Deviation(Stock stock)
        {
            return stock.Price / stock.Listing.BasePrice - 1f;
        }

        private static float Momentum(Stock stock)
        {
            var history = stock.History;

            if (history.Count <= MomentumTicks)
            {
                return 0f;
            }

            return stock.Price / history[history.Count - 1 - MomentumTicks] - 1f;
        }

        private void DrawDeal(UiStyle style, float width)
        {
            var age = Time.unscaledTime - _dealTime;

            if (age > DealSeconds || _dealTicker == null)
            {
                return;
            }

            var height = Mathf.Round(style.FontSize * DealUnits);
            var rect = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width), GUILayout.Height(height));
            var gain = _dealProfit >= 0;
            var color = gain ? UpColor : DownColor;
            var fade = Mathf.Clamp01((DealSeconds - age) / 0.6f);
            var pop = 1f + Mathf.Max(0f, 0.25f - age) * 0.8f;
            var previous = GUI.color;

            if (Event.current.type == EventType.Repaint)
            {
                if (age < 0.05f)
                {
                    BurstDeal(style, rect, gain);
                }

                _dealRect = rect;
                GUI.color = new Color(color.r, color.g, color.b, 0.22f * fade);
                GUI.DrawTexture(rect, Texture2D.whiteTexture);
                GUI.color = new Color(color.r, color.g, color.b, fade);
                var edge = Mathf.Max(2f, Mathf.Round(style.FontSize * 0.15f));
                GUI.DrawTexture(new Rect(rect.x, rect.y, edge, rect.height), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(rect.xMax - edge, rect.y, edge, rect.height), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, edge), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(rect.x, rect.yMax - edge, rect.width, edge), Texture2D.whiteTexture);
                GUI.color = previous;
            }

            var percent = _dealCost > 0 ? _dealProfit / (double)_dealCost * 100.0 : 0.0;
            var title = gain ? Loc.T($"PROFIT ON {_dealTicker}") : Loc.T($"LOSS ON {_dealTicker}");
            var amount = Signed(_dealProfit) + "  (" + (percent >= 0 ? "+" : "") + percent.ToString("0.0", CultureInfo.InvariantCulture) + "%)";
            var padding = Mathf.Round(style.FontSize * 0.6f);
            var titleRect = new Rect(rect.x + padding, rect.y + padding * 0.5f, rect.width - padding * 2f, rect.height * 0.4f);
            var amountRect = new Rect(rect.x + padding, rect.y + rect.height * 0.38f, rect.width - padding * 2f, rect.height * 0.58f);

            GUI.color = new Color(1f, 1f, 1f, fade);
            DrawColored(titleRect, new GUIContent(title), style.MutedLabel, color);

            var big = style.BigValueLabel;
            var size = big.fontSize;
            big.fontSize = Mathf.RoundToInt(size * pop);

            while (big.fontSize > 10 && big.CalcSize(new GUIContent(amount)).x > amountRect.width)
            {
                big.fontSize--;
            }
            DrawColored(amountRect, new GUIContent(amount), big, color);
            big.fontSize = size;
            GUI.color = previous;

            if (Event.current.type == EventType.Repaint)
            {
                _fx.Tick(Mathf.Min(Time.unscaledDeltaTime, 0.1f));
            }

            var origin = _dealRect.position;
            _fx.Draw(point => origin + point, 1f, style.ValueLabel);
            GUILayout.Space(style.FontSize * 0.5f);
        }

        private void BurstDeal(UiStyle style, Rect rect, bool gain)
        {
            var unit = style.FontSize;
            var center = new Vector2(rect.width * 0.3f, rect.height * 0.6f);

            if (gain)
            {
                _fx.Burst(center, 28, unit * 14f, unit * 0.4f, new[] { UpColor, BuyColor, Color.white }, 1.3f, unit * 18f);
                _fx.Emit(FxShape.Glyph, center, new Vector2(0f, -unit * 3f), unit * 1.4f, BuyColor, 1.4f, 0f, "$", 0.4f);
                return;
            }

            for (var i = 0; i < 14; i++)
            {
                var start = new Vector2(_fx.Range(0f, rect.width), _fx.Range(0f, rect.height * 0.4f));
                _fx.Emit(FxShape.Pixel, start, new Vector2(_fx.Range(-unit, unit), _fx.Range(unit * 2f, unit * 5f)), unit * 0.35f, DownColor, 1.1f, unit * 12f);
            }
        }

        private PocketCompany.Audio.GameAudio Audio()
        {
            if (_audio == null)
            {
                _audio = Object.FindFirstObjectByType<PocketCompany.Audio.GameAudio>();
            }

            return _audio;
        }

        private void Feedback(string text)
        {
            _feedback = text;
            _feedbackTime = Time.unscaledTime;
        }

        private static void DrawChart(UiStyle style, Rect rect, Stock stock, Color color, float thickness, bool grid)
        {
            var history = stock.History;

            if (Event.current.type != EventType.Repaint || history.Count < 2)
            {
                return;
            }

            var previous = GUI.color;
            var buyPrice = stock.Shares > 0 ? stock.AveragePrice : 0f;
            var min = buyPrice > 0f ? Mathf.Min(history.Min(), buyPrice) : history.Min();
            var max = buyPrice > 0f ? Mathf.Max(history.Max(), buyPrice) : history.Max();

            if (grid)
            {
                min = Mathf.Min(min, stock.Listing.BasePrice);
                max = Mathf.Max(max, stock.Listing.BasePrice);
            }
            var range = Mathf.Max(max - min, max * 0.02f);
            var bottom = min - range * 0.1f;
            var span = range * 1.2f;
            var step = rect.width / (history.Count - 1);

            if (grid)
            {
                GUI.color = PaperColor;
                GUI.DrawTexture(rect, Texture2D.whiteTexture);
                GUI.color = GridColor;

                for (var i = 1; i < 4; i++)
                {
                    GUI.DrawTexture(new Rect(rect.x, Mathf.Round(rect.y + rect.height * i / 4f), rect.width, 1f), Texture2D.whiteTexture);
                }
            }

            float Y(float value)
            {
                return rect.yMax - (value - bottom) / span * rect.height;
            }

            var fill = new Color(color.r, color.g, color.b, 0.16f);

            for (var i = 1; i < history.Count; i++)
            {
                var x0 = Mathf.Round(rect.x + (i - 1) * step);
                var x1 = Mathf.Round(rect.x + i * step);
                var y0 = Y(history[i - 1]);
                var y1 = Y(history[i]);
                var columnWidth = Mathf.Max(1f, x1 - x0);

                GUI.color = fill;
                GUI.DrawTexture(new Rect(x0, Mathf.Round(y1), columnWidth, Mathf.Max(0f, rect.yMax - Mathf.Round(y1))), Texture2D.whiteTexture);

                GUI.color = color;
                var top = Mathf.Round(Mathf.Min(y0, y1) - thickness / 2f);
                var height = Mathf.Round(Mathf.Abs(y1 - y0) + thickness);
                GUI.DrawTexture(new Rect(x0, top, columnWidth, height), Texture2D.whiteTexture);
            }

            var normal = stock.Listing.BasePrice;

            if (grid && normal > bottom && normal < bottom + span)
            {
                var normalY = Mathf.Round(Y(normal));
                var dot = Mathf.Max(2f, Mathf.Round(thickness * 0.6f));
                GUI.color = NormalColor;

                for (var x = rect.x; x < rect.xMax; x += dot * 3f)
                {
                    GUI.DrawTexture(new Rect(x, normalY, dot, Mathf.Max(1f, Mathf.Round(dot / 2f))), Texture2D.whiteTexture);
                }

                var label = new GUIContent(Loc.T("NORMAL PRICE"));
                var size = style.SmallMutedLabel.CalcSize(label);
                GUI.color = Color.white;
                var labelY = normalY - size.y > rect.y ? normalY - size.y : normalY + dot;
                GUI.Label(new Rect(rect.x + dot * 2f, labelY, size.x, size.y), label, style.SmallMutedLabel);
            }

            if (buyPrice > 0f)
            {
                DrawBuyMarker(style, rect, stock, Y(buyPrice), step, thickness, grid);
            }

            GUI.color = previous;
        }

        private static void DrawBuyMarker(UiStyle style, Rect rect, Stock stock, float y, float step, float thickness, bool labeled)
        {
            var line = Mathf.Max(1f, Mathf.Round(thickness * 0.6f));
            var dash = Mathf.Max(3f, Mathf.Round(style.FontSize * (labeled ? 0.6f : 0.35f)));
            var lineY = Mathf.Round(y - line / 2f);
            var index = stock.History.Count - 1 - stock.BuyAge;
            var hasMoment = stock.BuyAge >= 0 && index >= 0;
            var momentX = hasMoment ? Mathf.Round(rect.x + index * step) : rect.x;

            if (hasMoment)
            {
                GUI.color = BuyShade;
                GUI.DrawTexture(new Rect(momentX, rect.y, rect.xMax - momentX, rect.height), Texture2D.whiteTexture);
                GUI.color = BuyColor;
                GUI.DrawTexture(new Rect(momentX - Mathf.Floor(line / 2f), rect.y, line, rect.height), Texture2D.whiteTexture);
            }

            GUI.color = BuyColor;

            for (var x = rect.x; x < rect.xMax; x += dash * 2f)
            {
                GUI.DrawTexture(new Rect(x, lineY, Mathf.Min(dash, rect.xMax - x), line), Texture2D.whiteTexture);
            }

            if (hasMoment)
            {
                var dot = Mathf.Round(thickness * 2.5f);
                GUI.DrawTexture(new Rect(momentX - dot / 2f, Mathf.Round(y - dot / 2f), dot, dot), Texture2D.whiteTexture);
            }

            if (!labeled)
            {
                return;
            }

            var text = new GUIContent(Loc.T($"BOUGHT {Price(stock.AveragePrice)}"));
            var size = style.SmallValueLabel.CalcSize(text);
            var labelX = rect.xMax - size.x - thickness * 2f;
            var labelY = y - size.y - line > rect.y ? y - size.y - line : y + line;
            GUI.color = PaperColor;
            GUI.DrawTexture(new Rect(labelX, labelY, size.x, size.y), Texture2D.whiteTexture);
            GUI.color = Color.white;
            DrawColored(new Rect(labelX, labelY, size.x, size.y), text, style.SmallValueLabel, BuyColor);
        }

        private static readonly Dictionary<(GUIStyle, Color), GUIStyle> Tinted = new();

        private static void DrawColored(Rect rect, GUIContent content, GUIStyle style, Color color)
        {
            if (!Tinted.TryGetValue((style, color), out var tinted))
            {
                tinted = new GUIStyle(style);
                tinted.normal.textColor = color;
                Tinted[(style, color)] = tinted;
            }

            GUI.Label(rect, content, tinted);
        }

        private static string Price(float price)
        {
            return "$" + price.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private static string Percent(float ratio)
        {
            return (ratio >= 0f ? "+" : "") + (ratio * 100f).ToString("0.0", CultureInfo.InvariantCulture) + "%";
        }

        private static string Signed(long amount)
        {
            return (amount >= 0 ? "+" : "-") + WorkCard.FormatMoney(System.Math.Abs(amount));
        }
    }
}
