using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public readonly struct OfficeProjection
    {
        private const int WallThickness = 8;
        public const int FullWallHeight = 128;
        public const int CutawayWallHeight = 16;
        private const int ImageMargin = 2;
        private const float SourceScale = 2f;

        private static readonly Quaternion IsoRotation = Quaternion.Euler(0f, 0f, 45f);

        public OfficeProjection(Rect imageRect, Texture2D roomTexture, int roomSize, int wallHeight)
        {
            ImageRect = imageRect;
            RoomSize = roomSize;
            PixelScale = imageRect.width / (roomTexture.width / SourceScale);
            Origin = FloorOrigin(roomSize, wallHeight);
        }

        public static Vector2 FloorOrigin(int roomSize, int wallHeight)
        {
            return new Vector2(
                roomSize * PlacedFurniture.TileUnits + WallThickness + ImageMargin,
                wallHeight + WallThickness + ImageMargin);
        }

        public static Vector2 Project(float a, float b)
        {
            return new Vector2(a - b, (a + b) / 2f);
        }

        public static Vector2 Unproject(Vector2 source)
        {
            return new Vector2(source.y + source.x / 2f, source.y - source.x / 2f);
        }

        public Rect ImageRect { get; }

        public int RoomSize { get; }

        public float PixelScale { get; }

        private Vector2 Origin { get; }

        public Vector2 WorldToScreen(float a, float b)
        {
            var source = Origin + Project(a, b);
            return ImageRect.position + source * PixelScale;
        }

        public Vector2 ScreenToWorld(Vector2 screen)
        {
            return Unproject((screen - ImageRect.position) / PixelScale - Origin);
        }

        public (WallSide Wall, float Offset) ScreenToWall(Vector2 screen)
        {
            var relative = (screen - ImageRect.position) / PixelScale - Origin;
            return relative.x >= 0f ? (WallSide.Back, relative.x) : (WallSide.Left, -relative.x);
        }

        public Vector2 WallPointToScreen(WallSide wall, float offset)
        {
            return wall == WallSide.Back ? WorldToScreen(offset, 0f) : WorldToScreen(0f, offset);
        }

        public void DrawWallPatch(WallSide wall, float startUnits, float lengthUnits, float heightUnits, Color color)
        {
            var previousMatrix = GUI.matrix;
            var previousColor = GUI.color;
            var origin = WorldToScreen(0f, 0f);
            var direction = wall == WallSide.Back ? 1f : -1f;
            var shear = Matrix4x4.identity;

            shear.m00 = direction * PixelScale;
            shear.m10 = PixelScale / 2f;
            shear.m11 = PixelScale;

            GUI.matrix = previousMatrix * Matrix4x4.Translate(new Vector3(origin.x, origin.y, 0f)) * shear;
            GUI.color = color;
            GUI.DrawTexture(new Rect(startUnits, -heightUnits, lengthUnits, heightUnits), Texture2D.whiteTexture);
            GUI.color = previousColor;
            GUI.matrix = previousMatrix;
        }

        public Vector2Int ScreenToCell(Vector2 screen)
        {
            var world = ScreenToWorld(screen) / PlacedFurniture.CellUnits;
            return new Vector2Int(Mathf.FloorToInt(world.x), Mathf.FloorToInt(world.y));
        }

        public void DrawFloorPatch(float cellA, float cellB, float cellsA, float cellsB, Color color)
        {
            var units = PlacedFurniture.CellUnits;
            var previousMatrix = GUI.matrix;
            var previousColor = GUI.color;
            var origin = WorldToScreen(0f, 0f);
            var scale = new Vector3(Mathf.Sqrt(2f) * PixelScale, Mathf.Sqrt(2f) / 2f * PixelScale, 1f);

            GUI.matrix = previousMatrix
                * Matrix4x4.Translate(new Vector3(origin.x, origin.y, 0f))
                * Matrix4x4.Scale(scale)
                * Matrix4x4.Rotate(IsoRotation);
            GUI.color = color;
            GUI.DrawTexture(new Rect(cellA * units, cellB * units, cellsA * units, cellsB * units), Texture2D.whiteTexture);
            GUI.color = previousColor;
            GUI.matrix = previousMatrix;
        }
    }
}
