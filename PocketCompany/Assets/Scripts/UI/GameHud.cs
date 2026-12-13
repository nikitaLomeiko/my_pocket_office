using System.Globalization;
using System.Linq;
using PocketCompany.Audio;
using PocketCompany.Business;
using PocketCompany.Core;
using PocketCompany.Core.Calendar;
using PocketCompany.Economy;
using PocketCompany.UI.Interior;
using PocketCompany.UI.Tabs;
using UnityEngine;

namespace PocketCompany.UI
{
    public sealed class GameHud : MonoBehaviour
    {
        private const int DockIconBase = 32;
        private const int HudIconBase = 48;
        private const int CurrencyPixelBase = 32;
        private const int BuildButtonSlot = -2;
        private const float SlotBarHeightRatio = 1.1f;
        private const int DockIconInsetPixels = 3;
        private const int DockPressSinkPixels = 2;
        private const float FlashDuration = 0.18f;
        private const float FlashPeakOpacity = 0.6f;
        private const int NoFlash = -1;
        private const float PressOffset = 3f;
        private const float OwnerAvatarUnits = 6.2f;
        private const float DateDropUnits = 0.8f;
        private const int SettingsIconBase = 32;
        private const float CurrencyIconUnits = 1.6f;
        private const float TopBarCurrencyIconUnits = 1.3f;
        private const float SettingsIconUnits = 3.2f;
        private const float LevelStarUnits = 2f;
        private const float LevelBarUnits = 8f;
        private const float LevelBarHeightUnits = 1.3f;
        private const float EdgeMarginUnits = 0.15f;
        private const long CompactThousands = 10000;
        private const long CompactMillions = 1000000;
        private const float NewsSeconds = 4f;
        private const float AlertBadgeShare = 0.38f;
        private const float ClosedPanelUnits = 15f;
        private const float ClosedButtonUnits = 3.2f;
        private const float AlertPulse = 0.08f;
        private const float AlertPulseSpeed = 6f;

        private static readonly Color AlertColor = new(0.9f, 0.2f, 0.18f, 1f);
        private static readonly Color AlertBorderColor = new(0.14f, 0.09f, 0.17f, 1f);
        private const float NewsFadeSeconds = 0.6f;
        private const float NewsMaxWidthShare = 0.6f;

        private static readonly string[] MonthNames =
        {
            "JAN", "FEB", "MAR", "APR", "MAY", "JUN",
            "JUL", "AUG", "SEP", "OCT", "NOV", "DEC"
        };

        private readonly ITab[] _dockTabs =
        {
            new WorkTab(),
            new HireTab(),
            new TeamTab(),
            new MyProjectsTab(),
            new ShopTab(),
            new CompanyTab()
        };

        private readonly OfficeScene _scene = new();

        private readonly CompletionPopup _completion = new();
        private readonly IntroScreen _intro = new();
        private readonly TutorialOverlay _tutorial = new();

        private readonly ITab _settingsTab = new SettingsTab();
        private readonly ITab _inboxTab = new InboxTab();
        private readonly ITab _questsTab = new QuestsTab();
        private readonly ITab _marketTab = new MarketTab();
        private readonly ITab _luckyTab = new LuckyTab();
        private readonly BankruptcyScreen _bankruptcy = new();
        private readonly Ads.AdOverlay _adOverlay = new();
        private readonly ProfileTab _profileTab = new();
        private readonly UiStyle _style = new();
        private GameLoop _gameLoop;
        private GameAudio _audio;
        private ITab _openTab;
        private Vector2 _modalScroll;
        private float _dragDistance;
        private int _flashSlot = NoFlash;
        private float _flashStartTime;
        private string _news;
        private GUIStyle _alertStyle;
        private Texture2D _vignette;
        private float _newsTime = float.NegativeInfinity;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _audio = GetComponent<GameAudio>();

            if (_audio == null)
            {
                _audio = gameObject.AddComponent<GameAudio>();
            }
        }

        private void Start()
        {
            if (_gameLoop != null && _gameLoop.Company != null)
            {
                AvatarLibrary.Preload(_gameLoop.Company.Candidates.Select(candidate => candidate.AvatarName));
            }
        }

