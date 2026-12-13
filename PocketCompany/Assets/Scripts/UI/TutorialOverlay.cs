using System;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.UI.Tabs;
using UnityEngine;

namespace PocketCompany.UI
{
    public sealed class TutorialOverlay
    {
        private const float PanelWidthUnits = 34f;
        private const float AvatarUnits = 4f;
        private const float ButtonHeightUnits = 2.6f;
        private const float ArrowUnits = 2.2f;
        private const float PulseSpeed = 5f;

        private static readonly Color HighlightColor = new(1f, 0.84f, 0.3f, 1f);

        private readonly Step[] _steps;
        private static int _rotationBaseline;

        private int _entered = -1;

        public static string ActiveTarget { get; private set; }
        private bool _confirmSkip;

        public TutorialOverlay()
        {
            _steps = new[]
            {
                new Step("Welcome to your garage, boss! I will show you how to run the company. Time is frozen while we learn, so take your time.", null, null, true),
                new Step("First you need furniture. Open the Shop.", "dock_ShopTab", state => state.OpenTab is ShopTab),
                new Step("Pick the Computer desk in the list and tap BUY.", "buy_desk_computer|filter_Desk|card_desk_computer", state => Owns(state.Company, item => item.IsDesk)) { Allow = "shop_grid" },
                new Step("Now a chair: open the CHAIRS filter, pick the Office chair and tap BUY.", "buy_office_chair|filter_Chair|card_office_chair", state => Owns(state.Company, item => item.IsSeat)) { Allow = "shop_grid" },
                new Step("Your purchases wait in storage. Close the shop with the cross.", "close", state => state.OpenTab == null),
                new Step("Tap the build button to arrange the office.", "build", state => state.Editing),
                new Step("Tap the desk in the bar below. It appears in the room, and you can drag it to any spot.", "buildbar", state => HasDesk(state.Company)) { Allow = "world" },
                new Step("Any item can be turned. Tap the desk in the room to select it, then tap the round arrow above it.", "rotate_button", state => Interior.OfficeScene.Rotations > _rotationBaseline, false, state => _rotationBaseline = Interior.OfficeScene.Rotations) { Allow = "world" },
                new Step("Now tap the chair in the bar and put it right next to the desk. A desk with a chair is a workplace.", "buildbar", state => state.Company.WorkstationCount > 0) { Allow = "world" },
                new Step("Great! Tap the build button again to finish building.", "build", state => !state.Editing),
                new Step("Time to hire your first employee. Open the Hire tab.", "dock_HireTab", state => state.OpenTab is HireTab),
                new Step("Pick a candidate. Interns and juniors are cheap and a good start. Tap HIRE.", "hire_button", state => Staff(state.Company) > 0, false, null, AddOrder) { Allow = "hire_grid" },
                new Step("Your first employee is here! Let's give them work right away. Close the window.", "close", state => state.OpenTab == null),
                new Step("Open the Work tab.", "dock_WorkTab", state => state.OpenTab is WorkTab),
                new Step("These are client orders. I added an easy one for your new employee. Tap TAKE.", "take_button", state => state.Company.ActiveOrders.Count > 0),
                new Step("The order is in progress and time runs again! People work from 9:00 to 18:00. The bar above a head is fatigue: tired people work slower. Close the window.", "close", state => state.OpenTab == null),
                new Step("Every morning a bill for electricity and water comes to your inbox. The first one is already here: open the inbox.", "inbox", state => state.OpenTab is InboxTab, false, IssueBill),
                new Step("Open BILLS and tap PAY. Three unpaid bills and the power goes out: nobody can work.", "pay_button|bills_tab", state => state.Company.UnpaidBillCount == 0),
                new Step("Paid! Close the inbox.", "close", state => state.OpenTab == null),
                new Step("This is office management. Open the Company tab.", "dock_CompanyTab", state => state.OpenTab is CompanyTab),
                new Step("Here you set the company name, work hours and work days. Long hours tire the team faster, days off let them rest.", null, null, true),
                new Step("Close the window.", "close", state => state.OpenTab == null),
                new Step("Tired people work slower and may quit. A bonus cheers the whole team up. Open the Team tab.", "dock_TeamTab", state => state.OpenTab is TeamTab),
                new Step("Tap PAY BONUS and pick COINS, the small one. It removes some fatigue from everyone.", "bonus_small|bonus_button", state => state.Company.Stats.BonusesPaid > 0, false, CoverBonus),
                new Step("The team is happy! Pay bonuses when the fatigue bars turn red. Close the window.", "close", state => state.OpenTab == null),
                new Step("Spare money can work too. Open the stock market: the chart icon on the right.", "market", state => state.OpenTab is MarketTab),
                new Step("Every company here has a live price chart. Buy one share: tap x1 in the BUY row.", "market_buy", state => state.Company.Stats.StockTrades > 0, false, CoverShare) { Allow = "market_list|market_details" },
                new Step("You own a share! The gold line on the chart is the price you paid. Sell when the price is above it. Try it now: tap x1 in the SELL row.", "market_sell", state => state.Company.Stats.StockTrades > 1) { Allow = "market_list|market_details" },
                new Step("Buy low, sell high, and remember the 1% fee on every trade. That's all you need to know. Close the window and collect your reward!", "close", state => state.OpenTab == null)
            };
        }

