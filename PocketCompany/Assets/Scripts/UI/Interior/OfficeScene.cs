using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed partial class OfficeScene
    {
        private const float RoomFill = 0.95f;
        private const float GhostAlpha = 0.75f;
        private const float InactiveRoomAlpha = 0.4f;
        private const float PreviewRoomAlpha = 0.35f;
        private const float BoundsMargin = 120f;

        private static readonly Color GridLight = new(1f, 1f, 1f, 0.06f);
        private static readonly Color GridDark = new(1f, 1f, 1f, 0.12f);
        private static readonly Color SelectedPatch = new(0.37f, 0.82f, 0.86f, 0.5f);
        private static readonly Color ValidPatch = new(0.36f, 0.88f, 0.54f, 0.5f);
        private static readonly Color InvalidPatch = new(0.95f, 0.3f, 0.3f, 0.55f);
        private static readonly Color PreviewTint = new(0.6f, 1f, 0.7f, PreviewRoomAlpha);

        private readonly OfficeCamera _camera = new();
        private readonly List<(PlacedFurniture Item, Rect Rect)> _drawn = new();
        private readonly List<(PlacedWallItem Item, Rect Rect)> _drawnWalls = new();
        private readonly List<(int GridA, int GridB, Vector2 Center)> _attachSpots = new();

        private OfficeProjection? _projection;

        public bool IsEditing { get; private set; }

        public void ToggleEditing()
        {
            IsEditing = !IsEditing;
            _inspected = null;
            ClearSelection();
            ResetRoomTools();
        }

        public void DrawWorld(UiContext context, Rect area)
        {
            var style = context.Style;
            var office = context.Company.Office;
            var activeLayout = office.ActiveLayout;

            _drawn.Clear();
            _drawnStaff.Clear();
            _fatigueBars.Clear();
            _drawnWalls.Clear();
            _attachSpots.Clear();
            _fxAnchors.Clear();
            _projection = null;
            UpdateShake();

            if ((_selected != null && !activeLayout.Items.Contains(_selected))
                || (_selectedWall != null && !activeLayout.WallItems.Contains(_selectedWall)))
            {
                ClearSelection();
            }

            var activeTexture = style.Image(office.ActiveInstance.Wallpaper.TextureName(false));

            if (activeTexture == null)
            {
                return;
            }

            UpdateCamera(office, activeTexture, area);
            UpdateStaff(context.Company);

            if (_selectedRoom != null && !_selectedRoom.IsPlaced)
            {
                _selectedRoom = null;
            }

            var activeDepth = Depth(office.ActiveInstance);

            foreach (var instance in office.Placed.OrderBy(Depth).ToArray())
            {
                var cutaway = instance != office.ActiveInstance && Depth(instance) > activeDepth;
                DrawRoom(style, office, instance, cutaway);
            }

            if (IsEditing && _pendingInstance != null)
            {
                DrawAttachPreviews(style, office);
            }

            DrawLights();
            DrawEffects(style, context.Company);
            DrawFatigueBars(style, context.Company);
        }

        private void UpdateCamera(Office office, Texture2D activeTexture, Rect area)
        {
            var fitZoom = Mathf.Min(area.width / (activeTexture.width / 2f), area.height / (activeTexture.height / 2f)) * RoomFill;

            _camera.Frame(area, fitZoom, SourceBounds(office), RoomCenter(office.ActiveInstance));

            if (Event.current.type == EventType.Repaint)
            {
                _camera.Tick(Time.unscaledDeltaTime);
            }

            if (Event.current.type == EventType.Layout)
            {
                TrackPinch();
            }
        }

        private void DrawRoom(UiStyle style, Office office, RoomInstance instance, bool cutaway)
        {
            var room = instance.Room;
            var texture = style.Image(instance.Wallpaper.TextureName(cutaway));
            var floor = style.Image(instance.Floor.TextureName(cutaway));
            var wallHeight = cutaway ? OfficeProjection.CutawayWallHeight : OfficeProjection.FullWallHeight;

            if (texture == null)
            {
                return;
            }

            var isActive = instance == office.ActiveInstance;
            var alpha = isActive ? 1f : InactiveRoomAlpha;
            var rect = RoomRect(room, instance.OriginA, instance.OriginB, texture, wallHeight);

            DrawRoomTextures(rect, floor, texture, new Color(1f, 1f, 1f, alpha));

            var projection = new OfficeProjection(rect, texture, room.Size, wallHeight);
            var layout = instance.Layout;

            if (IsEditing && instance == _selectedRoom)
            {
                var cells = room.Size * PlacedFurniture.CellsPerTile;
                projection.DrawFloorPatch(0f, 0f, cells, cells, _movingRoom ? PreviewTint : SelectedPatch);
                _selectedRoomTop = new Vector2(rect.center.x, projection.WorldToScreen(0f, 0f).y);
            }

            if (isActive)
            {
                _projection = projection;

                if (IsEditing)
                {
                    DrawGrid(projection);
                    DrawSelectionPatch(layout, projection);
                    DrawWallSelectionPatch(layout, projection);
                }
            }

            if (!cutaway)
            {
                DrawWallItems(style, layout, projection, alpha, isActive);
            }

            DrawFurniture(style, instance, projection, alpha, isActive);
        }

        private void DrawAttachPreviews(UiStyle style, Office office)
        {
            var room = _pendingInstance.Room;
            var texture = style.Image(_pendingInstance.Wallpaper.TextureName(false));
            var floor = style.Image(_pendingInstance.Floor.TextureName(false));

            if (texture == null)
            {
                return;
            }

            var spots = _pendingInstance.IsPlaced
                ? office.FreeSpots(_pendingInstance).Where(spot => office.CanMove(_pendingInstance, spot.A, spot.B))
                : office.FreeSpots().Where(spot => office.CanPlace(_pendingInstance, spot.A, spot.B));
            var pitch = _pendingInstance.Pitch;

            foreach (var (gridA, gridB) in spots.OrderBy(spot => spot.A + spot.B))
            {
                var originA = gridA * pitch;
                var originB = gridB * pitch;
                DrawRoomTextures(RoomRect(room, originA, originB, texture, OfficeProjection.FullWallHeight), floor, texture, PreviewTint);
                _attachSpots.Add((gridA, gridB, _camera.ToScreen(RoomCenter(originA, originB, _pendingInstance.Extent))));
            }
        }

        private static void DrawRoomTextures(Rect rect, Texture2D floor, Texture2D walls, Color tint)
        {
            var previousColor = GUI.color;

            GUI.color = tint;

            if (floor != null)
            {
                floor.filterMode = FilterMode.Bilinear;
                GUI.DrawTexture(rect, floor, ScaleMode.StretchToFill);
            }

            walls.filterMode = FilterMode.Bilinear;
            GUI.DrawTexture(rect, walls, ScaleMode.StretchToFill);
            GUI.color = previousColor;
        }

        private Rect RoomRect(RoomItem room, int originA, int originB, Texture2D texture, int wallHeight)
        {
            var floor = OfficeProjection.Project(originA, originB);
            var topLeft = _camera.ToScreen(floor - OfficeProjection.FloorOrigin(room.Size, wallHeight));
            var size = new Vector2(texture.width, texture.height) / 2f * _camera.Zoom;

            return UiWidgets.Snap(new Rect(topLeft, size));
        }

        private static Vector2 RoomCenter(RoomInstance instance)
        {
            return RoomCenter(instance.OriginA, instance.OriginB, instance.Extent);
        }

        private static Vector2 RoomCenter(int originA, int originB, int extent)
        {
            var half = extent / 2f;
            return OfficeProjection.Project(originA + half, originB + half);
        }

        private static float Depth(RoomInstance instance)
        {
            return instance.OriginA + instance.OriginB + instance.Extent;
        }

        private static Rect SourceBounds(Office office)
        {
            var centers = office.Placed.Select(RoomCenter).ToArray();
            var min = centers.Aggregate(Vector2.Min);
            var max = centers.Aggregate(Vector2.Max);

            return Rect.MinMaxRect(min.x - BoundsMargin, min.y - BoundsMargin, max.x + BoundsMargin, max.y + BoundsMargin);
        }

        private RoomInstance RoomAt(Office office, Vector2 screen)
        {
            var world = OfficeProjection.Unproject(_camera.ToSource(screen));
            return office.Placed.FirstOrDefault(instance => instance.Contains(world.x, world.y));
        }

        private void DrawGrid(OfficeProjection projection)
        {
            var cells = PlacedFurniture.CellsPerTile;

            for (var a = 0; a < projection.RoomSize; a++)
            {
                for (var b = 0; b < projection.RoomSize; b++)
                {
                    projection.DrawFloorPatch(a * cells, b * cells, cells, cells, (a + b) % 2 == 0 ? GridLight : GridDark);
                }
            }
        }

        private void DrawSelectionPatch(RoomLayout layout, OfficeProjection projection)
        {
            if (_selected == null)
            {
                return;
            }

            var cell = CurrentCell(_selected);
            var color = SelectedPatch;

            if (_dragging)
            {
                color = layout.CanPlace(_selected.Item, cell.x, cell.y, _selected.Facing, _selected) ? ValidPatch : InvalidPatch;
            }

            projection.DrawFloorPatch(cell.x, cell.y, _selected.CellsA, _selected.CellsB, color);
        }

        private void DrawWallSelectionPatch(RoomLayout layout, OfficeProjection projection)
        {
            if (_selectedWall == null)
            {
                return;
            }

            var (wall, cell) = CurrentWallSpot(_selectedWall);
            var item = _selectedWall.Item;
            var color = SelectedPatch;

            if (_dragging)
            {
                color = layout.CanPlace(item, wall, cell, _selectedWall) ? ValidPatch : InvalidPatch;
            }

            projection.DrawWallPatch(wall, cell * PlacedFurniture.CellUnits, item.LengthUnits, WallSprites.Height(item), color);
        }

        private void DrawWallItems(UiStyle style, RoomLayout layout, OfficeProjection projection, float alpha, bool interactive)
        {
            foreach (var placed in layout.WallItems)
            {
                var (wall, cell) = CurrentWallSpot(placed);
                var texture = style.Image(WallSprites.TextureName(placed.Item, wall));

                if (texture == null)
                {
                    continue;
                }

                var basePoint = projection.WallPointToScreen(wall, cell * PlacedFurniture.CellUnits);
                var anchor = WallSprites.Anchor(placed.Item, wall) * projection.PixelScale;
                var rect = new Rect(basePoint - anchor, new Vector2(texture.width, texture.height) / 2f * projection.PixelScale);
                var isGhost = _dragging && placed == _selectedWall;
                var previousColor = GUI.color;

                texture.filterMode = FilterMode.Bilinear;
                GUI.color = new Color(1f, 1f, 1f, alpha * (isGhost ? GhostAlpha : 1f));
                GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill);
                GUI.color = previousColor;

                if (interactive)
                {
                    _drawnWalls.Add((placed, rect));
                }
            }
        }

        private (WallSide Wall, int Cell) CurrentWallSpot(PlacedWallItem placed)
        {
            return _dragging && placed == _selectedWall ? _wallGhost : (placed.Wall, placed.Cell);
        }

        private void DrawFurniture(UiStyle style, RoomInstance instance, OfficeProjection projection, float alpha, bool interactive)
        {
            var walkers = WalkersIn(instance)
                .Where(walker => !(IsEditing && walker.IsSitting && walker.Seat == _selected))
                .ToArray();
            var occupiedSeats = walkers.Where(walker => walker.IsSitting).ToDictionary(walker => walker.Seat);

            foreach (var box in SortForDrawing(instance.Layout.Items, walkers))
            {
                if (box.Walker != null)
                {
                    DrawWalker(style, box.Walker, projection, alpha, interactive);
                    continue;
                }

                var placed = box.Furniture;
                var facing = DisplayFacing(placed, occupiedSeats);
                var texture = style.Image(FurnitureSprites.TextureName(placed.Item, facing));

                if (texture == null)
                {
                    continue;
                }

                var rect = SpriteRect(projection, texture, placed.Item, facing, CurrentCell(placed));
                var isGhost = _dragging && placed == _selected;
                var previousColor = GUI.color;

                texture.filterMode = FilterMode.Bilinear;
                GUI.color = new Color(1f, 1f, 1f, alpha * (isGhost ? GhostAlpha : 1f));
                GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill);
                GUI.color = previousColor;

                if (interactive)
                {
                    _drawn.Add((placed, rect));
                }
            }
        }

        private int DisplayFacing(PlacedFurniture placed, Dictionary<PlacedFurniture, StaffWalker> occupiedSeats)
        {
            if (!occupiedSeats.TryGetValue(placed, out var sitter))
            {
                return placed.Facing;
            }

            return sitter.SeatFacing;
        }

        private Vector2Int CurrentCell(PlacedFurniture placed)
        {
            return _dragging && placed == _selected ? _ghost : new Vector2Int(placed.CellA, placed.CellB);
        }

        private static Rect SpriteRect(OfficeProjection projection, Texture2D texture, FurnitureItem item, int facing, Vector2Int cell)
        {
            var units = PlacedFurniture.CellUnits;
            var offset = FurnitureSprites.FootprintOffset(item, facing);
            var basePoint = projection.WorldToScreen(cell.x * units + offset.x, cell.y * units + offset.y);
            var anchor = FurnitureSprites.Anchor(item, facing) * projection.PixelScale;
            var size = new Vector2(texture.width, texture.height) / 2f * projection.PixelScale;

            return new Rect(basePoint - anchor, size);
        }
    }
}