        private void OnGUI()
        {
            if (_gameLoop == null || _gameLoop.Clock == null)
            {
                return;
            }

            _audio.Bind(_gameLoop.Company.Wallet);

            var mayClick = Event.current.type == EventType.MouseUp
                && GUIUtility.hotControl != 0
                && GUIUtility.hotControl != UiWidgets.ActiveSlider;

            _style.Refresh();

            _audio.MusicMuted = _gameLoop.Company.Onboarding < OnboardingStage.Tutorial;
            _audio.IsNight = !_gameLoop.Company.IsOfficeOpen;

            if (_gameLoop.Company.Onboarding < OnboardingStage.Tutorial)
            {
                _intro.Draw(new UiContext(_gameLoop, _style), _audio);
                return;
            }

            _tutorial.Update(new TutorialState(_gameLoop.Company, _scene.IsEditing, _openTab));
            _completion.Pull(_gameLoop.Company, _audio);

            if (_gameLoop.Company.TryTakeBreakdown())
            {
                _audio.PlayBroken();
                _scene.Shake();
            }

            if (Ads.AdService.IsShowing)
            {
                _audio.MusicMuted = true;
                _adOverlay.HandleInput();
                _adOverlay.Draw(_style);
                return;
            }

            var bankrupt = _gameLoop.Company.IsBankrupt;

            if (bankrupt && _openTab != null && !(_openTab is ShopTab))
            {
                _openTab = null;
            }

            var showBankruptcy = bankrupt && _openTab == null;

            if (showBankruptcy)
            {
                _bankruptcy.HandleInput();
            }
            else
            {
                _completion.HandleInput(_style);
                _tutorial.HandleInput(new UiContext(_gameLoop, _style));
            }

            var eventType = Event.current.type;

            if (!showBankruptcy || eventType == EventType.Repaint || eventType == EventType.Layout)
            {
                DrawHud();
                DrawNews();
            }

            if (ShopRedirect.Consume())
            {
                OpenGoldShop();
            }

            if (showBankruptcy)
            {
                _bankruptcy.Draw(new UiContext(_gameLoop, _style), OpenGoldShop);
                return;
            }
            _tutorial.Draw(new UiContext(_gameLoop, _style));
            _completion.Draw(new UiContext(_gameLoop, _style), _audio);

            if (mayClick && GUIUtility.hotControl == 0 && Event.current.type == EventType.Used)
            {
                _audio.PlayClick();
            }
        }

        private void DrawHud()
        {

            _style.Refresh();

            var context = new UiContext(_gameLoop, _style);

            var layout = HudLayout.Calculate();
            var buildButton = BuildButtonRect(layout.DockScale);
            var slotBar = SlotBarRect(buildButton);

            if (_scene.IsEditing)
            {
                Spotlight.Mark("buildbar", slotBar);
            }

            if (_openTab == null)
            {
                Spotlight.Mark("world", WorldArea(layout, slotBar));
                _scene.DrawWorld(context, WorldArea(layout, slotBar));
            }

            if (context.Company.IsBoosted)
            {
                DrawBoostVignette(style: _style, company: context.Company);
            }

            if (!_scene.IsEditing)
            {
                DrawDock(context, layout.TabBar, layout.DockScale);
            }

            if (_openTab != null)
            {
                DrawModal(context, layout.Modal);
                return;
            }

            _blockedRect = _scene.InspectorPanel;
            DrawTopBar(context, layout);
            _blockedRect = Rect.zero;

            if (!_scene.IsEditing && !context.Company.IsOfficeOpen)
            {
                DrawClosedPanel(context, layout);
            }


            _scene.ReservedArea = buildButton;
            _scene.DrawControls(context, slotBar);

            if (!_scene.IsEditing)
            {
                DrawCashOffer(context, layout);
            }
            DrawBuildButton(buildButton, layout.DockScale);

            if (!_completion.IsVisible)
            {
                _scene.HandleInput(context);
            }
        }

        private const float FirstCashOfferSeconds = 180f;
        private const float CashOfferEverySeconds = 360f;
        private const float CashOfferVisibleSeconds = 25f;

        private float _cashOfferAt = FirstCashOfferSeconds;

        private void DrawCashOffer(UiContext context, HudLayout layout)
        {
            var company = context.Company;
            var now = Time.unscaledTime;

            if (company.IsOnboarding || !company.CanWatchAd(AdPlacement.FreeCash) || now < _cashOfferAt)
            {
                return;
            }

            if (now > _cashOfferAt + CashOfferVisibleSeconds)
            {
                _cashOfferAt = now + CashOfferEverySeconds;
                return;
            }

            var style = context.Style;
            var unit = style.FontSize;
            var width = Mathf.Round(unit * 15f);
            var buttonHeight = Mathf.Round(unit * 3f);
            var text = new GUIContent(Loc.T($"Free {WorkCard.FormatMoney(company.FreeCashAmount)} for watching an ad!"));
            var textHeight = UiWidgets.SpacedHeight(text.text, style.CenteredLabel, width - unit * 1.6f - unit * 2.2f);
            var height = unit * 0.8f * 3f + textHeight + buttonHeight;
            var rect = Snap(new Rect(layout.TabBar.xMax + unit, Mathf.Round(Screen.height * 0.55f - height / 2f), width, height));
            var close = Snap(new Rect(rect.xMax - unit * 2.2f, rect.y + unit * 0.3f, unit * 1.9f, unit * 1.9f));
            var y = rect.y + unit * 0.8f;

            _scene.AddBlocker(rect);
            GUI.Box(rect, GUIContent.none, style.Card);
            UiWidgets.DrawSpaced(new Rect(rect.x + unit * 0.8f, y, width - unit * 1.6f - unit * 2.2f, textHeight), text.text, style.CenteredLabel);
            y += textHeight + unit * 0.8f;

            if (UiButton.Draw(new Rect(rect.x + unit * 0.8f, y, width - unit * 1.6f, buttonHeight), new GUIContent(Loc.T("WATCH AD"), style.Icon("ad")), style.Button))
            {
                _cashOfferAt = now + CashOfferEverySeconds;
                Ads.AdService.ShowRewarded(() => company.RewardAd(AdPlacement.FreeCash));
            }

            if (IconButton(close, style.Icon("close")))
            {
                _cashOfferAt = now + CashOfferEverySeconds;
            }
        }