        public void Update(TutorialState state)
        {
            var company = state.Company;
            ActiveTarget = null;

            if (company.Onboarding != OnboardingStage.Tutorial)
            {
                return;
            }

            if (company.TutorialStep >= _steps.Length)
            {
                Finish(company);
                return;
            }

            var step = _steps[company.TutorialStep];
            ActiveTarget = step.Target;

            if (_entered != company.TutorialStep)
            {
                _entered = company.TutorialStep;
                step.OnEnter?.Invoke(state);
            }

            if (step.Done != null && step.Done(state))
            {
                step.OnDone?.Invoke(company);
                company.AdvanceTutorial();

                if (company.TutorialStep >= _steps.Length)
                {
                    Finish(company);
                }
            }
        }

        public void HandleInput(UiContext context)
        {
            var company = context.Company;
            var current = Event.current;

            if (company.Onboarding != OnboardingStage.Tutorial || company.TutorialStep >= _steps.Length || current.type == EventType.Layout || current.type == EventType.Repaint)
            {
                return;
            }

            var pointer = current.isMouse || current.isScrollWheel || current.type == EventType.TouchDown || current.type == EventType.TouchUp || current.type == EventType.TouchMove;

            if (!pointer)
            {
                return;
            }

            var step = _steps[company.TutorialStep];
            var layout = Measure(context, step);
            var position = current.mousePosition;

            if (layout.Panel.Contains(position))
            {
                HandlePanel(company, layout, current);
                current.Use();
                return;
            }

            if (IsAllowed(context, step, position))
            {
                return;
            }

            current.Use();
        }

        private void HandlePanel(Company company, PanelLayout layout, Event current)
        {
            if (current.type != EventType.MouseUp)
            {
                return;
            }

            if (layout.Skip.Contains(current.mousePosition))
            {
                if (_confirmSkip)
                {
                    company.FinishOnboarding();
                }

                _confirmSkip = !_confirmSkip;
            }
            else if (layout.HasNext && layout.Next.Contains(current.mousePosition))
            {
                _confirmSkip = false;
                company.AdvanceTutorial();

                if (company.TutorialStep >= _steps.Length)
                {
                    Finish(company);
                }
            }
        }

        private static bool IsAllowed(UiContext context, Step step, Vector2 position)
        {
            var margin = context.Style.FontSize * 0.6f;
            var found = false;

            if (step.Target != null && Spotlight.TryGet(step.Target, out var target))
            {
                found = true;

                if (new Rect(target.x - margin, target.y - margin, target.width + margin * 2f, target.height + margin * 2f).Contains(position))
                {
                    return true;
                }
            }

            if (step.Allow != null)
            {
                foreach (var id in step.Allow.Split('|'))
                {
                    if (Spotlight.TryGet(id, out var area))
                    {
                        found = true;

                        if (area.Contains(position))
                        {
                            return true;
                        }
                    }
                }
            }

            return step.Target != null && !found;
        }

