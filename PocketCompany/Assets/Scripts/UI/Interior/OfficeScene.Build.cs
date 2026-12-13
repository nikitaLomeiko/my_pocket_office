using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed partial class OfficeScene
    {
        public static int Rotations { get; private set; }

        private const float ToastSeconds = 2.4f;
        private const float ToastFadeSeconds = 0.5f;
        private const float ActionButtonUnits = 3f;
        private const float AttachButtonUnits = 3.5f;
        private const float TabRowUnits = 3.4f;
        private const float TabTextMarginUnits = 0.5f;
        private const int MinTabFontSize = 8;
        private const float LockedSlotAlpha = 0.45f;

        private const int RoomsTab = 2;
        private const int DecorTab = 3;
        private static readonly string[] TabCaptions = { "FURNITURE", "WALLS", "ROOMS", "DECOR" };

        private readonly List<Rect> _blockers = new();

        private int _buildTab;
        private RoomInstance _pendingInstance;
        private RoomInstance _selectedRoom;
        private bool _movingRoom;
        private Vector2 _selectedRoomTop;
        private RoomItem _buyCandidate;
        private string _toast;
        private float _toastTime = float.NegativeInfinity;
        private float _slotScroll;
        private Vector3 _tabFontKey;
        private int _tabFontSize;
        private float _slotDrag;

        public void AddBlocker(Rect rect)
        {
            _blockers.Add(rect);
        }

        public void DrawControls(UiContext context, Rect slotBar)
        {
            _blockers.Clear();
            DrawInspector(context);

            if (!IsEditing)
            {
                return;
            }

            var tabRow = TabRowRect(context.Style, slotBar);

            _blockers.Add(slotBar);
            _blockers.Add(tabRow);
            DrawBuildTabs(context.Style, tabRow);
            DrawBuildBar(context, slotBar);
            DrawAttachButtons(context);
            DrawRoomActions(context);
            DrawActions(context);
            DrawToast(context.Style, tabRow);
        }

        public static float TabRowHeight(UiStyle style)
        {
            return Mathf.Round(style.FontSize * TabRowUnits) + Mathf.Round(style.FontSize * 0.4f);
        }

        private static Rect TabRowRect(UiStyle style, Rect slotBar)
        {
            var height = Mathf.Round(style.FontSize * TabRowUnits);
            var gap = Mathf.Round(style.FontSize * 0.4f);
            return new Rect(slotBar.x, slotBar.y - gap - height, slotBar.width, height);
        }

        private void DrawBuildBar(UiContext context, Rect bar)
        {
            var style = context.Style;
            var padding = Mathf.Round(style.FontSize * 0.4f);
            var slotsRect = new Rect(bar.x + padding, bar.y + padding, bar.width - padding * 2f, bar.height - padding * 2f);

            GUI.Box(bar, GUIContent.none, style.Card);

            switch (_buildTab)
            {
                case 0:
                    DrawFurnitureSlots(context, slotsRect);
                    break;
                case 1:
                    DrawWallSlots(context, slotsRect);
                    break;
                case RoomsTab:
                    DrawRoomSlots(context, slotsRect);
                    break;
                default:
                    DrawDecorSlots(context, slotsRect);
                    break;
            }
        }

        private void DrawBuildTabs(UiStyle style, Rect area)
        {
            var gap = style.PixelScale;
            var width = (area.width - gap * (TabCaptions.Length - 1)) / TabCaptions.Length;
            var key = new Vector3(width, area.height, style.FilterButton.fontSize);

            if (key != _tabFontKey)
            {
                _tabFontKey = key;
                _tabFontSize = TabFontSize(style, width, area.height);
            }

            var fontSize = _tabFontSize;
            var noPadding = new RectOffset(0, 0, 0, 0);

            for (var i = 0; i < TabCaptions.Length; i++)
            {
                var rect = UiWidgets.Snap(new Rect(area.x + i * (width + gap), area.y, width, area.height));
                var tabStyle = i == _buildTab ? style.FilterSelectedButton : style.FilterButton;
                var previousFontSize = tabStyle.fontSize;
                var previousPadding = tabStyle.padding;
                var previousClipping = tabStyle.clipping;

                tabStyle.fontSize = fontSize;
                tabStyle.padding = noPadding;
                tabStyle.clipping = TextClipping.Overflow;

                var clicked = UiButton.Draw(rect, Loc.T(TabCaptions[i]), tabStyle);

                tabStyle.fontSize = previousFontSize;
                tabStyle.padding = previousPadding;
                tabStyle.clipping = previousClipping;

                if (clicked && _buildTab != i)
                {
                    _buildTab = i;
                    _slotScroll = 0f;
                    ResetRoomTools();
                }
            }
        }

        private static int TabFontSize(UiStyle style, float width, float height)
        {
            var measure = UiWidgets.Derive(style.FilterButton, "measure", derived => derived.padding = new RectOffset(0, 0, 0, 0));
            var margin = style.FontSize * TabTextMarginUnits;
            var fontSize = style.FilterButton.fontSize;

            for (; fontSize > MinTabFontSize; fontSize--)
            {
                measure.fontSize = fontSize;

                if (TabCaptions.All(caption => Fits(measure, caption, width - margin * 2f, height - margin)))
                {
                    break;
                }
            }

            return fontSize;
        }

        private static bool Fits(GUIStyle measure, string caption, float width, float height)
        {
            var size = measure.CalcSize(new GUIContent(caption));
            return size.x <= width && size.y <= height;
        }

        private void DrawFurnitureSlots(UiContext context, Rect area)
        {
            var style = context.Style;
            var office = context.Company.Office;
            var stored = FurnitureCatalog.All
                .Select(item => (Item: item, Count: office.StoredCountOf(item)))
                .Where(slot => slot.Count > 0)
                .ToArray();

            if (stored.Length == 0)
            {
                GUI.Label(area, Loc.T("Storage is empty. Buy furniture in the Shop."), style.MutedCenteredLabel);
                return;
            }

            DrawSlotRow(style, area, stored.Length, (slot, index) =>
            {
                var (item, count) = stored[index];

                if (DrawSlot(style, slot, item.CardImage, $"x{count}", false, 1f))
                {
                    PlaceFromStorage(context, item);
                }
            });
        }

        private void DrawWallSlots(UiContext context, Rect area)
        {
            var style = context.Style;
            var office = context.Company.Office;
            var stored = WallCatalog.All
                .Select(item => (Item: item, Count: office.StoredCountOf(item)))
                .Where(slot => slot.Count > 0)
                .ToArray();

            if (stored.Length == 0)
            {
                GUI.Label(area, Loc.T("No doors or windows in storage. Buy them in the Shop."), style.MutedCenteredLabel);
                return;
            }

            DrawSlotRow(style, area, stored.Length, (slot, index) =>
            {
                var (item, count) = stored[index];

                if (DrawSlot(style, slot, item.CardImage, $"x{count}", false, 1f))
                {
                    PlaceWallItemFromStorage(context, item);
                }
            });
        }

        private void PlaceWallItemFromStorage(UiContext context, WallItem item)
        {
            var placed = context.Company.Office.TryPlaceFromStorage(item);

            if (placed == null)
            {
                ShowToast(Loc.T("No free wall space in this room"));
                return;
            }

            ClearSelection();
            _selectedWall = placed;
        }

        private void DrawRoomSlots(UiContext context, Rect area)
        {
            var style = context.Style;
            var office = context.Company.Office;
            var rooms = RoomCatalog.All;

            DrawSlotRow(style, area, rooms.Count, (slot, index) =>
            {
                var room = rooms[index];
                var stored = office.StoredCountOf(room);
                var badge = stored > 0 ? $"x{stored}" : WorkCard.FormatMoney(office.RoomPrice(room));
                var selected = (_pendingInstance != null && !_movingRoom && _pendingInstance.Room == room) || room == _buyCandidate;

                if (DrawSlot(style, slot, room.IconImage, badge, selected, stored > 0 ? 1f : LockedSlotAlpha))
                {
                    OnRoomSlot(context.Company, room);
                }
            });
        }

        private void DrawDecorSlots(UiContext context, Rect area)
        {
            var style = context.Style;
            var office = context.Company.Office;
            var active = office.ActiveInstance;
            var finishes = RoomFinishCatalog.Wallpapers
                .Concat(RoomFinishCatalog.Floors)
                .Where(office.Owns)
                .ToArray();

            DrawSlotRow(style, area, finishes.Length, (slot, index) =>
            {
                var finish = finishes[index];
                var badge = finish.Kind == RoomFinishKind.Wallpaper ? Loc.T("WALL") : Loc.T("FLOOR");

                if (DrawSlot(style, slot, finish.CardImage, badge, active.Uses(finish), 1f) && office.TryApply(active, finish))
                {
                    ShowToast(Loc.T($"{finish.Name} applied"));
                }
            });
        }

        private void OnRoomSlot(Company company, RoomItem room)
        {
            var office = company.Office;
            var stored = office.FirstStored(room);

            _selectedRoom = null;
            _movingRoom = false;
            ClearSelection();

            if (stored == null)
            {
                BuyRoom(company, room);
                return;
            }

            _buyCandidate = null;

            if (_pendingInstance != null && _pendingInstance.Room == room)
            {
                _pendingInstance = null;
                return;
            }

            StartPlacing(office, stored, Loc.T("Tap + to attach the room"));
        }

        private void StartPlacing(Office office, RoomInstance instance, string hint)
        {
            var hasSpot = instance.IsPlaced
                ? office.FreeSpots(instance).Any(spot => office.CanMove(instance, spot.A, spot.B))
                : office.FreeSpots().Any(spot => office.CanPlace(instance, spot.A, spot.B));

            if (!hasSpot)
            {
                ShowToast(Loc.T("No place for this room"));
                return;
            }

            _pendingInstance = instance;
            ShowToast(hint);
        }

        private void BuyRoom(Company company, RoomItem room)
        {
            if (_buyCandidate != room)
            {
                _buyCandidate = room;
                _pendingInstance = null;
                ShowToast(Loc.T($"Tap again to buy for {WorkCard.FormatMoney(company.Office.RoomPrice(room))}"));
                return;
            }

            _buyCandidate = null;

            if (!company.Wallet.CanAfford(CurrencyType.Dollars, company.Office.RoomPrice(room)))
            {
                ShowToast(Loc.T("Not enough money"));
                ShopRedirect.Request();
                return;
            }

            var bought = company.Office.TryBuy(room, company.Wallet);

            if (bought != null)
            {
                StartPlacing(company.Office, bought, Loc.T("Bought! Tap + to attach the room"));
            }
        }

        private void ResetRoomTools()
        {
            _pendingInstance = null;
            _selectedRoom = null;
            _movingRoom = false;
            _buyCandidate = null;
        }

        private void DrawSlotRow(UiStyle style, Rect area, int count, System.Action<Rect, int> drawSlot)
        {
            var slotSize = area.height;
            var gap = Mathf.Round(style.FontSize * 0.4f);
            var contentWidth = count * slotSize + (count - 1) * gap;

            ScrollSlots(style, area, contentWidth);
            GUI.BeginGroup(area);

            for (var i = 0; i < count; i++)
            {
                drawSlot(UiWidgets.Snap(new Rect(i * (slotSize + gap) - _slotScroll, 0f, slotSize, slotSize)), i);
            }

            GUI.EndGroup();
        }

        private void ScrollSlots(UiStyle style, Rect area, float contentWidth)
        {
            var maxScroll = Mathf.Max(0f, contentWidth - area.width);
            var current = Event.current;

            if (current.type == EventType.MouseDown && area.Contains(current.mousePosition))
            {
                _slotDrag = 0f;
            }
            else if (current.type == EventType.MouseDrag && area.Contains(current.mousePosition) && maxScroll > 0f)
            {
                _slotDrag += Mathf.Abs(current.delta.x);
                _slotScroll -= current.delta.x;

                if (_slotDrag > style.FontSize * DragStartUnits)
                {
                    GUIUtility.hotControl = 0;
                }

                current.Use();
            }

            _slotScroll = Mathf.Clamp(_slotScroll, 0f, maxScroll);
        }

        private static bool DrawSlot(UiStyle style, Rect slot, string imageName, string badgeText, bool selected, float alpha)
        {
            var clicked = UiButton.Draw(slot, GUIContent.none, selected ? style.FilterSelectedButton : style.FilterButton);
            var inset = Mathf.Round(slot.width * 0.08f);
            var imageRect = new Rect(slot.x + inset, slot.y + inset, slot.width - inset * 2f, slot.height - inset * 2f);
            var previousColor = GUI.color;

            GUI.color = new Color(1f, 1f, 1f, alpha);
            UiWidgets.DrawTextureFit(imageRect, style.Image(imageName), true);
            GUI.color = previousColor;

            var badge = new GUIContent(badgeText);
            var badgeSize = style.SmallCenteredLabel.CalcSize(badge);
            var badgeWidth = Mathf.Min(badgeSize.x + inset * 1.5f, slot.width - inset);
            var badgeRect = new Rect(slot.xMax - badgeWidth - inset * 0.5f, slot.yMax - badgeSize.y - inset * 1.5f, badgeWidth, badgeSize.y + inset);

            GUI.Box(badgeRect, GUIContent.none, style.ProgressBackground);
            GUI.Label(badgeRect, badge, style.SmallCenteredLabel);
            return clicked;
        }

        private void DrawAttachButtons(UiContext context)
        {
            if (_pendingInstance == null)
            {
                return;
            }

            var style = context.Style;
            var size = Mathf.Round(style.FontSize * AttachButtonUnits);

            foreach (var (gridA, gridB, center) in _attachSpots)
            {
                var rect = UiWidgets.Snap(new Rect(center.x - size / 2f, center.y - size / 2f, size, size));
                _blockers.Add(rect);

                if (!UiButton.Draw(rect, "+", style.FilterSelectedButton))
                {
                    continue;
                }

                var office = context.Company.Office;
                var instance = _pendingInstance;
                var moving = instance.IsPlaced;
                var done = moving ? office.TryMove(instance, gridA, gridB) : office.TryPlace(instance, gridA, gridB);

                if (!done)
                {
                    continue;
                }

                office.TrySetActive(instance);
                _camera.FocusOn(RoomCenter(instance));
                ShowToast(moving ? Loc.T($"{instance.Room.Name} moved") : Loc.T($"{instance.Room.Name} attached"));
                ResetRoomTools();
                return;
            }
        }

        private void DrawRoomActions(UiContext context)
        {
            if (_selectedRoom == null || _pendingInstance != null)
            {
                return;
            }

            var style = context.Style;
            var size = Mathf.Round(style.FontSize * ActionButtonUnits);
            var gap = Mathf.Round(style.FontSize * 0.3f);
            var total = size * 3f + gap * 2f;
            var edge = style.FontSize * 0.5f;
            var left = Mathf.Clamp(_selectedRoomTop.x - total / 2f, edge, Screen.width - total - edge);
            var top = Mathf.Clamp(_selectedRoomTop.y - size - gap, edge, Screen.height - size - edge);
            var office = context.Company.Office;

            _blockers.Add(new Rect(left, top, total, size));

            if (ActionButton(style, new Rect(left, top, size, size), "edit_move"))
            {
                _movingRoom = true;
                StartPlacing(office, _selectedRoom, Loc.T("Tap + to move the room"));

                if (_pendingInstance == null)
                {
                    _movingRoom = false;
                }

                return;
            }

            if (ActionButton(style, new Rect(left + size + gap, top, size, size), "edit_store"))
            {
                if (office.TryTakeDown(_selectedRoom))
                {
                    _camera.FocusOn(RoomCenter(office.ActiveInstance));
                    ShowToast(Loc.T("Room stored, its items went to storage"));
                    ResetRoomTools();
                }
                else
                {
                    ShowToast(Loc.T("Other rooms would be cut off"));
                }

                return;
            }

            if (ActionButton(style, new Rect(left + (size + gap) * 2f, top, size, size), "edit_done"))
            {
                ResetRoomTools();
            }
        }

        private void PlaceFromStorage(UiContext context, FurnitureItem item)
        {
            var placed = context.Company.Office.TryPlaceFromStorage(item);

            if (placed == null)
            {
                ShowToast(Loc.T("No free space in this room"));
                return;
            }

            ClearSelection();
            _selected = placed;
        }

        private void DrawActions(UiContext context)
        {
            if (_selectedWall != null && !_dragging)
            {
                DrawWallActions(context);
                return;
            }

            if (_selected == null || _dragging)
            {
                return;
            }

            var spriteRect = _drawn.FirstOrDefault(entry => entry.Item == _selected).Rect;
            var style = context.Style;
            var size = Mathf.Round(style.FontSize * ActionButtonUnits);
            var gap = Mathf.Round(style.FontSize * 0.3f);
            var total = size * 4f + gap * 3f;
            var edge = style.FontSize * 0.5f;
            var left = Mathf.Clamp(spriteRect.center.x - total / 2f, edge, Screen.width - total - edge);
            var top = Mathf.Clamp(spriteRect.y - size - gap, edge, Screen.height - size - edge);
            var office = context.Company.Office;

            _blockers.Add(new Rect(left, top, total, size));

            Spotlight.Mark("rotate_button", new Rect(left, top, size, size));

            if (ActionButton(style, new Rect(left, top, size, size), "edit_rotate"))
            {
                if (office.ActiveLayout.TryRotate(_selected))
                {
                    Rotations++;
                }
                else
                {
                    ShowToast(Loc.T("Not enough space to rotate"));
                }
            }

            if (ActionButton(style, new Rect(left + size + gap, top, size, size), "edit_store"))
            {
                office.TryStore(_selected);
                ClearSelection();
            }

            if (ActionButton(style, new Rect(left + (size + gap) * 2f, top, size, size), "sell"))
            {
                var placed = _selected;

                if (ConfirmSell(placed, placed.Item.Price) && office.TrySell(placed, context.Company.Wallet))
                {
                    context.Company.UpdateSeats();
                    ClearSelection();
                }
            }

            if (ActionButton(style, new Rect(left + (size + gap) * 3f, top, size, size), "edit_done"))
            {
                ClearSelection();
            }
        }

        private object _sellArmed;
        private float _sellArmedTime;

        private bool ConfirmSell(object item, long price)
        {
            if (_sellArmed == item && Time.unscaledTime - _sellArmedTime < ToastSeconds)
            {
                _sellArmed = null;
                ShowToast(Loc.T($"Sold for {WorkCard.FormatMoney(Office.SellPrice(price))}"));
                return true;
            }

            _sellArmed = item;
            _sellArmedTime = Time.unscaledTime;
            ShowToast(Loc.T($"Tap again to sell for {WorkCard.FormatMoney(Office.SellPrice(price))}"));
            return false;
        }

        private void DrawWallActions(UiContext context)
        {
            var spriteRect = _drawnWalls.FirstOrDefault(entry => entry.Item == _selectedWall).Rect;
            var style = context.Style;
            var size = Mathf.Round(style.FontSize * ActionButtonUnits);
            var gap = Mathf.Round(style.FontSize * 0.3f);
            var total = size * 3f + gap * 2f;
            var edge = style.FontSize * 0.5f;
            var left = Mathf.Clamp(spriteRect.center.x - total / 2f, edge, Screen.width - total - edge);
            var top = Mathf.Clamp(spriteRect.y - size - gap, edge, Screen.height - size - edge);

            _blockers.Add(new Rect(left, top, total, size));

            if (ActionButton(style, new Rect(left, top, size, size), "edit_store"))
            {
                context.Company.Office.TryStore(_selectedWall);
                ClearSelection();
            }

            if (ActionButton(style, new Rect(left + size + gap, top, size, size), "sell"))
            {
                var placed = _selectedWall;

                if (ConfirmSell(placed, placed.Item.Price) && context.Company.Office.TrySell(placed, context.Company.Wallet))
                {
                    ClearSelection();
                }
            }

            if (ActionButton(style, new Rect(left + (size + gap) * 2f, top, size, size), "edit_done"))
            {
                ClearSelection();
            }
        }

        private static bool ActionButton(UiStyle style, Rect rect, string iconName)
        {
            var snapped = UiWidgets.Snap(rect);
            var clicked = UiButton.Draw(snapped, GUIContent.none, style.Button);
            var inset = Mathf.Round(snapped.width * 0.18f);

            UiWidgets.DrawTextureFit(
                new Rect(snapped.x + inset, snapped.y + inset, snapped.width - inset * 2f, snapped.height - inset * 2f),
                style.Icon(iconName),
                false);

            return clicked;
        }

        private void DrawToast(UiStyle style, Rect slotBar)
        {
            var age = Time.unscaledTime - _toastTime;

            if (string.IsNullOrEmpty(_toast) || age > ToastSeconds)
            {
                return;
            }

            var content = new GUIContent(_toast);
            var size = style.CenteredLabel.CalcSize(content);
            var padding = style.FontSize * 0.75f;
            var rect = new Rect(
                Screen.width / 2f - size.x / 2f - padding,
                slotBar.y - size.y - padding * 3f,
                size.x + padding * 2f,
                size.y + padding);
            var previousColor = GUI.color;

            GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01((ToastSeconds - age) / ToastFadeSeconds));
            GUI.Box(UiWidgets.Snap(rect), GUIContent.none, style.ProgressBackground);
            GUI.Label(rect, content, style.CenteredLabel);
            GUI.color = previousColor;
        }

        private void ShowToast(string message)
        {
            _toast = message;
            _toastTime = Time.unscaledTime;
        }
    }
}