        private void DrawBoostVignette(UiStyle style, Company company)
        {
            _vignette ??= BuildVignette();

            var previous = GUI.color;
            var pulse = 0.85f + 0.15f * Mathf.Sin(Time.unscaledTime * 2.5f);

            GUI.color = new Color(0.35f, 1f, 0.45f, pulse);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _vignette, ScaleMode.StretchToFill);
            GUI.color = previous;

            var text = new GUIContent(Loc.T($"x{GoldItems.BoostMultiplier:0} TIME  {Mathf.CeilToInt(company.BoostHoursLeft)} h"), style.Icon("item_boost"));
            var size = style.CenteredLabel.CalcSize(text);
            var rect = Snap(new Rect(Screen.width / 2f - size.x / 2f - style.FontSize, Screen.height - size.y - style.FontSize * 2.4f, size.x + style.FontSize * 2f, size.y + style.FontSize * 0.6f));

            GUI.Box(rect, GUIContent.none, style.Card);
            GUI.Label(rect, text, style.CenteredLabel);
        }

        private static Texture2D BuildVignette()
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color[size * size];

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = (x + 0.5f) / size * 2f - 1f;
                    var dy = (y + 0.5f) / size * 2f - 1f;
                    var distance = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) * 0.6f + Mathf.Sqrt(dx * dx + dy * dy) * 0.4f;
                    var alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 1.05f, distance)) * 0.55f;
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        private void DrawClosedPanel(UiContext context, HudLayout layout)
        {
            var style = context.Style;
            var company = context.Company;
            var clock = _gameLoop.Clock;
            var hours = company.HoursUntilOpen();
            var cost = company.SkipCost(hours);
            var openAt = clock.Hour + hours;
            var openDay = Core.Calendar.GameClock.DayOfWeekOf(clock.Day + openAt / Core.Calendar.GameClock.HoursPerDay);
            var openHour = openAt % Core.Calendar.GameClock.HoursPerDay;
            var padding = style.FontSize * 0.8f;
            var width = Mathf.Round(style.FontSize * ClosedPanelUnits);
            var inner = width - padding * 2f;
            var powerOff = company.IsPowerOff;
            var title = new GUIContent(powerOff ? Loc.T("POWER IS OFF") : Loc.T("OFFICE CLOSED"));
            var when = new GUIContent(powerOff
                ? Loc.T($"{company.UnpaidBillCount} unpaid bills.\nThe team stays home.")
                : Loc.T($"Opens {openDay.ToString().Substring(0, 3)} {openHour:00}:00\nin {hours} h"));
            var titleHeight = style.CenteredLabel.CalcHeight(title, inner);
            var whenHeight = style.SmallMutedCenteredLabel.CalcHeight(when, inner);
            var buttonHeight = Mathf.Round(style.FontSize * ClosedButtonUnits);
            var adSkip = !powerOff && company.CanWatchAd(AdPlacement.SkipNight);
            var height = padding * 2f + titleHeight + whenHeight + buttonHeight + padding + (adSkip ? buttonHeight + padding * 0.5f : 0f);
            var edge = Mathf.Round(style.FontSize * EdgeMarginUnits);
            var rect = Snap(new Rect(Screen.width - edge - width, Mathf.Round(Screen.height / 2f - height / 2f), width, height));
            var y = rect.y + padding;

            GUI.Box(rect, GUIContent.none, style.Card);
            GUI.Label(new Rect(rect.x + padding, y, inner, titleHeight), title, style.CenteredLabel);
            y += titleHeight;
            GUI.Label(new Rect(rect.x + padding, y, inner, whenHeight), when, style.SmallMutedCenteredLabel);
            y += whenHeight + padding;

            var button = Snap(new Rect(rect.x + padding, y, inner, buttonHeight));

            if (powerOff)
            {
                if (UiButton.Draw(button, new GUIContent(Loc.T($"PAY {WorkCard.FormatMoney(company.UnpaidTotal)}"), style.Icon("money")), style.Button))
                {
                    ShopRedirect.Pay(company.Wallet.CanAfford(CurrencyType.Dollars, company.UnpaidTotal), () => company.TryPayAllBills());
                }

                return;
            }

            if (UiButton.Draw(button, new GUIContent(Loc.T($"SKIP  {cost}"), style.Icon("coin_gold")), style.Button))
            {
                ShopRedirect.Pay(company.Wallet.CanAfford(CurrencyType.GoldCoins, cost), () => _gameLoop.TrySkipClosedTime());
            }

            if (adSkip)
            {
                var adButton = Snap(new Rect(button.x, button.yMax + padding * 0.5f, button.width, button.height));

                if (UiButton.Draw(adButton, new GUIContent(Loc.T($"SKIP FOR AD ({company.AdsLeft(AdPlacement.SkipNight)})"), style.Icon("ad")), style.Button))
                {
                    Ads.AdService.ShowRewarded(() => _gameLoop.SkipClosedTimeForAd());
                }
            }
        }

        private void DrawNews()
        {
            var age = Time.unscaledTime - _newsTime;

            if ((_news == null || age > NewsSeconds) && _gameLoop.Company.TryTakeNews(out var next))
            {
                _news = next;
                _newsTime = Time.unscaledTime;
                age = 0f;
            }

            if (_news == null || age > NewsSeconds)
            {
                return;
            }

            var style = _style;
            var content = new GUIContent(Loc.T(_news));
            var padding = style.FontSize * 0.8f;
            var width = Mathf.Min(style.CenteredLabel.CalcSize(content).x, Screen.width * NewsMaxWidthShare);
            var height = style.CenteredLabel.CalcHeight(content, width);
            var top = HudLayout.Calculate().TopBar.yMax + padding;
            var rect = Snap(new Rect(Screen.width / 2f - width / 2f - padding, top, width + padding * 2f, height + padding));
            var previousColor = GUI.color;

            GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01((NewsSeconds - age) / NewsFadeSeconds));
            GUI.Box(rect, GUIContent.none, style.Card);
            GUI.Label(rect, content, style.CenteredLabel);
            GUI.color = previousColor;
        }

        private Rect WorldArea(HudLayout layout, Rect slotBar)
        {
            if (!_scene.IsEditing)
            {
                return layout.World;
            }

            var top = layout.TopBar.yMax;
            return new Rect(0f, top, Screen.width, slotBar.y - OfficeScene.TabRowHeight(_style) - top);
        }

        private Rect BuildButtonRect(float scale)
        {
            var edge = Mathf.Round(_style.FontSize * EdgeMarginUnits);
            var width = HudLayout.DockButtonWidth * scale;
            var height = HudLayout.DockButtonHeight * scale;

            return Snap(new Rect(Screen.width - edge - width, Screen.height - edge - height, width, height));
        }

        private Rect SlotBarRect(Rect buildButton)
        {
            var edge = Mathf.Round(_style.FontSize * EdgeMarginUnits);
            var height = Mathf.Round(buildButton.height * SlotBarHeightRatio);
            return new Rect(edge, buildButton.yMax - height, buildButton.x - edge * 2f, height);
        }

        private void OpenGoldShop()
        {
            var shop = _dockTabs.OfType<ShopTab>().First();
            shop.ShowGold();

            if (_openTab != shop)
            {
                Open(shop);
            }
        }

        private void Open(ITab tab)
        {
            if (_scene.IsEditing)
            {
                _scene.ToggleEditing();
            }

            _openTab = tab;
            _modalScroll = Vector2.zero;
        }

        private void DrawTopBar(UiContext context, HudLayout layout)
        {
            var area = layout.TopBar;
            var style = context.Style;
            var gap = style.FontSize * 0.4f;
            var edge = Mathf.Round(style.FontSize * EdgeMarginUnits);
            var iconSize = HudLayout.CrispSize(style.FontSize * SettingsIconUnits, SettingsIconBase);

            var settingsRect = new Rect(Screen.width - edge - iconSize, edge, iconSize, iconSize);

            if (IconButton(settingsRect, style.Icon("settings")))
            {
                Open(_settingsTab);
            }

            var inboxRect = new Rect(settingsRect.x, settingsRect.yMax + gap, iconSize, iconSize);
            Spotlight.Mark("inbox", inboxRect);

            if (IconButton(inboxRect, style.Icon("inbox")))
            {
                Open(_inboxTab);
            }

            if (context.Company.UnpaidBillCount > 0)
            {
                DrawAlertBadge(style, inboxRect);
            }

            var questsRect = new Rect(settingsRect.x, inboxRect.yMax + gap, iconSize, iconSize);

            if (IconButton(questsRect, style.Icon("quests")))
            {
                Open(_questsTab);
            }

            if (context.Company.ClaimableQuestCount > 0)
            {
                DrawAlertBadge(style, questsRect);
            }

            var marketRect = new Rect(settingsRect.x, questsRect.yMax + gap, iconSize, iconSize);

            Spotlight.Mark("market", marketRect);

            if (IconButton(marketRect, style.Icon("market")))
            {
                Open(_marketTab);
            }

            var luckyRect = new Rect(settingsRect.x, marketRect.yMax + gap, iconSize, iconSize);

            if (IconButton(luckyRect, style.Icon("lucky")))
            {
                Open(_luckyTab);
            }

            if (context.Company.Tickets > 0)
            {
                DrawAlertBadge(style, luckyRect);
            }

            var currencyIconSize = HudLayout.CrispSize(style.FontSize * TopBarCurrencyIconUnits, CurrencyPixelBase);
            var rowTop = settingsRect.center.y - currencyIconSize / 2f;
            var currencyLeft = DrawCurrencies(context, settingsRect.x - gap * 2f, rowTop, currencyIconSize, gap);
            var rowBottom = Mathf.Max(settingsRect.yMax, rowTop + currencyIconSize);

            var avatar = OwnerAvatarRect(context.Style, area);
            DrawOwnerAvatar(context, avatar);
            Spotlight.Mark("profile", avatar);

            if (UiButton.Draw(avatar, GUIContent.none, GUIStyle.none))
            {
                _profileTab.Reset();
                Open(_profileTab);
            }
            var ownerRight = DrawOwnerInfo(context, avatar, gap);
            var dateTop = area.y + Mathf.Round(context.Style.FontSize * DateDropUnits);
            var dateArea = new Rect(ownerRight + gap * 3f, dateTop, area.xMax - ownerRight - gap * 3f, area.height);

            DrawDateTime(context, dateArea, currencyLeft - gap, rowBottom + gap, gap);
        }

        private static Rect OwnerAvatarRect(UiStyle style, Rect topBar)
        {
            var size = HudLayout.CrispSize(Mathf.Min(style.FontSize * OwnerAvatarUnits, topBar.height), CurrencyPixelBase);
            return Snap(new Rect(topBar.x, topBar.y, size, size));
        }

        private float DockGroupHeight(float scale)
        {
            var buttonHeight = HudLayout.DockButtonHeight * scale;
            var gap = HudLayout.DockGap * scale;
            return _dockTabs.Length * buttonHeight + (_dockTabs.Length - 1) * gap;
        }

        private float DockGroupTop(UiStyle style, Rect area, float scale)
        {
            var groupHeight = DockGroupHeight(scale);
            var centered = Mathf.Round(area.center.y - groupHeight / 2f);
            return Mathf.Max(area.y, Mathf.Min(centered, area.yMax - groupHeight));
        }

        private static void DrawOwnerAvatar(UiContext context, Rect frame)
        {
            var style = context.Style;
            var inset = style.PixelScale * 2f;

            GUI.Box(frame, GUIContent.none, style.PhotoFrame);
            AvatarLibrary.DrawPortrait(
                Snap(new Rect(frame.x + inset, frame.y + inset, frame.width - inset * 2f, frame.height - inset * 2f)),
                context.Company.Owner.AvatarName);
        }

        private static float DrawOwnerInfo(UiContext context, Rect avatar, float gap)
        {
            var style = context.Style;
            var owner = context.Company.Owner;
            var points = context.Company.ReputationPoints;
            var level = CompanyLevel.Level(points);
            var (current, needed) = CompanyLevel.Progress(points);
            var name = new GUIContent(owner.Name);
            var company = new GUIContent(owner.CompanyName.ToUpperInvariant());
            var nameSize = style.ValueLabel.CalcSize(name);
            var companySize = style.SmallMutedLabel.CalcSize(company);
            var starSize = HudLayout.CrispSize(style.FontSize * LevelStarUnits, CurrencyPixelBase);
            var barHeight = Mathf.Round(style.FontSize * LevelBarHeightUnits);
            var barWidth = Mathf.Round(style.FontSize * LevelBarUnits);
            var lineGap = Mathf.Round(style.FontSize * 0.2f);
            var left = avatar.xMax + gap * 2f;
            var total = nameSize.y + companySize.y + lineGap + starSize;
            var top = Mathf.Round(avatar.center.y - total / 2f);
            var starRect = Snap(new Rect(left, top + nameSize.y + companySize.y + lineGap, starSize, starSize));
            var numberRect = new Rect(starRect.x, starRect.y + starSize * 0.06f, starSize, starSize);
            var shadowOffset = style.PixelScale / 2f;
            var barRect = Snap(new Rect(starRect.xMax + gap, starRect.center.y - barHeight / 2f, barWidth, barHeight));

            GUI.Label(new Rect(left, top, nameSize.x, nameSize.y), name, style.ValueLabel);
            GUI.Label(new Rect(left, top + nameSize.y, companySize.x, companySize.y), company, style.SmallMutedLabel);
            GUI.DrawTexture(starRect, style.Icon("level_star"), ScaleMode.ScaleToFit);
            GUI.Label(new Rect(numberRect.x + shadowOffset, numberRect.y + shadowOffset, numberRect.width, numberRect.height), level.ToString(), style.MeterShadow);
            GUI.Label(numberRect, level.ToString(), style.MeterLabel);
            UiWidgets.DrawMeter(
                style,
                barRect,
                needed > 0 ? current / (float)needed : 1f,
                style.GoldValueLabel.normal.textColor,
                $"{current}/{needed}");

            return Mathf.Max(left + Mathf.Max(nameSize.x, companySize.x), barRect.xMax);
        }

        private static void DrawDateTime(UiContext context, Rect area, float freeRight, float belowRowTop, float gap)
        {
            var style = context.Style;
            var clock = context.Clock;
            var date = clock.Date;
            var lineHeight = style.FontSize * 1.5f;
            var dateText = $"{date.Day:00} {Loc.T(MonthNames[date.Month - 1])} {date.Year}";
            var dateWidth = style.Header.CalcSize(new GUIContent(dateText)).x;
            var top = area.x + dateWidth <= freeRight ? area.y : belowRowTop;

            GUI.Label(new Rect(area.x, top, area.width, lineHeight), dateText, style.Header);
            GUI.Label(new Rect(area.x, top + lineHeight + gap, area.width, lineHeight), $"{clock.Hour:00}:{clock.Minute:00}", style.Label);
        }

        private static string FormatAmount(long value)
        {
            if (value < 0)
            {
                return "-" + FormatAmount(-value);
            }

            if (value < CompactThousands)
            {
                return value.ToString("N0", CultureInfo.InvariantCulture);
            }

            if (value < CompactMillions)
            {
                return (value / 1000d).ToString("0.#", CultureInfo.InvariantCulture) + "K";
            }

            return (value / 1000000d).ToString("0.#", CultureInfo.InvariantCulture) + "M";
        }

        private float DrawCurrencies(UiContext context, float rightEdge, float top, float iconSize, float gap)
        {
            var style = context.Style;
            var wallet = context.Company.Wallet;
            var dollars = FormatAmount(wallet.GetBalance(CurrencyType.Dollars));
            var gold = FormatAmount(wallet.GetBalance(CurrencyType.GoldCoins));

            var goldWidth = iconSize + gap + style.ValueLabel.CalcSize(new GUIContent(gold)).x;
            var dollarsWidth = iconSize + gap + style.ValueLabel.CalcSize(new GUIContent(dollars)).x;

            var total = context.Company.WorkstationCount;
            var seated = context.Company.SeatedCount;
            var workplaces = $"{seated}/{total}";
            var workplacesWidth = iconSize + gap + style.ValueLabel.CalcSize(new GUIContent(workplaces)).x;

            var goldLeft = rightEdge - goldWidth;
            var dollarsLeft = goldLeft - gap * 2f - dollarsWidth;
            var workplacesLeft = dollarsLeft - gap * 2f - workplacesWidth;
            var workplacesStyle = seated >= total ? style.WarningValueLabel : style.ValueLabel;

            DrawCurrencyRow(new Rect(workplacesLeft, top, workplacesWidth, iconSize), style.Icon("workplace"), workplaces, workplacesStyle, gap);
            DrawCurrencyRow(new Rect(dollarsLeft, top, dollarsWidth, iconSize), style.Icon("money"), dollars, wallet.GetBalance(CurrencyType.Dollars) < 0 ? style.WarningValueLabel : style.ValueLabel, gap);
            _completion.Target = new Rect(dollarsLeft, top, iconSize, iconSize);
            DrawExpense(context, new Rect(dollarsLeft, top, dollarsWidth, iconSize));
            DrawCurrencyRow(new Rect(goldLeft, top, goldWidth, iconSize), style.Icon("coin_gold"), gold, style.GoldValueLabel, gap);
            _completion.GoldTarget = new Rect(goldLeft, top, iconSize, iconSize);

            return workplacesLeft;
        }

        private const float ExpenseSeconds = 3f;

        private long _expense;
        private float _expenseTime = float.NegativeInfinity;

        private void DrawExpense(UiContext context, Rect money)
        {
            if (Event.current.type == EventType.Repaint && context.Company.TryTakeExpense(out var amount))
            {
                _expense = amount;
                _expenseTime = Time.unscaledTime;
            }

            var age = Time.unscaledTime - _expenseTime;

            if (age > ExpenseSeconds)
            {
                return;
            }

            var style = context.Style;
            var text = new GUIContent(Loc.T($"-{WorkCard.FormatMoney(_expense)} salaries"));
            var size = style.WarningValueLabel.CalcSize(text);
            var drop = style.FontSize * 1.5f * (age / ExpenseSeconds);
            var rect = new Rect(money.center.x - size.x / 2f, money.yMax + style.FontSize * 0.4f + drop, size.x, size.y);
            var previous = GUI.color;

            GUI.color = new Color(1f, 1f, 1f, 1f - age / ExpenseSeconds);
            GUI.Label(rect, text, style.WarningValueLabel);
            GUI.color = previous;
        }

        private void DrawDock(UiContext context, Rect area, float scale)
        {
            var style = context.Style;

            var buttonWidth = HudLayout.DockButtonWidth * scale;
            var buttonHeight = HudLayout.DockButtonHeight * scale;
            var gap = HudLayout.DockGap * scale;
            var groupTop = DockGroupTop(style, area, scale);
            var buttonLeft = Mathf.Round(area.center.x - buttonWidth / 2f);


            for (var i = 0; i < _dockTabs.Length; i++)
            {
                var button = Snap(new Rect(buttonLeft, groupTop + i * (buttonHeight + gap), buttonWidth, buttonHeight));
                DrawDockButton(style, button, _dockTabs[i], i, scale);
            }
        }

        private void DrawBuildButton(Rect button, float scale)
        {
            Spotlight.Mark("build", button);

            if (DrawDockButtonFace(_style, button, "tab_place", _scene.IsEditing, BuildButtonSlot, scale))
            {
                _scene.ToggleEditing();
            }
        }

        private void DrawDockButton(UiStyle style, Rect button, ITab tab, int slot, float scale)
        {
            Spotlight.Mark("dock_" + tab.GetType().Name, button);

            if (tab is MyProjectsTab)
            {
                _completion.IncomeSource = button;
            }

            var clicked = DrawDockButtonFace(style, button, tab.IconName, tab == _openTab, slot, scale);

            if (tab is MyProjectsTab && _gameLoop.Company.Projects.Any(project => project.IsBroken))
            {
                DrawAlertBadge(style, button);
            }

            if (!clicked)
            {
                return;
            }

            if (tab == _openTab)
            {
                _openTab = null;
            }
            else
            {
                StartFlash(slot);
                Open(tab);
            }
        }

        private void DrawAlertBadge(UiStyle style, Rect button)
        {
            var pulse = 1f + AlertPulse * Mathf.Sin(Time.unscaledTime * AlertPulseSpeed);
            var size = Mathf.Round(button.width * AlertBadgeShare * pulse);
            var border = Mathf.Max(1f, Mathf.Round(size * 0.12f));
            var rect = Snap(new Rect(button.xMax - size * 0.7f, button.y - size * 0.3f, size, size));
            var inner = new Rect(rect.x + border, rect.y + border, rect.width - border * 2f, rect.height - border * 2f);
            var previousColor = GUI.color;

            if (_alertStyle == null || _alertStyle.fontSize != Mathf.RoundToInt(size * 0.6f))
            {
                _alertStyle = new GUIStyle(style.CenteredLabel) { fontSize = Mathf.RoundToInt(size * 0.6f), wordWrap = false, padding = new RectOffset() };
                _alertStyle.normal.textColor = Color.white;
            }

            GUI.color = AlertBorderColor;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = AlertColor;
            GUI.DrawTexture(inner, Texture2D.whiteTexture);
            GUI.color = previousColor;
            GUI.Label(rect, "!", _alertStyle);
        }

        private bool DrawDockButtonFace(UiStyle style, Rect button, string iconName, bool active, int slot, float scale)
        {
            var pressed = UiWidgets.IsHeld(button) || IsFlashing(slot) || active;
            var sink = pressed ? DockPressSinkPixels * scale : 0;
            var buttonTexture = style.Image(pressed ? "dock_button_pressed" : "dock_button");
            var iconSize = DockIconBase * scale;
            var iconRect = new Rect(
                button.x + DockIconInsetPixels * scale,
                button.y + DockIconInsetPixels * scale + sink,
                iconSize,
                iconSize);

            GUI.DrawTexture(button, buttonTexture, ScaleMode.StretchToFill);
            GUI.DrawTexture(Snap(iconRect), style.Icon(iconName), ScaleMode.ScaleToFit);
            DrawFlash(style, button, slot);

            return UiButton.Draw(button, GUIContent.none, GUIStyle.none);
        }

        private void StartFlash(int slotIndex)
        {
            _flashSlot = slotIndex;
            _flashStartTime = Time.unscaledTime;
        }

        private bool IsFlashing(int slotIndex)
        {
            return _flashSlot == slotIndex && Time.unscaledTime - _flashStartTime < FlashDuration;
        }

        private void DrawFlash(UiStyle style, Rect button, int slotIndex)
        {
            if (_flashSlot != slotIndex)
            {
                return;
            }

            var progress = (Time.unscaledTime - _flashStartTime) / FlashDuration;

            if (progress >= 1f)
            {
                return;
            }

            var previousColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, FlashPeakOpacity * (1f - progress));
            GUI.DrawTexture(button, style.Image("dock_button_flash"), ScaleMode.StretchToFill);
            GUI.color = previousColor;
        }

        private void DrawModal(UiContext context, Rect area)
        {
            var style = context.Style;
            var tab = _openTab;
            var inset = style.FontSize * 0.75f;
            var titleIconSize = PixelSize(style.FontSize * 2f, DockIconBase);
            var closeSize = PixelSize(style.FontSize * 2f, HudIconBase);
            var headerHeight = Mathf.Max(titleIconSize, closeSize);

            GUI.DrawTexture(area, style.ModalBackground, ScaleMode.StretchToFill);

            var iconTexture = style.Icon(tab.IconName);
            var iconBase = iconTexture != null && iconTexture.width == HudIconBase ? HudIconBase : DockIconBase;
            var iconSize = PixelSize(style.FontSize * 2f, iconBase);

            GUI.DrawTexture(Snap(new Rect(area.x + inset, inset, iconSize, iconSize)), iconTexture, ScaleMode.ScaleToFit);
            GUI.Label(
                new Rect(area.x + inset * 2f + iconSize, inset, area.width - iconSize - closeSize - inset * 4f, headerHeight),
                Loc.Upper(tab.Title),
                style.TitleLabel);

            var closeRect = new Rect(area.xMax - inset - closeSize, inset, closeSize, closeSize);
            Spotlight.Mark("close", closeRect);
            var gap = style.FontSize * 0.4f;
            var currencyIconSize = HudLayout.CrispSize(style.FontSize * CurrencyIconUnits, CurrencyPixelBase);

            DrawCurrencies(
                context,
                closeRect.x - gap * 2f,
                closeRect.center.y - currencyIconSize / 2f,
                currencyIconSize,
                gap);

            if (IconButton(closeRect, style.Icon("close")))
            {
                _openTab = null;
                return;
            }

            var bodyTop = inset * 2f + headerHeight;
            var body = new Rect(area.x + inset, bodyTop, area.width - inset * 2f, area.height - bodyTop - inset);

            context.ContentWidth = body.width;

            if (tab is IPanelTab panelTab)
            {
                panelTab.DrawPanel(context, body);
                return;
            }

            UiWidgets.DragScroll(body, ref _modalScroll, ref _dragDistance, style);

            GUILayout.BeginArea(body);
            _modalScroll = GUILayout.BeginScrollView(
                _modalScroll,
                false,
                false,
                GUIStyle.none,
                GUIStyle.none,
                GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(body.width));
            tab.Draw(context);
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();

            _modalScroll.x = 0f;
        }

        private static void DrawCurrencyRow(Rect area, Texture2D icon, string value, GUIStyle labelStyle, float gap)
        {
            GUI.DrawTexture(Snap(new Rect(area.x, area.y, area.height, area.height)), icon, ScaleMode.ScaleToFit);
            GUI.Label(
                new Rect(area.x + area.height + gap, area.y, area.width - area.height - gap, area.height),
                value,
                labelStyle);
        }

        private static Rect _blockedRect;

        private static bool IconButton(Rect rect, Texture2D icon)
        {
            if (Event.current.isMouse && _blockedRect.Contains(Event.current.mousePosition))
            {
                GUI.DrawTexture(Snap(rect), icon, ScaleMode.ScaleToFit);
                return false;
            }

            var offset = UiWidgets.IsHeld(rect) ? PressOffset : 0f;

            GUI.DrawTexture(Snap(new Rect(rect.x, rect.y + offset, rect.width, rect.height)), icon, ScaleMode.ScaleToFit);
            return UiButton.Draw(rect, GUIContent.none, GUIStyle.none);
        }


        private static Rect Snap(Rect rect)
        {
            return new Rect(Mathf.Round(rect.x), Mathf.Round(rect.y), Mathf.Round(rect.width), Mathf.Round(rect.height));
        }

        private static float PixelSize(float desired, int baseSize)
        {
            return Mathf.Max(1, Mathf.FloorToInt(desired / baseSize)) * baseSize;
        }
    }
}