        public void Draw(UiContext context)
        {
            var company = context.Company;

            if (company.Onboarding != OnboardingStage.Tutorial || company.TutorialStep >= _steps.Length || Event.current.type != EventType.Repaint)
            {
                return;
            }

            var style = context.Style;
            var step = _steps[company.TutorialStep];
            var layout = Measure(context, step);

            if (step.Target != null && Spotlight.TryGet(step.Target, out var target))
            {
                DrawHighlight(style, target);
            }

            GUI.Box(layout.Panel, GUIContent.none, style.Card);
            GUI.Box(layout.Avatar, GUIContent.none, style.PhotoFrame);
            AvatarLibrary.DrawPortrait(layout.Avatar, company.Owner.AvatarName);
            GUI.Label(layout.Text, Loc.T(step.Text), style.BodyLabel);
            GUI.Label(layout.Counter, $"{company.TutorialStep + 1}/{_steps.Length}", style.SmallMutedLabel);

            var mouse = Event.current.mousePosition;
            var skipCaption = new GUIContent(_confirmSkip ? Loc.T("TAP AGAIN TO SKIP") : Loc.T("SKIP TUTORIAL"));
            UiButton.Fit(layout.Skip, skipCaption, style.Button).Draw(layout.Skip, skipCaption, layout.Skip.Contains(mouse), false, false, false);

            if (layout.HasNext)
            {
                var next = new GUIContent(Loc.T("NEXT"));
                UiButton.Fit(layout.Next, next, style.SelectedButton).Draw(layout.Next, next, layout.Next.Contains(mouse), false, false, false);
            }
        }

        private static void DrawHighlight(UiStyle style, Rect target)
        {
            var pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * PulseSpeed);
            var thickness = Mathf.Max(2f, style.PixelScale * 1.5f);
            var grow = thickness * (1f + pulse);
            var frame = new Rect(target.x - grow, target.y - grow, target.width + grow * 2f, target.height + grow * 2f);
            var previous = GUI.color;

