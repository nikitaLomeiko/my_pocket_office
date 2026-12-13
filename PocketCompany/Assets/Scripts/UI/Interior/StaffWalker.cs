using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed class StaffWalker
    {
        private const float SpeedUnits = 20f;
        private const float MinPauseSeconds = 1.5f;
        private const float MaxPauseSeconds = 5f;
        private const float MinSitSeconds = 40f;
        private const float MaxSitSeconds = 90f;
        private const int MaxErrands = 2;
        private const int MaxRouteCells = 10;
        private const float VisitChance = 0.6f;
        private const float MinVisitSeconds = 6f;
        private const float MaxVisitSeconds = 12f;

        private const float SocialChance = 0.4f;
        private const float MinChatSeconds = 5f;
        private const float MaxChatSeconds = 9f;
        private const float MinLoungeSeconds = 8f;
        private const float MaxLoungeSeconds = 15f;
        private const float TalkSwapSeconds = 1.1f;
        private const float LoungeFrontShift = 0.45f;

        private const float TripChance = 0.25f;
        private const float TransitSeconds = 1.5f;
        private const int MaxTripStops = 3;

        private const float LivelySeconds = 60f;
        private const float LivelySitSeconds = 3f;

        private static float _livelyUntil = float.NegativeInfinity;

        private static bool Lively => Time.unscaledTime < _livelyUntil;

        private static readonly OfficeStat[] RelaxStats = { OfficeStat.Energy, OfficeStat.Mood, OfficeStat.Rest, OfficeStat.Comfort };

        private static readonly Vector2Int[] Steps =
        {
            new(1, 0),
            new(-1, 0),
            new(0, 1),
            new(0, -1)
        };

        private const string DoorPrefix = "door";

        private readonly List<Vector2> _path = new();
        private Presence _presence = Presence.Present;
        private float _presenceDelay;
        private bool _headingOut;
        private float _pause;
        private float _sitTimer;
        private int _errands;
        private bool _returning;
        private PlacedFurniture _visiting;
        private StaffWalker _partner;
        private Bubble _bubble;
        private float _bubbleTimer;
        private float _bubblePhase;
        private float _loungeTimer;
        private Vector2 _loungeExit;
        private IReadOnlyList<StaffWalker> _roommates = System.Array.Empty<StaffWalker>();
        private IReadOnlyList<RoomInstance> _rooms = System.Array.Empty<RoomInstance>();
        private RoomInstance _tripTarget;
        private bool _exiting;
        private float _transit;
        private int _tripStops;

        public StaffWalker(Employee employee, System.Random random)
        {
            Employee = employee;
            Room = employee.Room;
            Current = Room;
            Seat = employee.Workstation?.Chair;

            if (Seat != null)
            {
                SitDown(random);
                return;
            }

            Position = SpawnPoint(Room.Layout, random);
            _pause = Range(random, 0f, MaxPauseSeconds);
        }

        public Employee Employee { get; }

        public RoomInstance Room { get; }

        public RoomInstance Current { get; private set; }

        public PlacedFurniture Seat { get; }

        public Vector2 Position { get; private set; }

        public bool IsWalking => _path.Count > 0;

        public bool IsVisible => (_presence == Presence.Present || _presence == Presence.Leaving) && _transit <= 0f;

        public bool IsAway => _presence == Presence.Leaving || _presence == Presence.Gone || _presence == Presence.Arriving;

        public bool IsGone => _presence == Presence.Gone;

        public bool IsSitting { get; private set; }

        public bool IsLounging { get; private set; }

        public bool IsFree => _presence == Presence.Present && !IsWalking && !IsLounging && _partner == null && _bubbleTimer <= 0f;

        public string BubbleText
        {
            get
            {
                if (_bubbleTimer <= 0f || !IsVisible)
                {
                    return null;
                }

                var cycle = Mathf.Repeat(Time.unscaledTime / TalkSwapSeconds + _bubblePhase, 2f);

                return _bubble switch
                {
                    Bubble.Code => "</>",
                    Bubble.Talk when cycle < 1f => new string('.', 1 + Mathf.FloorToInt(Mathf.Repeat(Time.unscaledTime * 3f, 3f))),
                    _ => null
                };
            }
        }

        public bool FacesLeft { get; private set; }

        public bool FacesFront { get; private set; } = true;

        public float WalkTime { get; private set; }

        public float Depth => (Position.x + Position.y) / PlacedFurniture.CellUnits;

        public int SeatFacing => FacesFront ? (FacesLeft ? 0 : 1) : (FacesLeft ? 3 : 2);

        public bool Matches(Employee employee)
        {
            return employee.Room == Room && employee.Workstation?.Chair == Seat;
        }

        public static void StartLively()
        {
            _livelyUntil = Time.unscaledTime + LivelySeconds;
        }

        public void SetRoommates(IReadOnlyList<StaffWalker> roommates)
        {
            _roommates = roommates;
        }

        public void Engage(StaffWalker partner, float seconds, bool listening)
        {
            _bubble = Bubble.Talk;
            _bubbleTimer = seconds;
            _bubblePhase = listening ? 1f : 0f;

            if (IsSitting)
            {
                return;
            }

            _path.Clear();
            _pause = Mathf.Max(_pause, seconds);
            Face(partner.Position - Position);
        }

        public void SetRooms(IReadOnlyList<RoomInstance> rooms)
        {
            _rooms = rooms;
        }

        public void SendHome()
        {
            StopSocial();
            ResetTrip();
            _presence = Presence.Gone;
            _path.Clear();
            _returning = false;
            _visiting = null;
            IsSitting = false;
        }

        public void Leave(float delay)
        {
            if (_presence != Presence.Present)
            {
                return;
            }

            _presence = Presence.Leaving;
            _presenceDelay = delay;
            _headingOut = false;
        }

        public void Arrive(float delay, System.Random random)
        {
            if (_presence == Presence.Leaving)
            {
                _presence = Presence.Present;
                _headingOut = false;
                _exiting = false;
                _tripTarget = null;
                _path.Clear();
                _pause = 0f;
                _errands = 0;
                return;
            }

            if (_presence != Presence.Gone)
            {
                return;
            }

            _presence = Presence.Arriving;
            _presenceDelay = delay;
        }

        public void Tick(float delta, System.Random random)
        {
            if (_presence == Presence.Gone)
            {
                return;
            }

            if (_presence == Presence.Arriving)
            {
                TickArrival(delta, random);
                return;
            }

            if (_bubbleTimer > 0f)
            {
                _bubbleTimer -= delta;
            }

            if (Current != Room && (Current == null || !Current.IsPlaced))
            {
                StopSocial();
                ResetTrip();
                Position = CellCenter(DoorCell(Current.Layout));
                _path.Clear();
                _pause = 0f;
                _errands = 0;
            }

            if (_transit > 0f)
            {
                if (_presence == Presence.Leaving)
                {
                    SendHome();
                    return;
                }

                _transit -= delta;

                if (_transit <= 0f)
                {
                    FinishTransit(random);
                }

                return;
            }

            if (_presence == Presence.Leaving)
            {
                StopSocial();

                if (TickLeaving(delta))
                {
                    return;
                }
            }

            if (IsLounging)
            {
                _loungeTimer -= delta;

                if (_loungeTimer <= 0f)
                {
                    IsLounging = false;
                    Position = _loungeExit;
                    _pause = Range(random, MinPauseSeconds, MaxPauseSeconds);
                }

                return;
            }

            if (IsSitting)
            {
                Position = SeatPoint();
                FaceDesk();
                _sitTimer -= delta;

                if (Lively)
                {
                    _sitTimer = Mathf.Min(_sitTimer, LivelySitSeconds);
                }

                if (_sitTimer <= 0f)
                {
                    StandUp(random);
                }

                return;
            }

            if (_path.Count > 0)
            {
                Walk(delta);

                if (_path.Count == 0 && _exiting)
                {
                    BeginTransit();
                }
                else if (_path.Count == 0 && _returning)
                {
                    SitDown(random);
                }
                else if (_path.Count == 0 && _visiting != null)
                {
                    ArriveAtSpot(random);
                }
                else if (_path.Count == 0 && _partner != null)
                {
                    ArriveAtPartner(random);
                }

                return;
            }

            _pause -= delta;

            if (_pause > 0f)
            {
                return;
            }

            _pause = Range(random, MinPauseSeconds, MaxPauseSeconds);

            if (Current != Room)
            {
                if (_tripStops <= 0)
                {
                    HeadBack();
                    return;
                }

                _tripStops--;
                PlanRoute(random);
                return;
            }

            if (Seat != null && _errands <= 0)
            {
                ReturnToSeat(random);
                return;
            }

            _errands--;

            if (TryStartTrip(random))
            {
                return;
            }

            PlanRoute(random);
        }

        private bool TryStartTrip(System.Random random)
        {
            if (Room == null || random.NextDouble() >= TripChance)
            {
                return false;
            }

            var targets = _rooms.Where(room => room != Room && room.IsPlaced).ToList();

            if (targets.Count == 0 || !TryRoute(DoorCell(Current.Layout), out var route))
            {
                return false;
            }

            StopSocial();
            _tripTarget = targets[random.Next(targets.Count)];

            if (route.Count == 0)
            {
                BeginTransit();
                return true;
            }

            StartPath(route);
            _exiting = true;
            return true;
        }

        private void HeadBack()
        {
            StopSocial();
            _visiting = null;
            _tripTarget = Room;
            _exiting = true;

            if (TryRoute(DoorCell(Current.Layout), out var route) && route.Count > 0)
            {
                StartPath(route);
                return;
            }

            BeginTransit();
        }

        private void BeginTransit()
        {
            _exiting = false;
            _path.Clear();
            _transit = TransitSeconds;
        }

        private void FinishTransit(System.Random random)
        {
            _transit = 0f;
            Current = _tripTarget != null && _tripTarget.IsPlaced ? _tripTarget : Room;
            _tripTarget = null;
            Position = CellCenter(DoorCell(Current.Layout));
            _pause = 0f;

            if (Current != Room)
            {
                _tripStops = random.Next(1, MaxTripStops + 1);
                return;
            }

            _errands = 0;
        }

        private void ResetTrip()
        {
            Current = Room;
            _tripTarget = null;
            _exiting = false;
            _transit = 0f;
            _tripStops = 0;
        }

        private void TickArrival(float delta, System.Random random)
        {
            _presenceDelay -= delta;

            if (_presenceDelay > 0f)
            {
                return;
            }

            _presence = Presence.Present;
            ResetTrip();
            Position = CellCenter(DoorCell(Room.Layout));
            IsSitting = false;
            _visiting = null;

            if (Seat != null)
            {
                ReturnToSeat(random);
                return;
            }

            _pause = 0f;
        }

        private bool TickLeaving(float delta)
        {
            if (!_headingOut)
            {
                _presenceDelay -= delta;

                if (_presenceDelay > 0f)
                {
                    return false;
                }

                _headingOut = true;
                IsSitting = false;
                _returning = false;
                _visiting = null;

                if (!TryRoute(DoorCell(Current.Layout), out var route))
                {
                    SendHome();
                    return true;
                }

                StartPath(route);
            }

            if (_path.Count > 0)
            {
                Walk(delta);
            }

            if (_path.Count == 0)
            {
                SendHome();
            }

            return true;
        }

        private static Vector2Int DoorCell(RoomLayout layout)
        {
            var size = layout.CellCount;
            var door = layout.WallItems.FirstOrDefault(placed => placed.Item.Id.StartsWith(DoorPrefix));

            if (door == null)
            {
                return new Vector2Int(0, size / 2);
            }

            var middle = Mathf.Clamp(door.Cell + door.Item.LengthCells / 2, 0, size - 1);
            return door.Wall == WallSide.Left ? new Vector2Int(0, middle) : new Vector2Int(middle, 0);
        }

        private void Walk(float delta)
        {
            var offset = _path[0] - Position;
            var step = SpeedUnits * delta;

            WalkTime += delta;
            Face(offset);

            if (offset.magnitude <= step)
            {
                Position = _path[0];
                _path.RemoveAt(0);
                return;
            }

            Position += offset.normalized * step;
        }

        private void SitDown(System.Random random)
        {
            _path.Clear();
            _returning = false;
            IsSitting = true;
            Position = SeatPoint();
            FaceDesk();
            _sitTimer = Range(random, MinSitSeconds, MaxSitSeconds);
        }

        private void StandUp(System.Random random)
        {
            IsSitting = false;
            _errands = random.Next(1, MaxErrands + 1);
            _pause = 0f;
        }

        private void ReturnToSeat(System.Random random)
        {
            var size = Room.Layout.CellCount;

            if (!TryRoute(CellOf(SeatPoint(), size), out var route))
            {
                SitDown(random);
                return;
            }

            route.Add(SeatPoint());
            StartPath(route);
            _returning = true;
        }

        private void PlanRoute(System.Random random)
        {
            var start = CellOf(Position, Current.Layout.CellCount);
            var all = Reachable(start, out _);
            var reachable = all
                .Where(cell => Mathf.Abs(cell.x - start.x) + Mathf.Abs(cell.y - start.y) <= MaxRouteCells)
                .ToList();

            if (reachable.Count == 0)
            {
                return;
            }

            if (random.NextDouble() < (Lively ? 0.9f : SocialChance) && TryPlanSocial(random, all))
            {
                return;
            }

            if (random.NextDouble() < VisitChance && TryPlanVisit(random, all))
            {
                return;
            }

            if (TryRoute(reachable[random.Next(reachable.Count)], out var route))
            {
                StartPath(route);
            }
        }

        private bool TryPlanSocial(System.Random random, List<Vector2Int> reachable)
        {
            var targets = _roommates
                .Where(other => other != this && other.IsVisible && !other.IsAway && !other.IsLounging && other._partner == null && (other.IsSitting || other.IsFree))
                .ToList();

            if (targets.Count == 0)
            {
                return false;
            }

            var target = targets[random.Next(targets.Count)];
            var center = CellOf(target.Position, Current.Layout.CellCount);
            var spots = reachable.Where(cell => Mathf.Abs(cell.x - center.x) + Mathf.Abs(cell.y - center.y) == 1).ToList();

            if (spots.Count == 0 || !TryRoute(spots[random.Next(spots.Count)], out var route))
            {
                return false;
            }

            StartPath(route);
            _partner = target;
            return true;
        }

        private void ArriveAtPartner(System.Random random)
        {
            var partner = _partner;
            var seconds = Range(random, MinChatSeconds, MaxChatSeconds);

            _partner = null;

            if (!partner.IsVisible || partner.IsAway || partner.IsLounging)
            {
                return;
            }

            Face(partner.Position - Position);
            _pause = seconds;

            if (partner.IsSitting && random.NextDouble() < 0.5)
            {
                _bubble = Bubble.Code;
                _bubbleTimer = seconds;
                return;
            }

            _bubble = Bubble.Talk;
            _bubbleTimer = seconds;
            _bubblePhase = 0f;
            partner.Engage(this, seconds, true);
        }

        private void ArriveAtSpot(System.Random random)
        {
            var spot = _visiting;
            _visiting = null;

            if (spot.Item.Category is FurnitureCategory.Sofa or FurnitureCategory.Pouf)
            {
                _loungeExit = Position;
                Position = Center(spot) + Vector2.one * (LoungeFrontShift * PlacedFurniture.CellUnits);
                IsLounging = true;
                FacesFront = true;
                FacesLeft = random.NextDouble() < 0.5;
                _loungeTimer = Range(random, MinLoungeSeconds, MaxLoungeSeconds);
                return;
            }

            Face(Center(spot) - Position);
            _pause = Range(random, MinVisitSeconds, MaxVisitSeconds);
        }

        private void StopSocial()
        {
            _partner = null;
            _bubbleTimer = 0f;

            if (IsLounging)
            {
                IsLounging = false;
                Position = _loungeExit;
            }
        }

        private bool TryPlanVisit(System.Random random, List<Vector2Int> reachable)
        {
            var spots = Current.Layout.Items
                .Where(IsRelaxSpot)
                .SelectMany(placed => reachable.Where(cell => Touches(placed, cell)).Select(cell => (Item: placed, Cell: cell)))
                .ToList();

            if (spots.Count == 0)
            {
                return false;
            }

            var spot = spots[random.Next(spots.Count)];

            if (!TryRoute(spot.Cell, out var route))
            {
                return false;
            }

            StartPath(route);
            _visiting = spot.Item;
            return true;
        }

        private static bool IsRelaxSpot(PlacedFurniture placed)
        {
            return !placed.Item.IsDesk && !placed.Item.IsSeat && placed.Item.Bonuses.Any(bonus => RelaxStats.Contains(bonus.Stat));
        }

        private static bool Touches(PlacedFurniture placed, Vector2Int cell)
        {
            var insideA = cell.x >= placed.CellA && cell.x < placed.CellA + placed.CellsA;
            var insideB = cell.y >= placed.CellB && cell.y < placed.CellB + placed.CellsB;
            var nearA = cell.x == placed.CellA - 1 || cell.x == placed.CellA + placed.CellsA;
            var nearB = cell.y == placed.CellB - 1 || cell.y == placed.CellB + placed.CellsB;

            return (insideA && nearB) || (insideB && nearA);
        }

        private bool TryRoute(Vector2Int goal, out List<Vector2> route)
        {
            var start = CellOf(Position, Current.Layout.CellCount);

            route = new List<Vector2>();
            Reachable(start, out var previous);

            if (!previous.ContainsKey(goal))
            {
                return false;
            }

            for (var cell = goal; cell != start; cell = previous[cell])
            {
                route.Add(CellCenter(cell));
            }

            route.Reverse();
            return true;
        }

        private List<Vector2Int> Reachable(Vector2Int start, out Dictionary<Vector2Int, Vector2Int> previous)
        {
            var size = Current.Layout.CellCount;
            var blocked = BlockedCells(Current.Layout, Current == Room ? Seat : null);
            var queue = new Queue<Vector2Int>();
            var reachable = new List<Vector2Int>();

            previous = new Dictionary<Vector2Int, Vector2Int> { [start] = start };
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();

                foreach (var step in Steps)
                {
                    var next = cell + step;

                    if (next.x < 0 || next.y < 0 || next.x >= size || next.y >= size
                        || blocked.Contains(next) || previous.ContainsKey(next))
                    {
                        continue;
                    }

                    previous[next] = cell;
                    reachable.Add(next);
                    queue.Enqueue(next);
                }
            }

            return reachable;
        }

        private void StartPath(List<Vector2> route)
        {
            _path.Clear();
            _path.AddRange(route);
            WalkTime = 0f;
        }

        private Vector2 SeatPoint()
        {
            return Center(Seat);
        }

        private void FaceDesk()
        {
            var desk = Employee.Workstation?.Desk;

            if (desk != null)
            {
                Face(Center(desk) - SeatPoint());
            }
        }

        private void Face(Vector2 offset)
        {
            if (Mathf.Abs(offset.x - offset.y) > 0.01f)
            {
                FacesLeft = offset.x - offset.y < 0f;
            }

            if (Mathf.Abs(offset.x + offset.y) > 0.01f)
            {
                FacesFront = offset.x + offset.y > 0f;
            }
        }

        private static Vector2 Center(PlacedFurniture placed)
        {
            return new Vector2(placed.CellA + placed.CellsA / 2f, placed.CellB + placed.CellsB / 2f) * PlacedFurniture.CellUnits;
        }

        private static Vector2 SpawnPoint(RoomLayout layout, System.Random random)
        {
            var size = layout.CellCount;
            var blocked = BlockedCells(layout, null);
            var free = Enumerable.Range(0, size * size)
                .Select(index => new Vector2Int(index % size, index / size))
                .Where(cell => !blocked.Contains(cell))
                .ToArray();

            if (free.Length == 0)
            {
                return CellCenter(new Vector2Int(size / 2, size / 2));
            }

            return CellCenter(free[random.Next(free.Length)]);
        }

        private static HashSet<Vector2Int> BlockedCells(RoomLayout layout, PlacedFurniture seat)
        {
            var blocked = new HashSet<Vector2Int>();

            foreach (var placed in layout.Items.Where(placed => placed != seat))
            {
                for (var a = 0; a < placed.CellsA; a++)
                {
                    for (var b = 0; b < placed.CellsB; b++)
                    {
                        blocked.Add(new Vector2Int(placed.CellA + a, placed.CellB + b));
                    }
                }
            }

            return blocked;
        }

        private static Vector2Int CellOf(Vector2 position, int size)
        {
            var units = PlacedFurniture.CellUnits;

            return new Vector2Int(
                Mathf.Clamp(Mathf.FloorToInt(position.x / units), 0, size - 1),
                Mathf.Clamp(Mathf.FloorToInt(position.y / units), 0, size - 1));
        }

        private static Vector2 CellCenter(Vector2Int cell)
        {
            return ((Vector2)cell + Vector2.one * 0.5f) * PlacedFurniture.CellUnits;
        }

        private static float Range(System.Random random, float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }

        private enum Bubble
        {
            None,
            Talk,
            Code
        }

        private enum Presence
        {
            Present,
            Leaving,
            Gone,
            Arriving
        }
    }
}
