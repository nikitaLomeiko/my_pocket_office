using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed partial class OfficeScene
    {
        private const float DragStartUnits = 0.5f;
        private const float WheelZoomStep = 0.08f;

        private PlacedFurniture _selected;
        private PlacedWallItem _selectedWall;
        private (WallSide Wall, int Cell) _wallGhost;
        private int _wallGrab;
        private bool _pressed;
        private bool _dragging;
        private float _dragDistance;
        private Vector2Int _grab;
        private Vector2Int _ghost;
        private bool _panning;
        private float _panDistance;
        private bool _pinching;
        private bool _pinchedDuringGesture;
        private float _pinchDistance;
        private Vector2 _pinchCenter;

        public void HandleInput(UiContext context)
        {
            if (_projection == null)
            {
                return;
            }

            var current = Event.current;
            var position = current.mousePosition;

            switch (current.type)
            {
                case EventType.ScrollWheel:
                    OnScroll(current, position);
                    break;
                case EventType.MouseDown:
                    OnPress(context, current, position);
                    break;
                case EventType.MouseDrag:
                    OnDrag(context, current, position);
                    break;
                case EventType.MouseUp:
                    OnRelease(context, current, position);
                    break;
            }
        }

        private void OnScroll(Event current, Vector2 position)
        {
            if (!_camera.Viewport.Contains(position) || IsBlocked(position))
            {
                return;
            }

            _camera.ZoomAt(position, Mathf.Exp(-current.delta.y * WheelZoomStep));
            current.Use();
        }

        private void OnPress(UiContext context, Event current, Vector2 position)
        {
            if (current.button != 0 || IsBlocked(position) || !_camera.Viewport.Contains(position))
            {
                return;
            }

            var hit = IsEditing ? HitTest(position) : null;
            var wallHit = IsEditing && hit == null ? HitTestWall(position) : null;

            if (hit != null)
            {
                ClearSelection();
                _selected = hit;
                _pressed = true;
                _dragDistance = 0f;
                _ghost = new Vector2Int(hit.CellA, hit.CellB);
                _grab = _projection.Value.ScreenToCell(position) - _ghost;
            }
            else if (wallHit != null)
            {
                ClearSelection();
                _selectedWall = wallHit;
                _pressed = true;
                _dragDistance = 0f;
                _wallGhost = (wallHit.Wall, wallHit.Cell);
                _wallGrab = PointerCell(position).Cell - wallHit.Cell;
            }
            else
            {
                _panning = true;
                _panDistance = 0f;
                _pinchedDuringGesture = _pinching;
            }

            current.Use();
        }

        private void OnDrag(UiContext context, Event current, Vector2 position)
        {
            if (_pressed && (_selected != null || _selectedWall != null))
            {
                _dragDistance += current.delta.magnitude;

                if (_dragDistance > context.Style.FontSize * DragStartUnits)
                {
                    _dragging = true;
                }

                if (_dragging && _selected != null)
                {
                    _ghost = _projection.Value.ScreenToCell(position) - _grab;
                }

                if (_dragging && _selectedWall != null)
                {
                    var pointer = PointerCell(position);
                    _wallGhost = (pointer.Wall, pointer.Cell - _wallGrab);
                }

                current.Use();
                return;
            }

            if (!_panning)
            {
                return;
            }

            if (!_pinching)
            {
                _panDistance += current.delta.magnitude;
                _camera.Pan(current.delta);
            }

            current.Use();
        }

        private void OnRelease(UiContext context, Event current, Vector2 position)
        {
            if (_pressed)
            {
                ReleaseFurniture(context);
                current.Use();
                return;
            }

            if (!_panning)
            {
                return;
            }

            _panning = false;

            if (_panDistance < context.Style.FontSize * DragStartUnits && !_pinching && !_pinchedDuringGesture)
            {
                OnTap(context, position);
            }

            current.Use();
        }

        private void ReleaseFurniture(UiContext context)
        {
            var layout = context.Company.Office.ActiveLayout;

            if (_dragging && _selected != null && _ghost != new Vector2Int(_selected.CellA, _selected.CellB))
            {
                if (!layout.TryMove(_selected, _ghost.x, _ghost.y))
                {
                    ShowToast(Loc.T("Can't place it here"));
                }
            }

            if (_dragging && _selectedWall != null && _wallGhost != (_selectedWall.Wall, _selectedWall.Cell))
            {
                if (!layout.TryMove(_selectedWall, _wallGhost.Wall, _wallGhost.Cell))
                {
                    ShowToast(Loc.T("Can't place it here"));
                }
            }

            _pressed = false;
            _dragging = false;
        }

        private void OnTap(UiContext context, Vector2 position)
        {
            var office = context.Company.Office;
            var room = RoomAt(office, position);

            if (IsEditing && _pendingInstance != null)
            {
                ResetRoomTools();
                ShowToast(Loc.T("Cancelled"));
                return;
            }

            if (IsEditing && _buildTab == RoomsTab)
            {
                SelectRoom(office, room);
                return;
            }

            if (!IsEditing)
            {
                if (TryInspect(position))
                {
                    return;
                }

                if (_inspected != null)
                {
                    _inspected = null;
                    return;
                }
            }

            if (room != null && room != office.ActiveInstance)
            {
                office.TrySetActive(room);
                ClearSelection();
                _camera.FocusOn(RoomCenter(room));
                return;
            }

            if (IsEditing)
            {
                ClearSelection();
            }
        }

        private void SelectRoom(Office office, RoomInstance room)
        {
            if (room == null)
            {
                _selectedRoom = null;
                return;
            }

            if (room == office.Hub)
            {
                _selectedRoom = null;
                ShowToast(Loc.T("The main room stays in place"));
                return;
            }

            _selectedRoom = room;
            office.TrySetActive(room);
            ClearSelection();
        }

        private void TrackPinch()
        {
            if (Input.touchCount < 2)
            {
                _pinching = false;
                return;
            }

            var first = TouchPosition(Input.GetTouch(0));
            var second = TouchPosition(Input.GetTouch(1));
            var distance = Vector2.Distance(first, second);
            var center = (first + second) / 2f;

            if (_pinching && _pinchDistance > 0f)
            {
                _camera.ZoomAt(center, distance / _pinchDistance);
                _camera.Pan(center - _pinchCenter);
            }

            if (_pressed && !_dragging)
            {
                _pressed = false;
            }

            if (_dragging)
            {
                _dragging = false;
                _pressed = false;
            }

            _pinching = true;
            _pinchedDuringGesture = true;
            _pinchDistance = distance;
            _pinchCenter = center;
        }

        private static Vector2 TouchPosition(Touch touch)
        {
            return new Vector2(touch.position.x, Screen.height - touch.position.y);
        }

        private bool IsBlocked(Vector2 position)
        {
            return _blockers.Any(blocker => blocker.Contains(position));
        }

        private (WallSide Wall, int Cell) PointerCell(Vector2 position)
        {
            var (wall, offset) = _projection.Value.ScreenToWall(position);
            return (wall, Mathf.FloorToInt(offset / PlacedFurniture.CellUnits));
        }

        private PlacedWallItem HitTestWall(Vector2 position)
        {
            for (var i = _drawnWalls.Count - 1; i >= 0; i--)
            {
                if (_drawnWalls[i].Rect.Contains(position))
                {
                    return _drawnWalls[i].Item;
                }
            }

            return null;
        }

        private PlacedFurniture HitTest(Vector2 position)
        {
            for (var i = _drawn.Count - 1; i >= 0; i--)
            {
                if (_drawn[i].Rect.Contains(position))
                {
                    return _drawn[i].Item;
                }
            }

            return null;
        }

        private void ClearSelection()
        {
            _selected = null;
            _selectedWall = null;
            _pressed = false;
            _dragging = false;
        }
    }
}