            GUI.color = new Color(HighlightColor.r, HighlightColor.g, HighlightColor.b, 0.6f + 0.4f * pulse);
            GUI.DrawTexture(new Rect(frame.x, frame.y, frame.width, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(frame.x, frame.yMax - thickness, frame.width, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(frame.x, frame.y, thickness, frame.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(frame.xMax - thickness, frame.y, thickness, frame.height), Texture2D.whiteTexture);

            var size = Mathf.Round(style.FontSize * ArrowUnits);
            var bob = Mathf.Sin(Time.unscaledTime * PulseSpeed) * size * 0.25f;
            var below = target.center.y < Screen.height * 0.35f;
            var tipY = below ? frame.yMax + size * 0.3f + bob : frame.y - size * 0.3f - bob;
            var pixel = Mathf.Max(2f, Mathf.Round(size / 8f));

            for (var row = 0; row < 8; row++)
            {
                var width = (row + 1) * pixel * 2f;
                var y = below ? tipY + row * pixel : tipY - (row + 1) * pixel;
                GUI.DrawTexture(new Rect(target.center.x - width / 2f, y, width, pixel), Texture2D.whiteTexture);
            }

            GUI.color = previous;
        }

        private PanelLayout Measure(UiContext context, Step step)
        {
            var style = context.Style;
            var unit = style.FontSize;
            var width = Mathf.Min(unit * PanelWidthUnits, Screen.width * 0.62f);
            var avatar = HudLayout.CrispSize(unit * AvatarUnits, 32);
            var textWidth = width - avatar - unit * 2.4f;
            var textHeight = style.BodyLabel.CalcHeight(new GUIContent(Loc.T(step.Text)), textWidth);
            var buttonHeight = Mathf.Round(unit * ButtonHeightUnits);
            var height = Mathf.Max(avatar, textHeight) + buttonHeight + unit * 2.6f;
            var targetLow = step.Target != null && Spotlight.TryGet(step.Target, out var target) && target.center.y > Screen.height * 0.5f;
            var y = targetLow ? Screen.height * 0.16f : Screen.height - height - unit * 5.5f;
            var panel = UiWidgets.Snap(new Rect(Screen.width / 2f - width / 2f + unit * 2f, y, width, height));
            var avatarRect = UiWidgets.Snap(new Rect(panel.x + unit * 0.8f, panel.y + unit * 0.8f, avatar, avatar));
            var text = new Rect(avatarRect.xMax + unit * 0.8f, panel.y + unit * 0.8f, textWidth, textHeight);
            var buttonsY = panel.yMax - buttonHeight - unit * 0.8f;
            var skip = UiWidgets.Snap(new Rect(panel.x + unit * 0.8f, buttonsY, unit * 12f, buttonHeight));
            var next = UiWidgets.Snap(new Rect(panel.xMax - unit * 0.8f - unit * 9f, buttonsY, unit * 9f, buttonHeight));
            var counter = new Rect(skip.xMax + unit, buttonsY, next.x - skip.xMax - unit * 2f, buttonHeight);

            return new PanelLayout(panel, avatarRect, text, skip, next, counter, step.ManualNext);
        }

        private static void Finish(Company company)
        {
            company.FinishOnboarding();
            company.AnnounceTutorialDone();
        }

        private static bool Owns(Company company, Func<FurnitureItem, bool> match)
        {
            return FurnitureCatalog.All.Where(match).Any(item => company.Office.CountOf(item) > 0);
        }

        private static void CoverBonus(TutorialState state)
        {
            var company = state.Company;
            var missing = company.BonusCost(BonusTier.Small) - company.Wallet.GetBalance(Economy.CurrencyType.Dollars);

            if (missing > 0)
            {
                company.Wallet.Add(Economy.CurrencyType.Dollars, missing);
            }
        }

        private static void CoverShare(TutorialState state)
        {
            var company = state.Company;
            var price = company.Market.Stocks.Max(stock => Business.Market.StockMarket.BuyCost(stock, 1));
            var missing = price - company.Wallet.GetBalance(Economy.CurrencyType.Dollars);

            if (missing > 0)
            {
                company.Wallet.Add(Economy.CurrencyType.Dollars, missing);
            }
        }

        private static void IssueBill(TutorialState state)
        {
            if (state.Company.UnpaidBillCount == 0)
            {
                state.Company.TestIssueBill();
            }
        }

        private static bool HasDesk(Company company)
        {
            return company.Office.Placed.Any(room => room.Layout.Items.Any(placed => placed.Item.IsDesk));
        }

        private static int Staff(Company company)
        {
            return company.Employees.Count(employee => !employee.IsSuper);
        }

        private static void AddOrder(Company company)
        {
            var employee = company.Employees.FirstOrDefault(person => !person.IsSuper);

            if (employee != null && company.AvailableOrders.All(order => order.Title != "First client"))
            {
                company.AddTutorialOrder(employee);
            }
        }

        private sealed class Step
        {
            public Step(string text, string target, Func<TutorialState, bool> done, bool manualNext = false, Action<TutorialState> onEnter = null, Action<Company> onDone = null)
            {
                Text = text;
                Target = target;
                Done = done;
                ManualNext = manualNext;
                OnEnter = onEnter;
                OnDone = onDone;
            }

            public string Text { get; }

            public string Target { get; }

            public Func<TutorialState, bool> Done { get; }

            public bool ManualNext { get; }

            public Action<TutorialState> OnEnter { get; }

            public Action<Company> OnDone { get; }

            public string Allow { get; set; }
        }

        private readonly struct PanelLayout
        {
            public PanelLayout(Rect panel, Rect avatar, Rect text, Rect skip, Rect next, Rect counter, bool hasNext)
            {
                Panel = panel;
                Avatar = avatar;
                Text = text;
                Skip = skip;
                Next = next;
                Counter = counter;
                HasNext = hasNext;
            }

            public Rect Panel { get; }

            public Rect Avatar { get; }

            public Rect Text { get; }

            public Rect Skip { get; }

            public Rect Next { get; }

            public Rect Counter { get; }

            public bool HasNext { get; }
        }
    }

    public readonly struct TutorialState
    {
        public TutorialState(Company company, bool editing, ITab openTab)
        {
            Company = company;
            Editing = editing;
            OpenTab = openTab;
        }

        public Company Company { get; }

        public bool Editing { get; }

        public ITab OpenTab { get; }
    }
}
