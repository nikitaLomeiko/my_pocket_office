using System.Collections.Generic;
using System.Linq;
using PocketCompany.Economy;

namespace PocketCompany.Business
{
    public sealed partial class Office
    {
        public const int WallThickness = 8;
        private const double RoomPriceGrowth = 1.8;

        private readonly Dictionary<string, int> _furniture = new();
        private readonly Dictionary<string, int> _wallItems = new();
        private readonly List<RoomInstance> _rooms = new();
        private readonly HashSet<RoomFinish> _finishes = new();
        private int _nextRoomId;

        public Office()
        {
            Hub = CreateInstance(RoomCatalog.All.First(room => room.Id == RoomCatalog.StartingRoomId));
            Hub.PlaceAt(0, 0);
            ActiveInstance = Hub;
        }

        public RoomInstance Hub { get; private set; }

        public RoomInstance ActiveInstance { get; private set; }

        public RoomItem ActiveRoom => ActiveInstance.Room;

        public RoomLayout ActiveLayout => ActiveInstance.Layout;

        public IEnumerable<RoomInstance> Placed => _rooms.Where(room => room.IsPlaced);

        public IReadOnlyList<RoomInstance> Rooms => _rooms;

        private List<Workstation> _workstations;
        private int _workstationsRevision = -1;

        public IReadOnlyList<Workstation> Workstations()
        {
            if (_workstations == null || _workstationsRevision != RoomLayout.Revision)
            {
                _workstations = Placed
                    .SelectMany(room => room.Layout.Workstations().Select(pair => new Workstation(room, pair.Desk, pair.Chair)))
                    .ToList();
                _workstationsRevision = RoomLayout.Revision;
            }

            return _workstations;
        }

        public int CountOf(RoomItem room)
        {
            return _rooms.Count(instance => instance.Room == room);
        }

        public int StoredCountOf(RoomItem room)
        {
            return _rooms.Count(instance => instance.Room == room && !instance.IsPlaced);
        }

        public RoomInstance FirstStored(RoomItem room)
        {
            return _rooms.FirstOrDefault(instance => instance.Room == room && !instance.IsPlaced);
        }

        public long RoomPrice(RoomItem room)
        {
            var extra = System.Math.Max(0, _rooms.Count - 1);
            return (long)System.Math.Round(room.Price * System.Math.Pow(RoomPriceGrowth, extra) / 50.0) * 50;
        }

        public RoomInstance TryBuy(RoomItem room, Wallet wallet)
        {
            if (!wallet.TrySpend(CurrencyType.Dollars, RoomPrice(room)))
            {
                return null;
            }

            return CreateInstance(room);
        }

        public RoomInstance RoomAtGrid(int gridA, int gridB)
        {
            return Placed.FirstOrDefault(room => room.GridA == gridA && room.GridB == gridB);
        }

        public IEnumerable<(int A, int B)> FreeSpots(RoomInstance ignore = null)
        {
            var spots = new HashSet<(int, int)>();

            foreach (var room in Placed.Where(room => room != ignore))
            {
                foreach (var side in RoomSides.All)
                {
                    var (stepA, stepB) = RoomSides.Step(side);
                    var spot = (room.GridA + stepA, room.GridB + stepB);

                    if (Placed.All(other => other == ignore || other.GridA != spot.Item1 || other.GridB != spot.Item2))
                    {
                        spots.Add(spot);
                    }
                }
            }

            return spots;
        }

        public bool CanPlace(RoomInstance instance, int gridA, int gridB)
        {
            return _rooms.Contains(instance) && !instance.IsPlaced && FreeSpots().Contains((gridA, gridB));
        }

        public bool TryPlace(RoomInstance instance, int gridA, int gridB)
        {
            if (!CanPlace(instance, gridA, gridB))
            {
                return false;
            }

            instance.PlaceAt(gridA, gridB);
            return true;
        }

