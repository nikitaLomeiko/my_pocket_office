using System.Collections.Generic;
using UnityEngine;

namespace PocketCompany.UI
{
    public static class AvatarLibrary
    {
        private const string ResourcesFolder = "Avatars/";
        private const string PosesFolder = "Poses/";
        private const int PoseFrameCount = 14;
        private const int PortraitSize = 44;
        private const int PortraitLeft = 10;
        private const float BreathSpeed = 2.4f;
        private const float BreathStretch = 0.025f;
        private const float SwaySpeed = 0.9f;
        private const float SwayShift = 0.012f;

        private static readonly Dictionary<string, Sprite> Cache = new();
        private static readonly Dictionary<string, Texture2D> PoseCache = new();

        public static void Draw(Rect rect, string avatarName, bool flipped = false)
        {
            var sprite = Get(avatarName);

            if (sprite == null)
            {
                return;
            }

            var texture = sprite.texture;
            var source = sprite.textureRect;
            var uv = new Rect(
                source.x / texture.width,
                source.y / texture.height,
                source.width / texture.width,
                source.height / texture.height);

            DrawUv(rect, texture, uv, flipped);
        }

        public static void DrawPortrait(Rect rect, string avatarName)
        {
            var sprite = Get(avatarName);

            if (sprite == null)
            {
                return;
            }

            var texture = sprite.texture;
            var source = sprite.rect;
            var uv = new Rect(
                (source.x + PortraitLeft) / texture.width,
                (source.y + source.height - PortraitSize) / texture.height,
                PortraitSize / (float)texture.width,
                PortraitSize / (float)texture.height);

            DrawUv(rect, texture, uv, false);
        }

        public static void DrawBreathing(Rect rect, string avatarName, string seed, bool flipped = false)
        {
            Draw(Breathe(rect, seed), avatarName, flipped);
        }

        public static void DrawPose(Rect rect, string avatarName, int frame, bool flipped)
        {
            var sheet = GetPoses(avatarName);

            if (sheet == null)
            {
                Draw(rect, avatarName, flipped);
                return;
            }

            var width = 1f / PoseFrameCount;
            DrawUv(rect, sheet, new Rect(frame * width, 0f, width, 1f), flipped);
        }

        public static void DrawPoseBreathing(Rect rect, string avatarName, int frame, string seed, bool flipped)
        {
            DrawPose(Breathe(rect, seed), avatarName, frame, flipped);
        }

        public static void Preload(IEnumerable<string> avatarNames)
        {
            foreach (var avatarName in avatarNames)
            {
                Get(avatarName);
            }
        }

        public static float PhaseOf(string seed)
        {
            var hash = 17;

            foreach (var symbol in seed)
            {
                hash = hash * 31 + symbol;
            }

            return (hash & 0xFFFF) / 65535f * Mathf.PI * 2f;
        }

        private static Rect Breathe(Rect rect, string seed)
        {
            var time = Time.unscaledTime + PhaseOf(seed);
            var breath = Mathf.Sin(time * BreathSpeed);
            var height = rect.height * (1f + breath * BreathStretch);
            var width = rect.width * (1f - breath * BreathStretch * 0.5f);
            var sway = Mathf.Sin(time * SwaySpeed) * rect.width * SwayShift;

            return new Rect(rect.center.x - width / 2f + sway, rect.yMax - height, width, height);
        }

        private static void DrawUv(Rect rect, Texture texture, Rect uv, bool flipped)
        {
            if (flipped)
            {
                uv = new Rect(uv.xMax, uv.y, -uv.width, uv.height);
            }

            GUI.DrawTextureWithTexCoords(rect, texture, uv);
        }

        private static Sprite Get(string avatarName)
        {
            if (!Cache.TryGetValue(avatarName, out var sprite))
            {
                sprite = Resources.Load<Sprite>(ResourcesFolder + avatarName);
                Cache[avatarName] = sprite;
            }

            return sprite;
        }

        private static Texture2D GetPoses(string avatarName)
        {
            if (!PoseCache.TryGetValue(avatarName, out var sheet))
            {
                sheet = Resources.Load<Texture2D>(PosesFolder + avatarName);

                if (sheet != null)
                {
                    sheet.filterMode = FilterMode.Point;
                }

                PoseCache[avatarName] = sheet;
            }

            return sheet;
        }
    }
}
