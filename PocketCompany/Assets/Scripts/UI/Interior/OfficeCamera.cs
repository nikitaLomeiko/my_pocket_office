using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed class OfficeCamera
    {
        private const float MinZoomFactor = 0.35f;
        private const float MaxZoomFactor = 3f;
        private const float FollowSharpness = 8f;
        private const float FollowEpsilon = 0.5f;

        private Vector2? _target;
        private Rect _bounds;
        private float _fitZoom;

        public Vector2 Center { get; private set; }

        public float Zoom { get; private set; }

        public Rect Viewport { get; private set; }

        public bool IsReady => Zoom > 0f;

        public Vector2 Shake { get; set; }

        public void Frame(Rect viewport, float fitZoom, Rect bounds, Vector2 initialCenter)
        {
            Viewport = viewport;
            _bounds = bounds;
            _fitZoom = fitZoom;

            if (!IsReady)
            {
                Zoom = fitZoom;
                Center = initialCenter;
            }

            Zoom = Mathf.Clamp(Zoom, _fitZoom * MinZoomFactor, _fitZoom * MaxZoomFactor);
            Clamp();
        }

        public void Tick(float deltaTime)
        {
            if (_target == null)
            {
                return;
            }

            var target = _target.Value;
            Center = Vector2.Lerp(Center, target, 1f - Mathf.Exp(-FollowSharpness * deltaTime));

            if ((Center - target).sqrMagnitude < FollowEpsilon * FollowEpsilon)
            {
                Center = target;
                _target = null;
            }

            Clamp();
        }

        public Vector2 ToScreen(Vector2 source)
        {
            return Viewport.center + (source - Center) * Zoom + Shake;
        }

        public Vector2 ToSource(Vector2 screen)
        {
            return (screen - Shake - Viewport.center) / Zoom + Center;
        }

        public void Pan(Vector2 screenDelta)
        {
            _target = null;
            Center -= screenDelta / Zoom;
            Clamp();
        }

        public void ZoomAt(Vector2 screen, float factor)
        {
            var anchor = ToSource(screen);
            Zoom = Mathf.Clamp(Zoom * factor, _fitZoom * MinZoomFactor, _fitZoom * MaxZoomFactor);
            Center = anchor - (screen - Viewport.center) / Zoom;
            Clamp();
        }

        public void FocusOn(Vector2 source)
        {
            _target = source;
        }

        private void Clamp()
        {
            Center = new Vector2(
                Mathf.Clamp(Center.x, _bounds.xMin, _bounds.xMax),
                Mathf.Clamp(Center.y, _bounds.yMin, _bounds.yMax));
        }
    }
}
