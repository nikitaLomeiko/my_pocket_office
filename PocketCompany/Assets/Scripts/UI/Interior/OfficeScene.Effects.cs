using System.Collections.Generic;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed partial class OfficeScene
    {
        private const float GlyphMinSeconds = 1.1f;
        private const float GlyphMaxSeconds = 2.4f;
        private const float DustPerSecond = 2.2f;
        private const float ShakeSeconds = 0.45f;
        private const float ShakeUnits = 7f;
        private const float AlarmSeconds = 0.6f;
        private const float AlarmPeakAlpha = 0.28f;

        private static readonly string[] CodeGlyphs = { "</>", "{ }", "01", "#", ";", "++", "=>", "()", "[ ]", "&&" };
        private static readonly string[] DesignGlyphs = { "~", "*", "o", "<>", "+" };
        private static readonly string[] ManagerGlyphs = { "!", "?", "%", "$", "OK" };

        private static readonly Color[] Confetti =
        {
            new(1f, 0.85f, 0.3f, 1f),
            new(0.42f, 0.9f, 0.5f, 1f),
            new(0.37f, 0.82f, 0.96f, 1f),
            new(1f, 0.45f, 0.62f, 1f),
            new(0.75f, 0.55f, 1f, 1f)
        };

        private static readonly Color[] GoldBurst =
        {
            new(1f, 0.92f, 0.45f, 1f),
            new(1f, 0.78f, 0.2f, 1f),
            new(1f, 1f, 0.85f, 1f)
        };

        private static readonly Color SweatColor = new(0.55f, 0.85f, 1f, 0.9f);
        private static readonly Color DustColor = new(1f, 0.96f, 0.82f, 0.35f);
        private static readonly Color BoostSpark = new(1f, 0.9f, 0.35f, 1f);
        private static readonly Color HeroAura = new(1f, 0.84f, 0.3f, 0.9f);
        private static readonly Color AlarmColor = new(1f, 0.15f, 0.1f, 1f);
        private static readonly Color DoneText = new(0.55f, 1f, 0.6f, 1f);
        private static readonly Color LevelText = new(1f, 0.88f, 0.35f, 1f);

        private readonly FxParticles _fx = new();
        private readonly List<(StaffWalker Walker, Rect Sprite, float Alpha)> _fxAnchors = new();
        private readonly Dictionary<Employee, WorkItem> _lastWork = new();
        private readonly Dictionary<Employee, EmployeeLevel> _lastLevel = new();
        private readonly Dictionary<Employee, float> _nextGlyph = new();

        private float _shakeStart = float.NegativeInfinity;
        private float _dustBudget;
        private float _fxTime;

        private void ForgetEffects(Employee employee)
        {
            _lastWork.Remove(employee);
            _lastLevel.Remove(employee);
            _nextGlyph.Remove(employee);
        }

        public void Shake()
        {
            _shakeStart = Time.unscaledTime;
        }

        private void UpdateShake()
        {
            var progress = (Time.unscaledTime - _shakeStart) / ShakeSeconds;

            if (progress >= 1f || IsEditing)
            {
                _camera.Shake = Vector2.zero;
                return;
            }

            var power = ShakeUnits * (1f - progress) * (1f - progress);
            var time = Time.unscaledTime * 55f;
            _camera.Shake = new Vector2(Mathf.Sin(time), Mathf.Cos(time * 1.3f)) * power;
        }

        private void DrawEffects(UiStyle style, Company company)
        {
            if (IsEditing)
            {
                _fx.Clear();
                return;
            }

            if (Event.current.type == EventType.Repaint && _projection is { } projection)
            {
                var delta = Mathf.Min(Time.unscaledDeltaTime, MaxTickSeconds);
                var unit = projection.PixelScale / Mathf.Max(0.0001f, _camera.Zoom);

                _fxTime += delta;
                EmitStaffEffects(company, unit);
                EmitDust(projection, unit, delta);
                _fx.Tick(delta);
            }

            _fx.Draw(_camera.ToScreen, _camera.Zoom, style.ValueLabel);
            DrawAlarm();
        }

        private void EmitStaffEffects(Company company, float unit)
        {
            foreach (var (walker, sprite, alpha) in _fxAnchors)
            {
                var employee = walker.Employee;
                var head = _camera.ToSource(new Vector2(sprite.center.x, sprite.y + sprite.height * 0.3f));
                var desk = _camera.ToSource(new Vector2(sprite.center.x, sprite.y + sprite.height * 0.62f));

                CheckMilestones(employee, head, unit);

                if (alpha < 0.95f)
                {
                    continue;
                }

                if (employee.IsBusy && walker.IsSitting)
                {
                    EmitWorkGlyph(company, employee, desk, unit);
                }

                if (employee.FatigueRatio > 0.6f && employee.IsBusy && _fx.Chance(employee.FatigueRatio * 0.04f))
                {
                    var side = _fx.Chance(0.5f) ? -1f : 1f;
                    _fx.Emit(FxShape.Pixel, head + new Vector2(side * 9f * unit, -4f * unit), new Vector2(side * 10f * unit, -18f * unit), 2.2f * unit, SweatColor, 0.8f, 90f * unit);
                }

                if (employee.IsSuper && _fx.Chance(0.25f))
                {
                    var angle = _fx.Range(0f, Mathf.PI * 2f);
                    var offset = new Vector2(Mathf.Cos(angle) * 16f, Mathf.Sin(angle) * 8f + 14f) * unit;
                    _fx.Emit(FxShape.Spark, head + offset, new Vector2(0f, -22f * unit), 3.2f * unit, HeroAura, 0.9f);
                }

                if (company.IsBoosted && employee.IsBusy && _fx.Chance(0.18f))
                {
                    var offset = new Vector2(_fx.Range(-14f, 14f), _fx.Range(-4f, 26f)) * unit;
                    _fx.Emit(FxShape.Pixel, head + offset, new Vector2(_fx.Range(-6f, 6f), -40f) * unit, 1.8f * unit, BoostSpark, 0.5f);
                }
            }
        }

        private void EmitWorkGlyph(Company company, Employee employee, Vector2 desk, float unit)
        {
            if (!_nextGlyph.TryGetValue(employee, out var next))
            {
                next = _fxTime + _fx.Range(0f, GlyphMaxSeconds);
                _nextGlyph[employee] = next;
            }

            if (_fxTime < next)
            {
                return;
            }

            var speed = company.TimeMultiplier * Mathf.Max(0.5f, employee.Speed);
            _nextGlyph[employee] = _fxTime + _fx.Range(GlyphMinSeconds, GlyphMaxSeconds) / speed;

            var glyphs = employee.Specialty switch
            {
                Specialty.Designer => DesignGlyphs,
                Specialty.Manager => ManagerGlyphs,
                _ => CodeGlyphs
            };
            var text = glyphs[(int)_fx.Range(0f, glyphs.Length - 0.001f)];
            var color = UiPalette.SpecialtyColor(employee.Specialty);
            var start = desk + new Vector2(_fx.Range(-8f, 8f), 0f) * unit;
            var velocity = new Vector2(_fx.Range(-6f, 6f), -_fx.Range(16f, 24f)) * unit;

            _fx.Emit(FxShape.Glyph, start, velocity, 7.5f * unit, color, 1.8f, 0f, text, 0.3f);
        }

        private void CheckMilestones(Employee employee, Vector2 head, float unit)
        {
            var work = employee.CurrentWork;

            if (_lastWork.TryGetValue(employee, out var previous) && previous != null && previous != work && previous.IsFinished)
            {
                _fx.Burst(head, 22, 70f * unit, 2.6f * unit, Confetti, 1.3f, 110f * unit);
                _fx.Emit(FxShape.Ring, head + new Vector2(0f, 22f * unit), Vector2.zero, 20f * unit, DoneText, 0.6f);
                _fx.Emit(FxShape.Glyph, head, new Vector2(0f, -26f * unit), 9f * unit, DoneText, 1.6f, 0f, Loc.T("DONE!"), 0.5f);
            }

            _lastWork[employee] = work;

            if (_lastLevel.TryGetValue(employee, out var level) && employee.Level > level)
            {
                _fx.Burst(head, 30, 85f * unit, 3f * unit, GoldBurst, 1.6f, 70f * unit);
                _fx.Emit(FxShape.Ring, head + new Vector2(0f, 22f * unit), Vector2.zero, 26f * unit, LevelText, 0.9f);
                _fx.Emit(FxShape.Glyph, head + new Vector2(0f, -8f * unit), new Vector2(0f, -20f * unit), 10f * unit, LevelText, 2.2f, 0f, Loc.T("LEVEL UP!"), 0.4f);
            }

            _lastLevel[employee] = employee.Level;
        }

        private void EmitDust(OfficeProjection projection, float unit, float delta)
        {
            if (_darkness > 0.5f)
            {
                return;
            }

            _dustBudget += delta * DustPerSecond * projection.RoomSize / 4f;

            while (_dustBudget >= 1f)
            {
                _dustBudget -= 1f;

                var extent = projection.RoomSize * PlacedFurniture.TileUnits;
                var floor = projection.WorldToScreen(_fx.Range(0f, extent), _fx.Range(0f, extent));
                var start = _camera.ToSource(floor) + new Vector2(0f, -_fx.Range(0f, 70f) * unit);
                var velocity = new Vector2(_fx.Range(-4f, 4f), -_fx.Range(2f, 7f)) * unit;
                var color = DustColor;
                color.a *= 1f - _darkness;

                _fx.Emit(FxShape.Pixel, start, velocity, _fx.Range(1f, 2f) * unit, color, _fx.Range(3f, 6f));
            }
        }

        private void DrawAlarm()
        {
            var progress = (Time.unscaledTime - _shakeStart) / AlarmSeconds;

            if (progress >= 1f || Event.current.type != EventType.Repaint)
            {
                return;
            }

            var previousColor = GUI.color;
            GUI.color = new Color(AlarmColor.r, AlarmColor.g, AlarmColor.b, AlarmPeakAlpha * (1f - progress));
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = previousColor;
        }
    }
}
