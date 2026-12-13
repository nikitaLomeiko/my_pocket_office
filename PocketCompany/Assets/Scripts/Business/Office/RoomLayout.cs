using System;
using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business
{
    public sealed class RoomLayout
    {
        private readonly List<PlacedFurniture> _items = new();
        private readonly List<PlacedWallItem> _wallItems = new();

        public static int Revision { get; private set; }

        public static void Touch()
        {
            Revision++;
        }

        public RoomLayout(RoomItem room)
        {
            Touch();
            Room = room;
        }

        public RoomItem Room { get; }

        public int CellCount => Room.Size * PlacedFurniture.CellsPerTile;

        public IReadOnlyList<PlacedFurniture> Items => _items;

        public IReadOnlyList<PlacedWallItem> WallItems => _wallItems;

        public bool CanPlace(FurnitureItem item, int cellA, int cellB, int facing, PlacedFurniture ignore = null)
        {
            var cellsA = PlacedFurniture.CellsAlongA(item, facing);
            var cellsB = PlacedFurniture.CellsAlongB(item, facing);

            if (cellA < 0 || cellB < 0 || cellA + cellsA > CellCount || cellB + cellsB > CellCount)
            {
                return false;
            }

            return _items.All(other => other == ignore || !Overlaps(other, cellA, cellB, cellsA, cellsB));
        }

        public PlacedFurniture TryPlace(FurnitureItem item, int cellA, int cellB, int facing)
        {
            if (!CanPlace(item, cellA, cellB, facing))
            {
                return null;
            }

            var placed = new PlacedFurniture(item, cellA, cellB, facing);
            _items.Add(placed);
            Touch();
            return placed;
        }

        public PlacedFurniture TryPlaceAnywhere(FurnitureItem item)
        {
            var center = (CellCount - 1) / 2f;
            var spots = Enumerable.Range(0, CellCount * CellCount)
                .Select(index => (A: index % CellCount, B: index / CellCount))
                .OrderBy(spot => Math.Abs(spot.A - center) + Math.Abs(spot.B - center))
                .ThenBy(spot => spot.B)
                .ThenBy(spot => spot.A);

            foreach (var (a, b) in spots)
            {
                for (var facing = 0; facing < 2; facing++)
                {
                    var placed = TryPlace(item, a, b, facing);

                    if (placed != null)
                    {
                        return placed;
                    }
                }
            }

            return null;
        }

        public bool TryMove(PlacedFurniture placed, int cellA, int cellB)
        {
            if (!_items.Contains(placed) || !CanPlace(placed.Item, cellA, cellB, placed.Facing, placed))
            {
                return false;
            }

            placed.MoveTo(cellA, cellB);
            Touch();
            return true;
        }

        public bool TryRotate(PlacedFurniture placed)
        {
            if (!_items.Contains(placed))
            {
                return false;
            }

            for (var step = 1; step < PlacedFurniture.FacingCount; step++)
            {
                var facing = (placed.Facing + step) % PlacedFurniture.FacingCount;

                if (CanPlace(placed.Item, placed.CellA, placed.CellB, facing, placed))
                {
                    placed.SetFacing(facing);
                    Touch();
                    return true;
                }
            }

            return false;
        }

        public bool Remove(PlacedFurniture placed)
        {
            Touch();
            return _items.Remove(placed);
        }

        public void Clear()
        {
            _items.Clear();
            _wallItems.Clear();
            Touch();
        }

        public int CountOf(FurnitureItem item)
        {
            return _items.Count(placed => placed.Item == item);
        }

        public IEnumerable<(PlacedFurniture Desk, PlacedFurniture Chair)> Workstations()
        {
            var freeChairs = _items.Where(placed => placed.Item.IsSeat).ToList();

            foreach (var desk in _items.Where(placed => placed.Item.IsDesk))
            {
                var chair = freeChairs.FirstOrDefault(candidate => Touches(desk, candidate));

                if (chair == null)
                {
                    continue;
                }

                freeChairs.Remove(chair);
                yield return (desk, chair);
            }
        }

        public bool CanPlace(WallItem item, WallSide wall, int cell, PlacedWallItem ignore = null)
        {
            if (cell < 0 || cell + item.LengthCells > CellCount)
            {
                return false;
            }

            return _wallItems.All(other =>
                other == ignore
                || other.Wall != wall
                || cell >= other.Cell + other.Item.LengthCells
                || other.Cell >= cell + item.LengthCells);
        }

        public PlacedWallItem TryPlace(WallItem item, WallSide wall, int cell)
        {
            if (!CanPlace(item, wall, cell))
            {
                return null;
            }

            var placed = new PlacedWallItem(item, wall, cell);
            _wallItems.Add(placed);
            return placed;
        }

        public PlacedWallItem TryPlaceAnywhere(WallItem item)
        {
            var center = (CellCount - item.LengthCells) / 2f;
            var cells = Enumerable.Range(0, CellCount).OrderBy(cell => Math.Abs(cell - center)).ToArray();

            foreach (var wall in new[] { WallSide.Back, WallSide.Left })
            {
                foreach (var cell in cells)
                {
                    var placed = TryPlace(item, wall, cell);

                    if (placed != null)
                    {
                        return placed;
                    }
                }
            }

            return null;
        }

        public bool TryMove(PlacedWallItem placed, WallSide wall, int cell)
        {
            if (!_wallItems.Contains(placed) || !CanPlace(placed.Item, wall, cell, placed))
            {
                return false;
            }

            placed.MoveTo(wall, cell);
            return true;
        }

        public bool Remove(PlacedWallItem placed)
        {
            return _wallItems.Remove(placed);
        }

        public int CountOf(WallItem item)
        {
            return _wallItems.Count(placed => placed.Item == item);
        }

        private static bool Touches(PlacedFurniture first, PlacedFurniture second)
        {
            var overlapA = first.CellA < second.CellA + second.CellsA && second.CellA < first.CellA + first.CellsA;
            var overlapB = first.CellB < second.CellB + second.CellsB && second.CellB < first.CellB + first.CellsB;
            var touchA = first.CellA + first.CellsA == second.CellA || second.CellA + second.CellsA == first.CellA;
            var touchB = first.CellB + first.CellsB == second.CellB || second.CellB + second.CellsB == first.CellB;

            return (overlapA && touchB) || (overlapB && touchA);
        }

        private static bool Overlaps(PlacedFurniture other, int cellA, int cellB, int cellsA, int cellsB)
        {
            return cellA < other.CellA + other.CellsA
                && other.CellA < cellA + cellsA
                && cellB < other.CellB + other.CellsB
                && other.CellB < cellB + cellsB;
        }
    }
}
