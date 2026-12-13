using System.Collections.Generic;
using PocketCompany.Audio;
using PocketCompany.Business;
using PocketCompany.Business.Lottery;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class LuckyTab : ITab
    {
        private const int StripLength = 44;
        private const int WinnerSlot = 38;
        private const int HistoryLength = 8;
        private const float SpinSeconds = 4.5f;
        private const float TileUnits = 6f;
        private const float TileGapUnits = 0.4f;
        private const float ReelPaddingUnits = 0.6f;
        private const float ButtonUnits = 3.2f;
        private const float BannerUnits = 4.2f;
        private const float HistoryTileUnits = 3f;
        private const float CelebrateSeconds = 1.6f;
        private const float TickVolume = 0.35f;

        private static readonly Color RareTint = new(1f, 0.86f, 0.45f, 1f);
        private static readonly Color JackpotTint = new(1f, 0.55f, 0.85f, 1f);
        private static readonly Color MarkerColor = new(1f, 0.85f, 0.3f, 1f);
        private static readonly Color DimColor = new(0f, 0f, 0f, 0.35f);
        private static readonly Color GlowColor = new(1f, 0.85f, 0.3f, 1f);
        private static readonly Color LossColor = new(1f, 1f, 1f, 0.45f);

        private static readonly Color[] Confetti =
        {
            new(1f, 0.85f, 0.3f, 1f),
            new(0.42f, 0.9f, 0.5f, 1f),
            new(0.37f, 0.82f, 0.96f, 1f),
            new(1f, 0.45f, 0.62f, 1f),
            new(0.75f, 0.55f, 1f, 1f)
        };

        private static readonly Color[] Coins =
        {
            new(1f, 0.92f, 0.45f, 1f),
            new(1f, 0.78f, 0.2f, 1f),
            new(1f, 1f, 0.85f, 1f)
        };

        private readonly System.Random _visual = new();
        private readonly List<int> _strip = new();
        private readonly List<int> _history = new();
        private readonly FxParticles _fx = new();
        private float _spinStart = float.NegativeInfinity;
        private float _celebrateStart = float.NegativeInfinity;
        private float _landing;
        private int _lastTile = -1;
        private bool _spinning;
        private bool _bigWin;
        private bool _jackpotWin;
        private string _result;
        private bool _resultGood;
        private long _lastMoney;
        private Rect _reel;
        private GameAudio _audio;

        public string Title => Loc.T("Lucky case");

        public string IconName => "lucky";

        public void Draw(UiContext context)
        {
            var style = context.Style;
            var company = context.Company;
            var width = context.ContentWidth;

            if (!_spinning && company.HasPendingPrize)
            {
                company.ClaimPrize();
            }

            if (_strip.Count == 0)
            {
                FillStrip(-1);
            }

            if (_spinning && Event.current.type == EventType.Layout && Time.unscaledTime - _spinStart >= SpinSeconds)
            {
                Finish(company, style);
            }

            DrawJackpot(context, width);
            GUILayout.Space(style.FontSize * 0.6f);

            var tile = Mathf.Round(style.FontSize * TileUnits);
            var padding = Mathf.Round(style.FontSize * ReelPaddingUnits);
            var reel = GUILayoutUtility.GetRect(width, tile + padding * 2f, GUILayout.Width(width), GUILayout.Height(tile + padding * 2f));
            DrawReel(context, reel, tile, padding);
            GUILayout.Space(style.FontSize * 0.6f);

            if (!string.IsNullOrEmpty(_result) && !_spinning)
            {
                GUILayout.Label(_result, _resultGood ? style.GoldValueLabel : style.MutedCenteredLabel, GUILayout.Width(width));
                GUILayout.Space(style.FontSize * 0.4f);
            }

            DrawButtons(context, width);
            GUILayout.Space(style.FontSize * 0.8f);
            DrawHistory(context, width);
            DrawEffects(style);
        }

        private void DrawJackpot(UiContext context, float width)
        {
            var style = context.Style;
            var company = context.Company;
            var height = Mathf.Round(style.FontSize * BannerUnits);
            var banner = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width), GUILayout.Height(height));
            var pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3f);
            var previous = GUI.color;

            GUI.color = Color.Lerp(Color.white, RareTint, pulse * 0.6f);
            GUI.Box(banner, GUIContent.none, style.Card);
            GUI.color = previous;

            if (Event.current.type == EventType.Repaint)
            {
                DrawGlowEdge(banner, Mathf.Max(2f, Mathf.Round(style.FontSize * 0.15f)), new Color(GlowColor.r, GlowColor.g, GlowColor.b, 0.35f + pulse * 0.5f));
            }

            var padding = Mathf.Round(style.FontSize * 0.8f);
            var inner = new Rect(banner.x + padding, banner.y, banner.width - padding * 2f, banner.height);
            var title = new GUIContent(Loc.T("JACKPOT"), style.Icon("level_star"));
            var titleSize = style.ValueLabel.CalcSize(title);
            GUI.Label(new Rect(inner.x, inner.center.y - titleSize.y / 2f, titleSize.x, titleSize.y), title, style.GoldValueLabel);

            var amount = new GUIContent(WorkCard.FormatMoney(company.Jackpot));
            var amountSize = style.BigValueLabel.CalcSize(amount);
            var amountRect = new Rect(inner.x + titleSize.x + style.FontSize, inner.center.y - amountSize.y / 2f, amountSize.x, amountSize.y);
            GUI.Label(amountRect, amount, style.BigValueLabel);

            var hint = new GUIContent(Loc.T($"Grows with every spin. Ticket: {WorkCard.FormatMoney(company.TicketPrice)}"));
            var hintWidth = inner.xMax - amountRect.xMax - style.FontSize;
            var hintSize = style.SmallMutedLabel.CalcSize(hint);

            if (hintSize.x > hintWidth)
            {
                hint = new GUIContent(Loc.T($"Ticket: {WorkCard.FormatMoney(company.TicketPrice)}"));
                hintSize = style.SmallMutedLabel.CalcSize(hint);
            }

            if (hintSize.x <= hintWidth)
            {
                GUI.Label(new Rect(inner.xMax - hintSize.x, banner.center.y - hintSize.y / 2f, hintSize.x, hintSize.y), hint, style.SmallMutedLabel);
            }

            if (Event.current.type == EventType.Repaint && _fx.Chance(0.06f))
            {
                var spot = new Vector2(_fx.Range(banner.x, banner.xMax), _fx.Range(banner.y, banner.yMax)) - _reel.position;
                _fx.Emit(FxShape.Spark, spot, new Vector2(0f, -style.FontSize), style.FontSize * 0.5f, GlowColor, 0.8f);
            }
        }

        private void DrawButtons(UiContext context, float width)
        {
            var style = context.Style;
            var company = context.Company;
            var gap = Mathf.Round(style.FontSize * 0.5f);
            var buttonWidth = Mathf.Floor((width - gap) / 2f);
            var height = GUILayout.Height(Mathf.Round(style.FontSize * ButtonUnits));
            var canBuy = company.Wallet.CanAfford(CurrencyType.Dollars, company.TicketPrice);

            GUILayout.BeginHorizontal();
            GUI.enabled = !_spinning;

            if (UiButton.Layout(new GUIContent(Loc.T($"BUY TICKET {WorkCard.FormatMoney(company.TicketPrice)}"), style.Icon("money")), style.Button, GUILayout.Width(buttonWidth), height))
            {
                ShopRedirect.Pay(canBuy, () => company.TryBuyTicket());
            }

            GUILayout.Space(gap);

            if (company.Tickets > 0)
            {
                if (UiButton.Layout(new GUIContent(Loc.T($"SPIN  (tickets: {company.Tickets})"), style.Icon("lucky")), style.SelectedButton, GUILayout.Width(buttonWidth), height))
                {
                    Spin(company);
                }
            }
            else if (UiButton.Layout(new GUIContent(Loc.T($"BUY AND SPIN {WorkCard.FormatMoney(company.TicketPrice)}"), style.Icon("lucky")), style.Button, GUILayout.Width(buttonWidth), height))
            {
                ShopRedirect.Pay(canBuy, () =>
                {
                    if (company.TryBuyTicket())
                    {
                        Spin(company);
                    }
                });
            }

            GUI.enabled = true;
            GUILayout.EndHorizontal();
        }

        private void DrawHistory(UiContext context, float width)
        {
            var style = context.Style;
            var company = context.Company;

            if (_history.Count == 0)
            {
                return;
            }

            GUILayout.Label(Loc.T("LAST SPINS"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.3f);

            var size = Mathf.Round(style.FontSize * HistoryTileUnits);
            var gap = Mathf.Round(style.FontSize * 0.3f);
            var row = GUILayoutUtility.GetRect(width, size, GUILayout.Width(width), GUILayout.Height(size));

            for (var i = 0; i < _history.Count; i++)
            {
                var prize = LotteryCatalog.All[_history[i]];
                var rect = new Rect(row.x + i * (size + gap), row.y, size, size);
                var previous = GUI.color;

                GUI.color = prize.IsWin ? Color.white : LossColor;
                GUI.Box(rect, GUIContent.none, prize.IsRare ? style.SelectedButton : style.Button);
                var inset = Mathf.Round(size * 0.2f);
                UiWidgets.DrawTextureFit(new Rect(rect.x + inset, rect.y + inset, size - inset * 2f, size - inset * 2f), style.Icon(prize.IconName), false);
                GUI.color = previous;
            }

            var last = LotteryCatalog.All[_history[0]];
            var label = new Rect(row.x + _history.Count * (size + gap) + gap, row.y, row.xMax - row.x - _history.Count * (size + gap) - gap, size);

            if (label.width > style.FontSize * 4f)
            {
                GUI.Label(label, PrizeName(last, company.TicketPrice, _lastMoney), last.IsWin ? style.GoldValueLabel : style.SmallMutedLabel);
            }
        }

        private void Spin(Company company)
        {
            if (!company.TrySpin(out var prize, out _))
            {
                return;
            }

            FillStrip(prize);
            _spinStart = Time.unscaledTime;
            _landing = (float)_visual.NextDouble() * 0.7f - 0.35f;
            _lastTile = -1;
            _spinning = true;
            _result = null;
        }

        private void FillStrip(int winner)
        {
            _strip.Clear();

            for (var i = 0; i < StripLength; i++)
            {
                var prize = i % 5 == 3
                    ? _visual.Next(LotteryCatalog.All.Count)
                    : LotteryCatalog.IndexOf(LotteryCatalog.Roll(_visual));
                _strip.Add(prize);
            }

            if (winner >= 0)
            {
                _strip[WinnerSlot] = winner;
            }
        }

        private void DrawReel(UiContext context, Rect reel, float tile, float padding)
        {
            var style = context.Style;
            var company = context.Company;
            var gap = Mathf.Round(style.FontSize * TileGapUnits);
            var step = tile + gap;
            var progress = _spinning ? Mathf.Clamp01((Time.unscaledTime - _spinStart) / SpinSeconds) : 1f;
            var eased = 1f - Mathf.Pow(1f - progress, 3f);
            var center = reel.center.x;
            var target = WinnerSlot + 0.5f + (_spinning || _result != null ? _landing : 0f);
            var position = _spinning || _result != null ? Mathf.Lerp(2f, target, eased) : target;
            var offset = center - position * step;
            var celebrate = Mathf.Clamp01((Time.unscaledTime - _celebrateStart) / CelebrateSeconds);
            var celebrating = celebrate < 1f && _resultGood;

            if (Event.current.type == EventType.Repaint)
            {
                _reel = reel;
            }

            var previousColor = GUI.color;

            if (celebrating && _bigWin)
            {
                var flash = Mathf.Abs(Mathf.Sin(Time.unscaledTime * 18f)) * (1f - celebrate);
                GUI.color = Color.Lerp(Color.white, _jackpotWin ? JackpotTint : RareTint, flash);
            }

            GUI.Box(reel, GUIContent.none, style.Card);
            GUI.color = previousColor;
            GUI.BeginGroup(new Rect(reel.x + padding, reel.y, reel.width - padding * 2f, reel.height));

            for (var i = 0; i < _strip.Count; i++)
            {
                var x = offset + i * step - reel.x - padding;

                if (x + tile < 0f || x > reel.width)
                {
                    continue;
                }

                var rect = new Rect(x, padding, tile, tile);

                if (i == WinnerSlot && celebrating)
                {
                    var grow = Mathf.Sin(celebrate * Mathf.PI) * tile * 0.12f;
                    rect = new Rect(rect.x - grow / 2f, rect.y - grow / 2f, rect.width + grow, rect.height + grow);
                }

                DrawTile(style, company, rect, LotteryCatalog.All[_strip[i]], _spinning ? progress : 1f);
            }

            GUI.EndGroup();

            var previous = GUI.color;
            GUI.color = MarkerColor;
            var marker = Mathf.Max(2f, Mathf.Round(style.FontSize * 0.15f));
            GUI.DrawTexture(new Rect(Mathf.Round(center - marker / 2f), reel.y, marker, reel.height), Texture2D.whiteTexture);
            var notch = marker * 4f;
            GUI.DrawTexture(new Rect(Mathf.Round(center - notch / 2f), reel.y, notch, marker * 1.5f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(Mathf.Round(center - notch / 2f), reel.yMax - marker * 1.5f, notch, marker * 1.5f), Texture2D.whiteTexture);
            GUI.color = previous;

            if (!_spinning)
            {
                return;
            }

            var current = Mathf.FloorToInt(position);

            if (current != _lastTile && Event.current.type == EventType.Repaint)
            {
                _lastTile = current;
                Audio()?.PlayExtra("intro_tick", TickVolume);
            }
        }

        private void Finish(Company company, UiStyle style)
        {
            _spinning = false;

            var index = _strip[WinnerSlot];
            var prize = LotteryCatalog.All[index];
            var money = company.PendingMoney;
            _lastMoney = money;
            _resultGood = prize.IsWin;
            _bigWin = prize.IsRare;
            _jackpotWin = prize.Kind == PrizeKind.Jackpot;
            _result = (_jackpotWin ? Loc.T("JACKPOT! ") : "") + Loc.T("You won: ") + PrizeName(prize, company.TicketPrice, money) + "!";
            _celebrateStart = Time.unscaledTime;
            _history.Insert(0, index);

            if (_history.Count > HistoryLength)
            {
                _history.RemoveAt(_history.Count - 1);
            }

            company.ClaimPrize();
            Celebrate(style);

            if (_resultGood)
            {
                Audio()?.PlayVictory();
            }
            else
            {
                Audio()?.PlayCoin();
            }

            if (_bigWin)
            {
                Audio()?.PlayLevelUp();
            }
        }

        private void Celebrate(UiStyle style)
        {
            var origin = new Vector2(_reel.width / 2f, _reel.height / 2f);
            var unit = style.FontSize;

            if (!_resultGood)
            {
                _fx.Burst(origin, 6, unit * 4f, unit * 0.35f, new[] { LossColor }, 0.6f, unit * 10f);
                return;
            }

            _fx.Emit(FxShape.Ring, origin, Vector2.zero, unit * 3f, GlowColor, 0.7f);
            _fx.Burst(origin, _bigWin ? 60 : 24, unit * (_bigWin ? 22f : 14f), unit * 0.45f, Confetti, 1.6f, unit * 20f);

            if (!_bigWin)
            {
                return;
            }

            _fx.Emit(FxShape.Ring, origin, Vector2.zero, unit * 5f, _jackpotWin ? JackpotTint : GlowColor, 1.1f);

            var count = _jackpotWin ? 90 : 36;

            for (var i = 0; i < count; i++)
            {
                var start = new Vector2(_fx.Range(0f, _reel.width), -_fx.Range(0f, unit * 8f));
                _fx.Emit(FxShape.Spark, start, new Vector2(_fx.Range(-unit, unit), _fx.Range(unit * 4f, unit * 10f)), unit * 0.6f, Coins[i % Coins.Length], _fx.Range(1.2f, 2.4f), unit * 12f);
            }
        }

        private void DrawEffects(UiStyle style)
        {
            if (Event.current.type == EventType.Repaint)
            {
                _fx.Tick(Mathf.Min(Time.unscaledDeltaTime, 0.1f));
            }

            var origin = _reel.position;
            _fx.Draw(point => origin + point, 1f, style.ValueLabel);
        }

        private static void DrawGlowEdge(Rect rect, float thickness, Color color)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y, thickness, rect.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private static void DrawTile(UiStyle style, Company company, Rect rect, LotteryPrize prize, float progress)
        {
            var previous = GUI.color;

            if (prize.Kind == PrizeKind.Jackpot)
            {
                GUI.color = Color.Lerp(JackpotTint, Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f));
            }
            else if (prize.IsRare)
            {
                GUI.color = RareTint;
            }

            GUI.Box(rect, GUIContent.none, style.Button);
            GUI.color = previous;

            if (prize.IsRare && Event.current.type == EventType.Repaint)
            {
                var shine = Mathf.Repeat(Time.unscaledTime * 0.6f + rect.x * 0.002f, 1.6f) - 0.3f;

                if (shine >= 0f && shine <= 1f)
                {
                    GUI.color = new Color(1f, 1f, 1f, 0.22f * Mathf.Sin(shine * Mathf.PI));
                    GUI.DrawTexture(new Rect(rect.x + rect.width * shine * 0.8f, rect.y, rect.width * 0.2f, rect.height), Texture2D.whiteTexture);
                    GUI.color = previous;
                }
            }

            var inset = Mathf.Round(rect.width * 0.18f);
            var icon = new Rect(rect.x + inset, rect.y + inset * 0.6f, rect.width - inset * 2f, rect.height - inset * 2.6f);

            if (prize.Kind == PrizeKind.Hero)
            {
                AvatarLibrary.DrawPortrait(UiWidgets.Snap(icon), GoldItems.SuperProfile().AvatarName);
            }
            else
            {
                UiWidgets.DrawTextureFit(icon, style.Icon(prize.IconName), false);
            }

            var label = new Rect(rect.x, rect.yMax - inset * 1.9f, rect.width, inset * 1.6f);
            GUI.color = DimColor;
            GUI.DrawTexture(label, Texture2D.whiteTexture);
            GUI.color = previous;
            GUI.Label(label, PrizeShort(prize, company.TicketPrice), style.SmallCenteredLabel);

            if (progress < 0.7f && Event.current.type == EventType.Repaint)
            {
                GUI.color = new Color(1f, 1f, 1f, 0.12f * (1f - progress / 0.7f));
                GUI.DrawTexture(rect, Texture2D.whiteTexture);
                GUI.color = previous;
            }
        }

        private static string PrizeShort(LotteryPrize prize, long ticket)
        {
            return prize.Kind switch
            {
                PrizeKind.Money => WorkCard.FormatMoney(Company.PrizeMoney(prize, ticket)),
                PrizeKind.Gold => Loc.T($"{prize.Amount:0} gold"),
                PrizeKind.Tickets => Loc.T($"+{prize.Amount:0} SPINS"),
                PrizeKind.Fame => Loc.T($"+{prize.Amount:0} FAME"),
                PrizeKind.Jackpot => Loc.T("JACKPOT"),
                PrizeKind.Boost => Loc.T("BOOST"),
                PrizeKind.Hero => Loc.T("HERO"),
                PrizeKind.Energy => Loc.T("ENERGY"),
                _ => Loc.T("ELIXIR")
            };
        }

        private static string PrizeName(LotteryPrize prize, long ticket, long jackpot)
        {
            return prize.Kind switch
            {
                PrizeKind.Money => WorkCard.FormatMoney(Company.PrizeMoney(prize, ticket)),
                PrizeKind.Jackpot => WorkCard.FormatMoney(jackpot),
                PrizeKind.Gold => Loc.T($"{prize.Amount:0} gold"),
                PrizeKind.Tickets => Loc.T($"{prize.Amount:0} free spins"),
                PrizeKind.Fame => Loc.T($"+{prize.Amount:0} reputation"),
                PrizeKind.Boost => Loc.T("Time booster"),
                PrizeKind.Hero => Loc.T("Superhero for 10 minutes"),
                PrizeKind.Energy => Loc.T("Energy drink for the whole team"),
                _ => Loc.T("Elixir for a random employee")
            };
        }

        private GameAudio Audio()
        {
            if (_audio == null)
            {
                _audio = Object.FindFirstObjectByType<GameAudio>();
            }

            return _audio;
        }
    }
}
