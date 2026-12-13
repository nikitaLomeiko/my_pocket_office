using PocketCompany.UI;
using UnityEngine;

namespace PocketCompany.World
{
    public sealed class OfficeRoom3D : MonoBehaviour
    {
        private const string FloorTexturePath = "World/floor_wood";
        private const string WallTexturePath = "World/wall_panel";
        private const float RoomSize = 6f;
        private const float WallHeight = 2.5f;
        private const float CameraDistance = 20f;
        private const float RoomHalfWidth = 4.6f;
        private const float MinHalfHeight = 4f;
        private static readonly Vector3 CameraTarget = new(0f, 0.8f, 0f);
        private static readonly Quaternion CameraRotation = Quaternion.Euler(35f, 45f, 0f);

        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
            BuildRoom();
            ConfigureCamera();
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                _camera = Camera.main;

                if (_camera == null)
                {
                    return;
                }
            }

            var layout = HudLayout.Calculate();
            var screenHeight = Screen.height;
            var worldRect = layout.World;
            var aspect = worldRect.width / worldRect.height;

            var screenWidth = (float)Screen.width;

            _camera.rect = new Rect(
                worldRect.x / screenWidth,
                (screenHeight - worldRect.yMax) / screenHeight,
                worldRect.width / screenWidth,
                worldRect.height / screenHeight);
            _camera.orthographicSize = Mathf.Max(MinHalfHeight, RoomHalfWidth / aspect);
        }

        private void ConfigureCamera()
        {
            if (_camera == null)
            {
                return;
            }

            _camera.orthographic = true;
            _camera.transform.rotation = CameraRotation;
            _camera.transform.position = CameraTarget - _camera.transform.forward * CameraDistance;

            CreateBackgroundCamera(_camera);
        }

        private static void CreateBackgroundCamera(Camera worldCamera)
        {
            var backgroundObject = new GameObject("Background Camera");
            var background = backgroundObject.AddComponent<Camera>();
            background.clearFlags = CameraClearFlags.SolidColor;
            background.backgroundColor = worldCamera.backgroundColor;
            background.cullingMask = 0;
            background.depth = worldCamera.depth - 1f;
            background.rect = new Rect(0f, 0f, 1f, 1f);
        }

        private void BuildRoom()
        {
            var half = RoomSize / 2f;
            var origin = new Vector3(-half, 0f, -half);

            var floorMaterial = CreateMaterial(FloorTexturePath);
            var wallMaterial = CreateMaterial(WallTexturePath);

            CreateSurface(
                "Floor",
                origin,
                new Vector3(RoomSize, 0f, 0f),
                new Vector3(0f, 0f, RoomSize),
                Vector3.up,
                new Vector2(RoomSize, RoomSize),
                floorMaterial);

            CreateSurface(
                "Wall Left",
                origin,
                new Vector3(0f, 0f, RoomSize),
                new Vector3(0f, WallHeight, 0f),
                Vector3.right,
                new Vector2(RoomSize, WallHeight),
                wallMaterial);

            CreateSurface(
                "Wall Back",
                origin,
                new Vector3(RoomSize, 0f, 0f),
                new Vector3(0f, WallHeight, 0f),
                Vector3.forward,
                new Vector2(RoomSize, WallHeight),
                wallMaterial);
        }

        private void CreateSurface(
            string surfaceName,
            Vector3 origin,
            Vector3 uAxis,
            Vector3 vAxis,
            Vector3 facing,
            Vector2 tiling,
            Material material)
        {
            var surface = new GameObject(surfaceName);
            surface.transform.SetParent(transform, false);

            var filter = surface.AddComponent<MeshFilter>();
            filter.sharedMesh = CreateQuad(origin, uAxis, vAxis, facing, tiling);

            var renderer = surface.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
        }

        private static Mesh CreateQuad(Vector3 origin, Vector3 uAxis, Vector3 vAxis, Vector3 facing, Vector2 tiling)
        {
            var normal = Vector3.Cross(uAxis, vAxis).normalized;

            if (Vector3.Dot(normal, facing) < 0f)
            {
                normal = -normal;
            }

            var mesh = new Mesh { name = "RoomQuad" };
            mesh.vertices = new[]
            {
                origin,
                origin + uAxis,
                origin + uAxis + vAxis,
                origin + vAxis
            };
            mesh.normals = new[] { normal, normal, normal, normal };
            mesh.uv = new[]
            {
                Vector2.zero,
                new Vector2(tiling.x, 0f),
                tiling,
                new Vector2(0f, tiling.y)
            };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Material CreateMaterial(string texturePath)
        {
            var material = new Material(Shader.Find("Standard"))
            {
                mainTexture = Resources.Load<Texture2D>(texturePath)
            };
            material.SetFloat("_Glossiness", 0f);
            material.SetFloat("_Metallic", 0f);
            return material;
        }
    }
}
