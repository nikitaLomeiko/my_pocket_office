using System.Collections.Generic;
using System.Linq;
using PocketCompany.Audio;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI
{
    public sealed class CompletionPopup
    {
        private const float DimAlpha = 0.6f;
        private const float PopSeconds = 0.3f;
        private const float PopStartScale = 0.8f;
        private const float CardWidthUnits = 26f;
        private const float CardMaxWidthShare = 0.6f;
        private const float IconUnits = 4f;
        private const float RewardIconUnits = 2.2f;
        private const float ButtonWidthUnits = 9f;
        private const float ButtonHeightUnits = 3f;
        private const float GlowSeconds = 1.6f;
        private const float CoinSeconds = 0.9f;
        private const float CoinStagger = 0.07f;
        private const float CoinUnits = 2.2f;
        private const float CoinArcUnits = 8f;
        private const float CoinSpreadUnits = 3f;
        private const long DollarsPerCoin = 100;
        private const int MinCoins = 6;
        private const int MaxCoins = 16;
        private const int MinIncomeCoins = 3;
        private const int MaxIncomeCoins = 8;
        private const float IncomeSpreadShare = 0.4f;
        private const float BurstSpreadUnits = 12f;
        private const float PulseSeconds = 0.25f;
        private const float PulseScale = 0.5f;
        private const float FloatSeconds = 1.4f;
        private const float FloatRiseUnits = 3f;

        private static readonly Color HeaderColor = new(1f, 0.84f, 0.3f, 1f);
        private static readonly Color BadHeaderColor = new(1f, 0.42f, 0.38f, 1f);
        private static readonly Color GlowColor = new(1f, 0.9f, 0.45f, 1f);

        private static readonly Queue<(Vector2 Origin, WorkResult Result)> Bursts = new();

        private readonly List<Coin> _coins = new();
        private WorkResult _current;
        private float _shownAt;
        private bool _pressed;
        private float _pulseAt = float.NegativeInfinity;
        private float _goldPulseAt = float.NegativeInfinity;
        private float _floatAt = float.NegativeInfinity;
        private float _goldFloatAt = float.NegativeInfinity;
        private long _floatAmount;
        private long _goldFloatAmount;
        private GUIStyle _headerStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _rewardStyle;
        private int _styleFontSize;

        public bool IsVisible => _current != null;

        public Rect Target { get; set; }

        public Rect GoldTarget { get; set; }

        public Rect IncomeSource { get; set; }

        private Company _company;
        private bool _adPressed;

        private bool CanDouble => _current != null && _current.Kind == ResultKind.LevelUp && _company != null && _company.CanWatchAd(AdPlacement.LevelDouble);

        public void Pull(Company company, GameAudio audio)
        {
            _company = company;
            PullIncome(company);

            if (_current != null || _coins.Count > 0 || !company.TryTakeResult(out var next))
            {
                return;
            }

            _current = next;
            _shownAt = Time.unscaledTime;
            _pressed = false;

            if (next.Kind == ResultKind.LevelUp)
            {
                audio.PlayLevelUp();
            }
            else if (next.IsBad)
            {
                audio.PlayBroken();
            }
            else
            {
                audio.PlayVictory();
            }
        }

        public static void RequestBurst(Vector2 origin, WorkResult result)
        {
            Bursts.Enqueue((origin, result));
        }

        private void PullIncome(Company company)
        {
            while (Bursts.Count > 0)
            {
                var (origin, result) = Bursts.Dequeue();
                var count = Mathf.Clamp((int)(result.Reward / DollarsPerCoin), MinCoins, MaxCoins);
                LaunchCoins(result, origin, BurstSpreadUnits, count, false, result.Reward, 0f, true);
            }

            while (company.TryTakeIncome(out var income))
            {
                var origin = IncomeSource.size == Vector2.zero
                    ? new Vector2(Screen.width * 0.1f, Screen.height * 0.5f)
                    : IncomeSource.center;
                var count = Mathf.Clamp((int)(income.Reward / DollarsPerCoin), MinIncomeCoins, MaxIncomeCoins);

                LaunchCoins(income, origin, IncomeSource.width * IncomeSpreadShare / CoinSpreadUnits, count, false, income.Reward, 0f, true);
            }
        }

        public void HandleInput(UiStyle style)
        {
            var current = Event.current;

            if (_current == null || current.type == EventType.Repaint || current.type == EventType.Layout)
            {
                return;
            }

            var measured = Measure(style);
            var button = measured.Button;
            var adButton = measured.AdButton;

            if (current.type == EventType.MouseDown && button.Contains(current.mousePosition))
            {
                _pressed = true;
            }
            else if (current.type == EventType.MouseDown && adButton.Contains(current.mousePosition))
            {
                _adPressed = true;
            }
            else if (current.type == EventType.MouseUp)
            {
                if (_pressed && button.Contains(current.mousePosition))
                {
                    Confirm(style);
                }
                else if (_adPressed && adButton.Contains(current.mousePosition))
                {
                    var result = _current;
                    var company = _company;
                    Confirm(style);
                    Ads.AdService.ShowRewarded(() => company.RewardAd(AdPlacement.LevelDouble, null, result));
                }

                _pressed = false;
                _adPressed = false;
            }
            else if (current.type == EventType.KeyDown && (current.keyCode == KeyCode.Return || current.keyCode == KeyCode.KeypadEnter))
            {
                Confirm(style);
            }

            if (current.isMouse || current.isKey || current.isScrollWheel || current.type == EventType.TouchDown || current.type == EventType.TouchUp)
            {
                current.Use();
            }
        }

        public void Draw(UiContext context, GameAudio audio)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            var style = context.Style;

            UpdateCoins(context.Company, audio);

            if (_current != null)
            {
                DrawCard(style);
            }

            DrawCoins(style);
            DrawTargetPulse(style.Icon("money"), Target, _pulseAt);
            DrawTargetPulse(style.Icon("coin_gold"), GoldTarget, _goldPulseAt);
            DrawFloatingAmount(style, Target, _floatAt, "+" + WorkCard.FormatMoney(_floatAmount));
            DrawFloatingAmount(style, GoldTarget, _goldFloatAt, Loc.T($"+{_goldFloatAmount} gold"));
        }

        private void Confirm(UiStyle style)
        {
            var result = _current;
            var layout = Measure(style);

            _current = null;

            if (result.Reward <= 0 && result.Gold <= 0)
            {
                result.MarkCollected();
                return;
            }

            var delay = 0f;

            if (result.Reward > 0)
            {
                var count = Mathf.Clamp((int)(result.Reward / DollarsPerCoin), MinCoins, MaxCoins);
                LaunchCoins(result, layout.Reward.center, style.FontSize, count, false, result.Reward, 0f, result.Gold <= 0);
                delay = count * CoinStagger;
            }

            if (result.Gold > 0)
            {
                var count = (int)Mathf.Clamp(result.Gold, 1, MaxCoins);
                LaunchCoins(result, layout.Reward.center, style.FontSize, count, true, result.Gold, delay, true);
            }
        }

        private void LaunchCoins(WorkResult result, Vector2 origin, float unit, int count, bool gold, long total, float delay, bool finishes)
        {
            var share = total / count;
            var now = Time.unscaledTime + delay;

            for (var i = 0; i < count; i++)
            {
                var last = i == count - 1;
                var amount = last ? total - share * (count - 1) : share;
                var angle = i / (float)count * Mathf.PI * 2f;
                var spread = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.5f) * unit * CoinSpreadUnits * Random.Range(0.4f, 1f);

                _coins.Add(new Coin(result, origin + spread, now + i * CoinStagger, amount, gold, last, last && finishes));
            }
        }

        private void UpdateCoins(Company company, GameAudio audio)
        {
            var now = Time.unscaledTime;

            for (var i = _coins.Count - 1; i >= 0; i--)
            {
                var coin = _coins[i];

                if (now - coin.StartTime < CoinSeconds)
                {
                    continue;
                }

                _coins.RemoveAt(i);

                if (coin.IsGold)
                {
                    company.TryCollectGold(coin.Result, coin.Amount);
                    _goldPulseAt = now;
                }
                else
                {
                    company.TryCollect(coin.Result, coin.Amount);
                    _pulseAt = now;
                }

                if (coin.IsGroupLast)
                {
                    audio.PlayCoin();
                }

                if (coin.IsGroupLast && coin.IsGold)
                {
                    _goldFloatAmount = coin.Result.Gold;
                    _goldFloatAt = now;
                }
                else if (coin.IsGroupLast)
                {
                    _floatAmount = coin.Result.Reward;
                    _floatAt = now;
                }

                if (coin.IsLast)
                {
                    coin.Result.MarkCollected();
                }
            }
        }

        private void DrawCard(UiStyle style)
        {
            var layout = Measure(style);
            var age = Time.unscaledTime - _shownAt;
            var pop = Mathf.Clamp01(age / PopSeconds);
            var scale = Mathf.Lerp(PopStartScale, 1f, EaseOutBack(pop));
            var previousColor = GUI.color;
            var previousMatrix = GUI.matrix;

            GUI.color = new Color(0f, 0f, 0f, DimAlpha * pop);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = new Color(1f, 1f, 1f, pop);

            GUIUtility.ScaleAroundPivot(Vector2.one * scale, layout.Card.center);
            var bad = _current.IsBad;

            if (!bad)
            {
                DrawGlow(style, layout.Icon, age);
            }

            GUI.Box(layout.Card, GUIContent.none, style.Card);
            _headerStyle.normal.textColor = bad ? BadHeaderColor : HeaderColor;
            GUI.Label(layout.Header, Header(), _headerStyle);

            if (_current.AvatarName != null)
            {
                GUI.Box(layout.Icon, GUIContent.none, style.PhotoFrame);
                AvatarLibrary.DrawPortrait(layout.Icon, _current.AvatarName);
            }
            else
            {
                var icon = style.Icon(string.IsNullOrEmpty(_current.IconName) ? (_current.IsGood ? "level_star" : "inbox") : _current.IconName);

                if (icon != null)
                {
                    GUI.DrawTexture(layout.Icon, icon, ScaleMode.ScaleToFit);
                }
            }

            GUI.Label(layout.Title, Loc.T(_current.Title), _titleStyle);
            DrawReward(style, layout.Reward);
            UiWidgets.DrawSpaced(layout.Note, Note(), style.MutedCenteredLabel);

            var hover = layout.Button.Contains(Event.current.mousePosition);
            style.Button.Draw(layout.Button, new GUIContent(Loc.T("OK")), hover, _pressed, false, false);

            if (layout.AdButton.width > 0f)
            {
                var adHover = layout.AdButton.Contains(Event.current.mousePosition);
                var adContent = new GUIContent(Loc.T("x2 FOR AD"), style.Icon("ad"));
                UiButton.Fit(layout.AdButton, adContent, style.Button).Draw(layout.AdButton, adContent, adHover, _adPressed, false, false);
            }

            GUI.matrix = previousMatrix;
            GUI.color = previousColor;
        }

        private void DrawGlow(UiStyle style, Rect icon, float age)
        {
            var previousColor = GUI.color;
            var pulse = 0.5f + 0.5f * Mathf.Sin(age * Mathf.PI * 2f / GlowSeconds);
            var size = icon.width * (1.6f + 0.2f * pulse);
            var rect = new Rect(icon.center.x - size / 2f, icon.center.y - size / 2f, size, size);
            var glow = style.Icon("level_star");

            if (glow == null)
            {
                return;
            }

            GUI.color = new Color(GlowColor.r, GlowColor.g, GlowColor.b, previousColor.a * (0.25f + 0.2f * pulse));
            GUIUtility.RotateAroundPivot(age * 20f, rect.center);
            GUI.DrawTexture(rect, glow, ScaleMode.ScaleToFit);
            GUIUtility.RotateAroundPivot(-age * 20f, rect.center);
            GUI.color = previousColor;
        }

        private void DrawReward(UiStyle style, Rect area)
        {
            var parts = new List<(Texture2D Icon, GUIContent Text)>();

            if (_current.IsProject)
            {
                parts.Add((style.Icon("money"), new GUIContent(Loc.T($"{WorkCard.FormatMoney(_current.HourlyIncome)} / hour"))));
            }

            if (_current.Salary > 0)
            {
                parts.Add((style.Icon("money"), new GUIContent(Loc.T($"{WorkCard.FormatMoney(_current.Salary)} / day"))));
            }

            if (_current.Reward > 0)
            {
                parts.Add((style.Icon("money"), new GUIContent("+" + WorkCard.FormatMoney(_current.Reward))));
            }

            if (_current.Gold > 0)
            {
                parts.Add((style.Icon("coin_gold"), new GUIContent($"+{_current.Gold}")));
            }

            var iconSize = Mathf.Round(style.FontSize * RewardIconUnits);
            var gap = style.FontSize * 0.5f;
            var partGap = style.FontSize * 2f;
            var total = parts.Sum(part => iconSize + gap + _rewardStyle.CalcSize(part.Text).x) + partGap * (parts.Count - 1);
            var left = area.center.x - total / 2f;

            foreach (var (icon, text) in parts)
            {
                var textSize = _rewardStyle.CalcSize(text);

                GUI.DrawTexture(UiWidgets.Snap(new Rect(left, area.center.y - iconSize / 2f, iconSize, iconSize)), icon, ScaleMode.ScaleToFit);
                GUI.Label(new Rect(left + iconSize + gap, area.center.y - textSize.y / 2f, textSize.x, textSize.y), text, _rewardStyle);
                left += iconSize + gap + textSize.x + partGap;
            }
        }

        private void DrawCoins(UiStyle style)
        {
            var money = style.Icon("money");
            var gold = style.Icon("coin_gold");
            var now = Time.unscaledTime;
            var size = Mathf.Round(style.FontSize * CoinUnits);
            var arc = style.FontSize * CoinArcUnits;

            foreach (var coin in _coins)
            {
                var t = (now - coin.StartTime) / CoinSeconds;

                var texture = coin.IsGold ? gold : money;
                var target = coin.IsGold ? GoldTarget : Target;

                if (t < 0f)
                {
                    DrawCoin(texture, coin.Origin, size);
                    continue;
                }

                var eased = t * t * (3f - 2f * t);
                var end = target.size == Vector2.zero ? new Vector2(Screen.width * 0.8f, 0f) : target.center;
                var control = Vector2.Lerp(coin.Origin, end, 0.5f) + Vector2.up * -arc;
                var position = Bezier(coin.Origin, control, end, eased);
                var scale = Mathf.Lerp(1.2f, 0.7f, eased);

                DrawCoin(texture, position, size * scale);
            }
        }

        private static void DrawCoin(Texture texture, Vector2 center, float size)
        {
            GUI.DrawTexture(new Rect(center.x - size / 2f, center.y - size / 2f, size, size), texture, ScaleMode.ScaleToFit);
        }

        private static void DrawTargetPulse(Texture2D icon, Rect target, float pulseAt)
        {
            var age = Time.unscaledTime - pulseAt;

            if (age > PulseSeconds || target.size == Vector2.zero)
            {
                return;
            }

            var previousColor = GUI.color;
            var fade = 1f - age / PulseSeconds;
            var size = target.height * (1f + PulseScale * fade);

            GUI.color = new Color(1f, 1f, 1f, fade);
            DrawCoin(icon, target.center, size);
            GUI.color = previousColor;
        }

        private static void DrawFloatingAmount(UiStyle style, Rect target, float floatAt, string caption)
        {
            var age = Time.unscaledTime - floatAt;

            if (age > FloatSeconds || target.size == Vector2.zero)
            {
                return;
            }

            var previousColor = GUI.color;
            var text = new GUIContent(caption);
            var size = style.GoldValueLabel.CalcSize(text);
            var rise = style.FontSize * FloatRiseUnits * (age / FloatSeconds);
            var rect = new Rect(target.center.x - size.x / 2f, target.yMax + style.FontSize * 0.5f - rise + style.FontSize * FloatRiseUnits, size.x, size.y);

            GUI.color = new Color(1f, 1f, 1f, 1f - age / FloatSeconds);
            GUI.Label(rect, text, style.GoldValueLabel);
            GUI.color = previousColor;
        }

        private string Header()
        {
            return _current.Kind switch
            {
                ResultKind.Project => Loc.T("PROJECT RELEASED!"),
                ResultKind.LevelUp => Loc.T("LEVEL UP!"),
                ResultKind.Quit => Loc.T("EMPLOYEE QUIT"),
                ResultKind.Promotion => Loc.T("PROMOTION!"),
                ResultKind.Tutorial => Loc.T("TRAINING COMPLETE!"),
                ResultKind.Event => _current.IsGood ? Loc.T("GOOD NEWS!") : Loc.T("BAD NEWS!"),
                _ => Loc.T("ORDER COMPLETE!")
            };
        }

        private string Note()
        {
            return _current.Kind switch
            {
                ResultKind.Project => Loc.T("Income arrives every game hour while the project is live."),
                ResultKind.LevelUp => Loc.T("Your company grows! Tap OK to collect the reward."),
                ResultKind.Promotion => Loc.T(_current.Detail),
                ResultKind.Tutorial => Loc.T(_current.Detail),
                ResultKind.Event => Loc.T(_current.Detail),
                ResultKind.Quit => Loc.T($"{_current.Title} burned out and is leaving the company. Pay bonuses to keep the team fresh."),
                _ => Loc.T($"+{_current.ReputationReward} reputation. Tap OK to collect the money.")
            };
        }

        private CardLayout Measure(UiStyle style)
        {
            EnsureStyles(style);

            var unit = style.FontSize;
            var width = Mathf.Min(unit * CardWidthUnits, Screen.width * CardMaxWidthShare);
            var inner = width - style.Card.padding.horizontal;
            var gap = unit * 0.8f;
            var headerHeight = _headerStyle.CalcHeight(new GUIContent(Header()), inner);
            var iconSize = Mathf.Round(unit * IconUnits);
            var titleHeight = _titleStyle.CalcHeight(new GUIContent(Loc.T(_current.Title)), inner);
            var rewardHeight = Mathf.Round(unit * RewardIconUnits);
            var noteHeight = UiWidgets.SpacedHeight(Note(), style.MutedCenteredLabel, inner);
            var buttonHeight = Mathf.Round(unit * ButtonHeightUnits);
            var height = style.Card.padding.vertical + headerHeight + iconSize + titleHeight + rewardHeight + noteHeight + buttonHeight + gap * 5f;
            var card = UiWidgets.Snap(new Rect(Screen.width / 2f - width / 2f, Screen.height / 2f - height / 2f, width, height));
            var x = card.x + style.Card.padding.left;
            var y = card.y + style.Card.padding.top;

            var header = new Rect(x, y, inner, headerHeight);
            y += headerHeight + gap;
            var icon = UiWidgets.Snap(new Rect(card.center.x - iconSize / 2f, y, iconSize, iconSize));
            y += iconSize + gap;
            var title = new Rect(x, y, inner, titleHeight);
            y += titleHeight + gap;
            var reward = new Rect(x, y, inner, rewardHeight);
            y += rewardHeight + gap;
            var note = new Rect(x, y, inner, noteHeight);
            y += noteHeight + gap;
            var buttonWidth = Mathf.Round(unit * ButtonWidthUnits);
            if (CanDouble)
            {
                var pair = buttonWidth * 2f + gap;
                var okButton = UiWidgets.Snap(new Rect(card.center.x - pair / 2f, y, buttonWidth, buttonHeight));
                var adButton = UiWidgets.Snap(new Rect(okButton.xMax + gap, y, buttonWidth, buttonHeight));
                return new CardLayout(card, header, icon, title, reward, note, okButton, adButton);
            }

            var button = UiWidgets.Snap(new Rect(card.center.x - buttonWidth / 2f, y, buttonWidth, buttonHeight));

            return new CardLayout(card, header, icon, title, reward, note, button, Rect.zero);
        }

        private void EnsureStyles(UiStyle style)
        {
            if (_headerStyle != null && _styleFontSize == style.FontSize)
            {
                return;
            }

            _styleFontSize = style.FontSize;
            _headerStyle = new GUIStyle(style.TitleLabel) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
            _headerStyle.normal.textColor = HeaderColor;
            _titleStyle = new GUIStyle(style.CardNameLabel) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
            _rewardStyle = new GUIStyle(style.BigValueLabel) { alignment = TextAnchor.MiddleLeft, wordWrap = false };
        }

        private static float EaseOutBack(float t)
        {
            const float overshoot = 1.7f;
            var shifted = t - 1f;
            return 1f + (overshoot + 1f) * shifted * shifted * shifted + overshoot * shifted * shifted;
        }

        private static Vector2 Bezier(Vector2 start, Vector2 control, Vector2 end, float t)
        {
            var inverse = 1f - t;
            return inverse * inverse * start + 2f * inverse * t * control + t * t * end;
        }

        private readonly struct Coin
        {
            public Coin(WorkResult result, Vector2 origin, float startTime, long amount, bool isGold, bool isGroupLast, bool isLast)
            {
                Result = result;
                Origin = origin;
                StartTime = startTime;
                Amount = amount;
                IsGold = isGold;
                IsGroupLast = isGroupLast;
                IsLast = isLast;
            }

            public WorkResult Result { get; }

            public Vector2 Origin { get; }

            public float StartTime { get; }

            public long Amount { get; }

            public bool IsGold { get; }

            public bool IsGroupLast { get; }

            public bool IsLast { get; }
        }

        private readonly struct CardLayout
        {
            public CardLayout(Rect card, Rect header, Rect icon, Rect title, Rect reward, Rect note, Rect button, Rect adButton)
            {
                AdButton = adButton;
                Card = card;
                Header = header;
                Icon = icon;
                Title = title;
                Reward = reward;
                Note = note;
                Button = button;
            }

            public Rect Card { get; }

            public Rect Header { get; }

            public Rect Icon { get; }

            public Rect Title { get; }

            public Rect Reward { get; }

            public Rect Note { get; }

            public Rect Button { get; }

            public Rect AdButton { get; }
        }
    }
}
