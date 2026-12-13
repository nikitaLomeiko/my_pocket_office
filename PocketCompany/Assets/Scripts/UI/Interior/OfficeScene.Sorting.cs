using System.Collections.Generic;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed partial class OfficeScene
    {
        private const float WalkerHalfCells = 0.2f;
        private const float WalkerScreenHalfWidth = 0.7f;
        private const float SeparationEpsilon = 0.001f;
        private const float FurnitureOverhangCells = 0.5f;

        private readonly struct DepthBox
        {
            public DepthBox(float minA, float maxA, float minB, float maxB, PlacedFurniture furniture, StaffWalker walker)
            {
                MinA = minA;
                MaxA = maxA;
                MinB = minB;
                MaxB = maxB;
                Furniture = furniture;
                Walker = walker;
            }

            public float MinA { get; }

            public float MaxA { get; }

            public float MinB { get; }

            public float MaxB { get; }

            public PlacedFurniture Furniture { get; }

            public StaffWalker Walker { get; }

            public float Center => (MinA + MaxA + MinB + MaxB) / 2f;

            public float ScreenLeft => Walker != null ? (MinA + MaxA - MinB - MaxB) / 2f - WalkerScreenHalfWidth : MinA - MaxB;

            public float ScreenRight => Walker != null ? (MinA + MaxA - MinB - MaxB) / 2f + WalkerScreenHalfWidth : MaxA - MinB;
        }

        private List<DepthBox> SortForDrawing(IEnumerable<PlacedFurniture> furniture, StaffWalker[] walkers)
        {
            var boxes = new List<DepthBox>();

            foreach (var placed in furniture)
            {
                var cell = CurrentCell(placed);
                boxes.Add(new DepthBox(cell.x, cell.x + placed.CellsA, cell.y, cell.y + placed.CellsB, placed, null));
            }

            foreach (var walker in walkers)
            {
                var cells = walker.Position / PlacedFurniture.CellUnits;
                boxes.Add(new DepthBox(
                    cells.x - WalkerHalfCells,
                    cells.x + WalkerHalfCells,
                    cells.y - WalkerHalfCells,
                    cells.y + WalkerHalfCells,
                    null,
                    walker));
            }

            var count = boxes.Count;
            var blockers = new int[count];
            var behind = new List<int>[count];

            for (var i = 0; i < count; i++)
            {
                behind[i] = new List<int>();
            }

            for (var i = 0; i < count; i++)
            {
                for (var j = i + 1; j < count; j++)
                {
                    var order = Compare(boxes[i], boxes[j]);

                    if (order < 0)
                    {
                        behind[i].Add(j);
                        blockers[j]++;
                    }
                    else if (order > 0)
                    {
                        behind[j].Add(i);
                        blockers[i]++;
                    }
                }
            }

            var result = new List<DepthBox>(count);
            var done = new bool[count];

            for (var step = 0; step < count; step++)
            {
                var pick = -1;

                for (var i = 0; i < count; i++)
                {
                    if (!done[i] && blockers[i] == 0 && (pick < 0 || boxes[i].Center < boxes[pick].Center))
                    {
                        pick = i;
                    }
                }

                if (pick < 0)
                {
                    for (var i = 0; i < count; i++)
                    {
                        if (!done[i] && (pick < 0 || boxes[i].Center < boxes[pick].Center))
                        {
                            pick = i;
                        }
                    }
                }

                done[pick] = true;
                result.Add(boxes[pick]);

                foreach (var next in behind[pick])
                {
                    blockers[next]--;
                }
            }

            return result;
        }

        private static int Compare(DepthBox first, DepthBox second)
        {
            var margin = first.Walker == null && second.Walker == null ? -FurnitureOverhangCells : SeparationEpsilon;

            if (first.ScreenRight <= second.ScreenLeft + margin || second.ScreenRight <= first.ScreenLeft + margin)
            {
                return 0;
            }

            var alongA = Separation(first.MaxA, first.MinA, second.MaxA, second.MinA);
            var alongB = Separation(first.MaxB, first.MinB, second.MaxB, second.MinB);

            if (alongA != 0 && alongB != 0 && alongA != alongB)
            {
                var firstNear = alongA < 0 ? first.MaxA + first.MinB : first.MinA + first.MaxB;
                var secondNear = alongA < 0 ? second.MinA + second.MaxB : second.MaxA + second.MinB;

                if (Mathf.Abs(firstNear - secondNear) > SeparationEpsilon)
                {
                    return firstNear < secondNear ? -1 : 1;
                }
            }

            if (alongA != 0)
            {
                return alongA;
            }

            if (alongB != 0)
            {
                return alongB;
            }

            if (first.Walker != null && second.Walker != null)
            {
                return 0;
            }

            return first.Center.CompareTo(second.Center);
        }

        private static int Separation(float firstMax, float firstMin, float secondMax, float secondMin)
        {
            if (firstMax <= secondMin + SeparationEpsilon)
            {
                return -1;
            }

            if (secondMax <= firstMin + SeparationEpsilon)
            {
                return 1;
            }

            return 0;
        }
    }
}