        public bool CanMove(RoomInstance instance, int gridA, int gridB)
        {
            if (instance == Hub || !instance.IsPlaced || (instance.GridA == gridA && instance.GridB == gridB))
            {
                return false;
            }

            if (!FreeSpots(instance).Contains((gridA, gridB)))
            {
                return false;
            }

            var cells = Placed.Where(room => room != instance).Select(room => (room.GridA, room.GridB)).ToList();
            cells.Add((gridA, gridB));
            return IsConnected(cells);
        }

        public bool TryMove(RoomInstance instance, int gridA, int gridB)
        {
            if (!CanMove(instance, gridA, gridB))
            {
                return false;
            }

            instance.PlaceAt(gridA, gridB);
            return true;
        }

        public bool CanTakeDown(RoomInstance instance)
        {
            if (instance == Hub || !instance.IsPlaced)
            {
                return false;
            }

            return IsConnected(Placed.Where(room => room != instance).Select(room => (room.GridA, room.GridB)).ToList());
        }

        public bool TryTakeDown(RoomInstance instance)
        {
            if (!CanTakeDown(instance))
            {
                return false;
            }

            instance.Layout.Clear();
            instance.TakeDown();

            if (ActiveInstance == instance)
            {
                ActiveInstance = Hub;
            }

            return true;
        }

        public bool TrySetActive(RoomInstance instance)
        {
            if (!instance.IsPlaced)
            {
                return false;
            }

            ActiveInstance = instance;
            return true;
        }

        public bool Owns(RoomFinish finish)
        {
            return finish.IsFree || _finishes.Contains(finish);
        }

        public bool TryBuy(RoomFinish finish, Wallet wallet)
        {
            if (Owns(finish) || !wallet.TrySpend(CurrencyType.Dollars, finish.Price))
            {
                return false;
            }

            _finishes.Add(finish);
            return true;
        }

        public bool TryApply(RoomInstance instance, RoomFinish finish)
        {
            if (!Owns(finish) || !_rooms.Contains(instance) || instance.Uses(finish))
            {
                return false;
            }

            instance.Apply(finish);
            return true;
        }

        public int StoredCountOf(FurnitureItem item)
        {
            return CountOf(item) - _rooms.Sum(room => room.Layout.CountOf(item));
        }

        public PlacedFurniture TryPlaceFromStorage(FurnitureItem item)
        {
            return StoredCountOf(item) > 0 ? ActiveLayout.TryPlaceAnywhere(item) : null;
        }

        public bool TryStore(PlacedFurniture placed)
        {
            return ActiveLayout.Remove(placed);
        }

        public int CountOf(FurnitureItem item)
        {
            return _furniture.TryGetValue(item.Id, out var count) ? count : 0;
        }

        public bool TryBuy(FurnitureItem item, Wallet wallet)
        {
            if (!wallet.TrySpend(CurrencyType.Dollars, item.Price))
            {
                return false;
            }

            _furniture[item.Id] = CountOf(item) + 1;
            return true;
        }

        public int CountOf(WallItem item)
        {
            return _wallItems.TryGetValue(item.Id, out var count) ? count : 0;
        }

        public int StoredCountOf(WallItem item)
        {
            return CountOf(item) - _rooms.Sum(room => room.Layout.CountOf(item));
        }

        public bool TryBuy(WallItem item, Wallet wallet)
        {
            if (!wallet.TrySpend(CurrencyType.Dollars, item.Price))
            {
                return false;
            }

            _wallItems[item.Id] = CountOf(item) + 1;
            return true;
        }

        public PlacedWallItem TryPlaceFromStorage(WallItem item)
        {
            return StoredCountOf(item) > 0 ? ActiveLayout.TryPlaceAnywhere(item) : null;
        }

        public bool TryStore(PlacedWallItem placed)
        {
            return ActiveLayout.Remove(placed);
        }

        public const float SellShare = 0.5f;

        public static long SellPrice(long price)
        {
            return (long)System.Math.Round(price * SellShare / 10.0) * 10;
        }

