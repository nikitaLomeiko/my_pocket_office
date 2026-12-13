using System.Globalization;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Core.Calendar;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class GoldShopView
    {
        private const int CoinIconBase = 32;
        private const float CoinIconUnits = 4f;

        private static readonly (string Name, long Gold, string Price)[] Packs =
        {
            ("Starter", 100, "$0.99"),
            ("Small", 550, "$4.99"),
            ("Medium", 1200, "$9.99"),
            ("Large", 2600, "$19.99")
        };

        private static readonly long[] ExchangeAmounts = { 10, 50, 100, 500 };

        private const int ItemArtBase = 48;
        private const float ItemArtUnits = 5f;
        private const float PickerAvatarUnits = 3f;

        private enum Item
        {
            Boost,
            Super,
            Elixir,
            Energy
        }

        private static readonly Item[] Items = { Item.Boost, Item.Super, Item.Elixir, Item.Energy };

        private Item? _picking;

        private Vector2 _scroll;
        private float _drag;

        public void Draw(UiContext context, Rect area)
        {
            var style = context.Style;

            UiWidgets.DragScroll(area, ref _scroll, ref _drag, style);
            GUILayout.BeginArea(area);
            _scroll = GUILayout.BeginScrollView(_scroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(area.width));

            GUILayout.Label(Loc.T("SUPER ITEMS"), style.Header);
            GUILayout.Label(Loc.T("Spend gold on power-ups for your team."), style.SmallMutedLabel);
            GUILayout.Space(style.FontSize);
            DrawRow(style, area.width, Items.Length, i => DrawItem(context, Items[i]));

            if (_picking != null)
            {
                GUILayout.Space(style.FontSize * 0.75f);
                DrawPicker(context, _picking.Value);
            }

            GUILayout.Space(style.FontSize);
            GUILayout.Label(Loc.T("BUY GOLD"), style.Header);
            GUILayout.Label(Loc.T("Payments are not connected yet."), style.SmallMutedLabel);
            GUILayout.Space(style.FontSize);
            DrawRow(style, area.width, Packs.Length, i => DrawPack(style, i));

            GUILayout.Space(style.FontSize);
            GUILayout.Label(Loc.T("EXCHANGE GOLD"), style.Header);
            GUILayout.Label(Loc.T($"1 gold = {WorkCard.FormatMoney(context.Company.DollarsPerGold)}. The rate grows with company level."), style.SmallMutedLabel);
            GUILayout.Space(style.FontSize);
            DrawRow(style, area.width, ExchangeAmounts.Length, i => DrawExchange(context, ExchangeAmounts[i]));

            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _scroll.x = 0f;
        }

        private static float _cellInner = 100f;

        private static void DrawRow(UiStyle style, float width, int count, System.Action<int> drawCell)
        {
            var gap = Mathf.Round(style.FontSize * 0.75f);
            var columns = Mathf.Clamp(Mathf.FloorToInt((width + gap) / (style.FontSize * 12f + gap)), 1, count);
            var cellWidth = Mathf.Floor((width - gap * (columns - 1)) / columns);
            _cellInner = Mathf.Max(1f, cellWidth - style.Card.padding.horizontal);

            for (var start = 0; start < count; start += columns)
            {
                GUILayout.BeginHorizontal();

                for (var i = start; i < start + columns; i++)
                {
                    if (i > start)
                    {
                        GUILayout.Space(gap);
                    }

                    if (i >= count)
                    {
                        GUILayout.Space(cellWidth);
                        continue;
                    }

                    GUILayout.BeginVertical(style.Card, GUILayout.Width(cellWidth));
                    drawCell(i);
                    GUILayout.EndVertical();
                }

                GUILayout.EndHorizontal();
            }
        }

        private void DrawItem(UiContext context, Item item)
        {
            var style = context.Style;
            var company = context.Company;
            var price = Price(item);
            var size = HudLayout.CrispSize(style.FontSize * ItemArtUnits, ItemArtBase);
            var rect = GUILayoutUtility.GetRect(size, size, GUILayout.Width(_cellInner), GUILayout.Height(size));

            if (item == Item.Super)
            {
                AvatarLibrary.DrawPortrait(new Rect(rect.center.x - size / 2f, rect.y, size, size), GoldItems.SuperProfile().AvatarName);
            }
            else
            {
                UiWidgets.DrawTextureFit(rect, style.Icon(IconOf(item)), true);
            }

            GUILayout.Space(style.FontSize * 0.5f);
            GUILayout.Label(NameOf(item), style.CenteredLabel, GUILayout.Width(_cellInner));
            GUILayout.Label(Describe(company, item), style.SmallMutedCenteredLabel, GUILayout.Width(_cellInner));
            GUILayout.FlexibleSpace();
            GUILayout.Space(style.FontSize * 0.5f);

            var picking = _picking == item;
            var caption = item is Item.Elixir or Item.Energy ? (picking ? Loc.T("CLOSE") : Loc.T($"CHOOSE  {price}")) : Loc.T($"BUY  {price}");
            GUI.enabled = picking || company.Wallet.CanAfford(CurrencyType.GoldCoins, price);

            if (UiButton.Layout(new GUIContent(caption, picking ? null : style.Icon("coin_gold")), picking ? style.SelectedButton : style.Button, GUILayout.Width(_cellInner)))
            {
                switch (item)
                {
                    case Item.Boost:
                        company.TryBuyBoost();
                        break;
                    case Item.Super:
                        company.TryBuySuper();
                        break;
                    default:
                        _picking = picking ? null : item;
                        break;
                }
            }

            GUI.enabled = true;
        }

        private void DrawPicker(UiContext context, Item item)
        {
            var style = context.Style;
            var company = context.Company;
            var people = company.Employees.Where(employee => !employee.IsSuper).ToArray();
            var avatar = Mathf.Round(style.FontSize * PickerAvatarUnits);

            GUILayout.Label(item == Item.Elixir ? Loc.T("WHO GETS THE ELIXIR?") : Loc.T("WHO GETS THE ENERGY DRINK?"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.4f);

            if (people.Length == 0)
            {
                GUILayout.Label(Loc.T("Hire someone first."), style.MutedCenteredLabel);
                return;
            }

            foreach (var employee in people)
            {
                var usable = item == Item.Elixir ? company.CanUseElixir(employee) : company.CanUseEnergy(employee);
                var detail = item == Item.Elixir
                    ? EmployeeLevelRules.IsTop(employee.Level) ? Loc.T($"{employee.Level}, max grade") : $"{employee.Level} -> {employee.Level + 1}"
                    : Loc.T($"Fatigue {employee.Fatigue}%");

                GUILayout.BeginHorizontal(style.Card);
                var face = GUILayoutUtility.GetRect(avatar, avatar, GUILayout.Width(avatar), GUILayout.Height(avatar));
                AvatarLibrary.DrawPortrait(face, employee.AvatarName);
                GUILayout.Space(style.FontSize * 0.5f);
                GUILayout.BeginVertical();
                GUILayout.Label(employee.Name, style.Label);
                GUILayout.Label(detail, style.SmallMutedLabel);
                GUILayout.EndVertical();
                GUILayout.FlexibleSpace();
                GUI.enabled = usable && company.Wallet.CanAfford(CurrencyType.GoldCoins, Price(item));

                if (UiButton.Layout(new GUIContent(Loc.T($"USE  {Price(item)}"), style.Icon("coin_gold")), style.Button, GUILayout.Width(style.FontSize * 9f), GUILayout.Height(avatar)))
                {
                    if (item == Item.Elixir)
                    {
                        company.TryUseElixir(employee);
                    }
                    else
                    {
                        company.TryUseEnergy(employee);
                    }
                }

                GUI.enabled = true;
                GUILayout.EndHorizontal();
                GUILayout.Space(style.FontSize * 0.3f);
            }
        }

        private static long Price(Item item)
        {
            return item switch
            {
                Item.Boost => GoldItems.BoostPrice,
                Item.Super => GoldItems.SuperPrice,
                Item.Elixir => GoldItems.ElixirPrice,
                _ => GoldItems.EnergyPrice
            };
        }

        private static string IconOf(Item item)
        {
            return item switch
            {
                Item.Boost => "item_boost",
                Item.Elixir => "item_elixir",
                _ => "item_energy"
            };
        }

        private static string NameOf(Item item)
        {
            return item switch
            {
                Item.Boost => Loc.T("TIME BOOSTER"),
                Item.Super => Loc.T("SUPER EMPLOYEE"),
                Item.Elixir => Loc.T("ELIXIR OF COOL"),
                _ => Loc.T("ENERGY DRINK")
            };
        }

        private static string Describe(Company company, Item item)
        {
            return item switch
            {
                Item.Boost => company.IsBoosted
                    ? Loc.T($"Active: {Mathf.CeilToInt(company.BoostHoursLeft)} game h left. Buy more to extend.")
                    : Loc.T($"Everything runs x{GoldItems.BoostMultiplier:0} for {GoldItems.BoostGameHours:0} game hours."),
                Item.Super => company.SuperEmployee != null
                    ? Loc.T($"On duty. {company.SuperTimeCaption}. Buy more to extend.")
                    : Loc.T($"A hero who does any job x{GoldItems.SuperSpeed:0} fast. No desk, no salary, no fatigue. Stays {GoldItems.SuperGameHours * GameClock.RealSecondsPerGameHour / 60f:0} min."),
                Item.Elixir => Loc.T("Raise one employee by a grade right now."),
                _ => Loc.T("Reset one employee's fatigue to zero.")
            };
        }

        private static void DrawPack(UiStyle style, int index)
        {
            var (name, gold, price) = Packs[index];

            GUILayout.Label(Loc.Upper(name), style.MutedCenteredLabel, GUILayout.Width(_cellInner));
            GUILayout.Space(style.FontSize * 0.5f);
            DrawCoin(style);
            GUILayout.Space(style.FontSize * 0.5f);
            DrawCenteredGold(style, gold.ToString("N0", CultureInfo.InvariantCulture) + " GOLD");
            GUILayout.Space(style.FontSize * 0.5f);

            GUI.enabled = false;
            UiButton.Layout(price, style.Button, GUILayout.Width(_cellInner));
            GUI.enabled = true;
        }

        private static void DrawExchange(UiContext context, long gold)
        {
            var style = context.Style;
            var canAfford = context.Company.Wallet.CanAfford(CurrencyType.GoldCoins, gold);

            DrawCenteredGold(style, Loc.T($"{gold} GOLD"));
            GUILayout.Space(style.FontSize * 0.5f);
            GUILayout.Label(Loc.T("TO"), style.SmallMutedCenteredLabel, GUILayout.Width(_cellInner));
            GUILayout.Space(style.FontSize * 0.5f);
            GUILayout.Label(WorkCard.FormatMoney(gold * context.Company.DollarsPerGold), style.CenteredLabel, GUILayout.Width(_cellInner));
            GUILayout.Space(style.FontSize * 0.75f);

            GUI.enabled = canAfford;

            if (UiButton.Layout(canAfford ? Loc.T("EXCHANGE") : Loc.T("NO GOLD"), style.Button, GUILayout.Width(_cellInner)) && canAfford)
            {
                context.Company.TryExchangeGold(gold);
            }

            GUI.enabled = true;
        }

        private static void DrawCoin(UiStyle style)
        {
            var size = HudLayout.CrispSize(style.FontSize * CoinIconUnits, CoinIconBase);
            var rect = GUILayoutUtility.GetRect(size, size, GUILayout.Width(_cellInner), GUILayout.Height(size));
            UiWidgets.DrawTextureFit(rect, style.Icon("coin_gold"), true);
        }

        private static void DrawCenteredGold(UiStyle style, string text)
        {
            var previous = style.GoldValueLabel.alignment;
            style.GoldValueLabel.alignment = TextAnchor.MiddleCenter;
            GUILayout.Label(text, style.GoldValueLabel, GUILayout.Width(_cellInner));
            style.GoldValueLabel.alignment = previous;
        }
    }
}
