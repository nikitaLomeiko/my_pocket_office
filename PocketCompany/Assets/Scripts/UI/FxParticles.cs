using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketCompany.UI
{
    public enum FxShape
    {
        Pixel,
        Spark,
        Glyph,
        Ring
    }

    public sealed class FxParticles
    {
        private const int MaxParticles = 600;

        private readonly List<Particle> _particles = new();
        private readonly System.Random _random = new();

        public int Count => _particles.Count;

        public float Range(float min, float max)
        {
            return min + (float)_random.NextDouble() * (max - min);
        }

        public bool Chance(float probability)
        {
            return _random.NextDouble() < probability;
        }

        public void Emit(FxShape shape, Vector2 position, Vector2 velocity, float size, Color color, float life, float gravity = 0f, string text = null, float drag = 0f)
        {
            if (_particles.Count >= MaxParticles)
            {
                _particles.RemoveAt(0);
            }

            _particles.Add(new Particle
            {
                Shape = shape,
                Position = position,
                Velocity = velocity,
                Size = size,
                Color = color,
                Life = life,
                MaxLife = life,
                Gravity = gravity,
                Drag = drag,
                Text = text,
                Spin = Range(0f, Mathf.PI * 2f)
            });
        }

        public void Burst(Vector2 origin, int count, float speed, float size, Color[] palette, float life, float gravity)
        {
            for (var i = 0; i < count; i++)
            {
                var angle = Range(0f, Mathf.PI * 2f);
                var power = Range(0.35f, 1f) * speed;
                var velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * power + Vector2.down * speed * 0.35f;
                var color = palette[_random.Next(palette.Length)];
                var shape = Chance(0.25f) ? FxShape.Spark : FxShape.Pixel;
                Emit(shape, origin, velocity, size * Range(0.7f, 1.3f), color, life * Range(0.7f, 1.2f), gravity, null, 1.2f);
            }
        }

        public void Tick(float delta)
        {
            for (var i = _particles.Count - 1; i >= 0; i--)
            {
                var particle = _particles[i];
                particle.Life -= delta;

                if (particle.Life <= 0f)
                {
                    _particles.RemoveAt(i);
                    continue;
                }

                particle.Velocity += Vector2.up * particle.Gravity * delta;
                particle.Velocity *= Mathf.Max(0f, 1f - particle.Drag * delta);
                particle.Position += particle.Velocity * delta;
                particle.Spin += delta * 6f;
                _particles[i] = particle;
            }
        }

        public void Clear()
        {
            _particles.Clear();
        }

        public void Draw(Func<Vector2, Vector2> toScreen, float scale, GUIStyle textStyle)
        {
            if (Event.current.type != EventType.Repaint || _particles.Count == 0)
            {
                return;
            }

            var previousColor = GUI.color;

            foreach (var particle in _particles)
            {
                var ratio = particle.Life / particle.MaxLife;
                var fade = Mathf.Clamp01(ratio * 3f) * Mathf.Clamp01((1f - ratio) * 12f + 0.2f);
                var center = toScreen(particle.Position);
                var size = Mathf.Max(1f, particle.Size * scale);
                var color = particle.Color;
                color.a *= fade;
                GUI.color = color;

                switch (particle.Shape)
                {
                    case FxShape.Pixel:
                        var flip = Mathf.Abs(Mathf.Cos(particle.Spin));
                        var width = Mathf.Max(1f, Mathf.Round(size * (0.35f + flip * 0.65f)));
                        GUI.DrawTexture(new Rect(Mathf.Round(center.x - width / 2f), Mathf.Round(center.y - size / 2f), width, Mathf.Round(size)), Texture2D.whiteTexture);
                        break;
                    case FxShape.Spark:
                        DrawSpark(center, size * (0.6f + 0.4f * Mathf.Abs(Mathf.Sin(particle.Spin))));
                        break;
                    case FxShape.Ring:
                        DrawRing(center, size * (1.6f - ratio), Mathf.Max(1f, Mathf.Round(size * 0.12f)));
                        break;
                    default:
                        DrawGlyph(center, size, particle.Text, color, textStyle);
                        break;
                }
            }

            GUI.color = previousColor;
        }

        private static void DrawSpark(Vector2 center, float size)
        {
            var thin = Mathf.Max(1f, Mathf.Round(size * 0.22f));
            var length = Mathf.Round(size);
            GUI.DrawTexture(new Rect(Mathf.Round(center.x - length / 2f), Mathf.Round(center.y - thin / 2f), length, thin), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(Mathf.Round(center.x - thin / 2f), Mathf.Round(center.y - length / 2f), thin, length), Texture2D.whiteTexture);
        }

        private static void DrawRing(Vector2 center, float radius, float thickness)
        {
            const int Segments = 20;

            for (var i = 0; i < Segments; i++)
            {
                var angle = i / (float)Segments * Mathf.PI * 2f;
                var point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.5f) * radius;
                GUI.DrawTexture(new Rect(Mathf.Round(point.x - thickness), Mathf.Round(point.y - thickness), thickness * 2f, thickness * 2f), Texture2D.whiteTexture);
            }
        }

        private static readonly Color GlyphShadow = new(0.1f, 0.06f, 0.14f, 1f);

        private static void DrawGlyph(Vector2 center, float size, string text, Color color, GUIStyle style)
        {
            if (string.IsNullOrEmpty(text) || style == null)
            {
                return;
            }

            var previousSize = style.fontSize;
            var previousTextColor = style.normal.textColor;
            var previousAlignment = style.alignment;
            var content = new GUIContent(text);

            style.fontSize = Mathf.Max(8, Mathf.RoundToInt(size));
            style.alignment = TextAnchor.MiddleCenter;

            var measured = style.CalcSize(content);
            var rect = new Rect(Mathf.Round(center.x - measured.x / 2f), Mathf.Round(center.y - measured.y / 2f), measured.x, measured.y);
            var offset = Mathf.Max(1f, Mathf.Round(size * 0.08f));
            var tint = GUI.color;

            GUI.color = new Color(1f, 1f, 1f, tint.a);
            style.normal.textColor = GlyphShadow;
            GUI.Label(new Rect(rect.x + offset, rect.y + offset, rect.width, rect.height), content, style);
            style.normal.textColor = new Color(color.r, color.g, color.b, 1f);
            GUI.Label(rect, content, style);
            GUI.color = tint;

            style.fontSize = previousSize;
            style.normal.textColor = previousTextColor;
            style.alignment = previousAlignment;
        }

        private struct Particle
        {
            public FxShape Shape;
            public Vector2 Position;
            public Vector2 Velocity;
            public float Size;
            public Color Color;
            public float Life;
            public float MaxLife;
            public float Gravity;
            public float Drag;
            public float Spin;
            public string Text;
        }
    }
}