        public bool TrySell(PlacedFurniture placed, Wallet wallet)
        {
            if (!ActiveLayout.Remove(placed))
            {
                return false;
            }

            _furniture[placed.Item.Id] = System.Math.Max(0, CountOf(placed.Item) - 1);
            wallet.Add(CurrencyType.Dollars, SellPrice(placed.Item.Price));
            return true;
        }

        public bool TrySell(PlacedWallItem placed, Wallet wallet)
        {
            if (!ActiveLayout.Remove(placed))
            {
                return false;
            }

            _wallItems[placed.Item.Id] = System.Math.Max(0, CountOf(placed.Item) - 1);
            wallet.Add(CurrencyType.Dollars, SellPrice(placed.Item.Price));
            return true;
        }

        public int GrantWorkstations(int count)
        {
            var desk = FurnitureCatalog.All.First(item => item.Id == FurnitureCatalog.StarterDeskId);
            var chair = FurnitureCatalog.All.First(item => item.Id == FurnitureCatalog.ChairId);
            var spots = new[] { (1, 1), (5, 1), (9, 1), (1, 8), (5, 8), (9, 8) };
            var built = 0;

            foreach (var (a, b) in spots.Take(count))
            {
                if (!Hub.Layout.CanPlace(desk, a, b, 0) || !Hub.Layout.CanPlace(chair, a + 1, b + 2, 0))
                {
                    continue;
                }

                Hub.Layout.TryPlace(desk, a, b, 0);
                Hub.Layout.TryPlace(chair, a + 1, b + 2, 0);
                _furniture[desk.Id] = CountOf(desk) + 1;
                _furniture[chair.Id] = CountOf(chair) + 1;
                built++;
            }

            return built;
        }

        public FurnitureItem TryDestroy(System.Func<FurnitureItem, bool> match, System.Random random)
        {
            var candidates = Placed
                .SelectMany(room => room.Layout.Items.Where(placed => match(placed.Item)).Select(placed => (Room: room, Placed: placed)))
                .ToList();

            if (candidates.Count == 0)
            {
                return null;
            }

            var (room, placed) = candidates[random.Next(candidates.Count)];
            room.Layout.Remove(placed);
            _furniture[placed.Item.Id] = System.Math.Max(0, CountOf(placed.Item) - 1);
            return placed.Item;
        }

        public void GrantItem(FurnitureItem item)
        {
            _furniture[item.Id] = CountOf(item) + 1;
        }

        public void GrantStock(int count)
        {
            foreach (var item in FurnitureCatalog.All)
            {
                _furniture[item.Id] = CountOf(item) + count;
            }

            foreach (var item in WallCatalog.All)
            {
                _wallItems[item.Id] = CountOf(item) + count;
            }

            foreach (var finish in RoomFinishCatalog.Wallpapers.Concat(RoomFinishCatalog.Floors))
            {
                _finishes.Add(finish);
            }

            foreach (var room in RoomCatalog.All)
            {
                for (var i = 0; i < count; i++)
                {
                    CreateInstance(room);
                }
            }
        }

        private RoomInstance CreateInstance(RoomItem room)
        {
            var instance = new RoomInstance(_nextRoomId++, room, this);
            _rooms.Add(instance);

            foreach (var (item, wall, cell) in WallCatalog.DefaultsFor(room))
            {
                if (instance.Layout.TryPlace(item, wall, cell) != null)
                {
                    _wallItems[item.Id] = CountOf(item) + 1;
                }
            }

            return instance;
        }

        private static bool IsConnected(List<(int A, int B)> cells)
        {
            if (cells.Count == 0)
            {
                return true;
            }

            var remaining = new HashSet<(int A, int B)>(cells);
            var queue = new Queue<(int A, int B)>();
            queue.Enqueue((0, 0));

            if (!remaining.Remove((0, 0)))
            {
                return false;
            }

            while (queue.Count > 0)
            {
                var (a, b) = queue.Dequeue();

                foreach (var side in RoomSides.All)
                {
                    var (stepA, stepB) = RoomSides.Step(side);
                    var next = (a + stepA, b + stepB);

                    if (remaining.Remove(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            return remaining.Count == 0;
        }
    }
}
