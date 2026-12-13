using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Interior
{
    public sealed partial class OfficeScene
    {
        private const float WalkerUnits = 60f;
        private const float WalkerFootRatio = 0.94f;
        private const float WalkFramesPerSecond = 7f;
        private const float StepLiftUnits = 1.5f;
        private const float ShadowCells = 0.7f;
        private const float MaxTickSeconds = 0.1f;
        private const float FrontSeatLiftUnits = 2f;
        private const float BackSeatLiftUnits = 13f;
        private const float BackrestShiftUnits = 2f;
        private const float TypingFramesPerSecond = 5f;
        private const float TypingRhythm = 0.6f;
        private const float TypingShare = -0.2f;

        private const int FrontIdleFrame = 0;
        private const int FrontWalkFrame = 1;
        private const int BackIdleFrame = 5;
        private const int BackWalkFrame = 6;
        private const int FrontSitFrame = 10;
        private const int BackSitFrame = 12;
        private const int WalkFrameCount = 4;

        private const float LeaveStaggerSeconds = 1.2f;
        private const float ArriveStaggerSeconds = 0.9f;
        private const float LightsFadeSeconds = 1.5f;
        private const float LightsOffAlpha = 0.62f;

        private static readonly Color ShadowColor = new(0f, 0f, 0f, 0.22f);
        private static readonly Color NightColor = new(0.02f, 0.03f, 0.09f, 1f);

        private float _darkness;

        private readonly Dictionary<Employee, StaffWalker> _walkers = new();
        private readonly System.Random _staffRandom = new();

        private void UpdateStaff(Company company)
        {
            var delta = Mathf.Min(Time.unscaledDeltaTime, MaxTickSeconds) * company.TimeMultiplier;
            var ticking = Event.current.type == EventType.Repaint;

            company.UpdateSeats();

            foreach (var gone in _walkers.Keys.Where(employee => !company.Employees.Contains(employee)).ToArray())
            {
                _walkers.Remove(gone);
                ForgetEffects(gone);
            }

            var rooms = company.Office.Placed.ToList();
            var byRoom = _walkers.Values.Where(walker => walker.Current != null).GroupBy(walker => walker.Current).ToDictionary(group => group.Key, group => (IReadOnlyList<StaffWalker>)group.ToList());

            foreach (var employee in company.Employees)
            {
                if (!_walkers.TryGetValue(employee, out var walker) || !walker.Matches(employee))
                {
                    walker = new StaffWalker(employee, _staffRandom);
                    _walkers[employee] = walker;

                    if (!company.IsOfficeOpen || employee.IsAway)
                    {
                        walker.SendHome();
                    }
                }

                if (ticking)
                {
                    if (walker.Current != null && byRoom.TryGetValue(walker.Current, out var roommates))
                    {
                        walker.SetRoommates(roommates);
                    }

                    walker.SetRooms(rooms);

                    walker.Tick(delta, _staffRandom);
                }
            }

            UpdatePresence(company);

            if (ticking)
            {
                var dark = !company.IsOfficeOpen && _walkers.Values.All(walker => walker.IsGone);
                _darkness = Mathf.MoveTowards(_darkness, dark ? 1f : 0f, delta / LightsFadeSeconds);
            }
        }

        private void UpdatePresence(Company company)
        {
            var open = company.IsOfficeOpen;
            var order = 0;

            foreach (var walker in _walkers.Values.OrderBy(walker => walker.Employee.Name))
            {
                var present = open && !walker.Employee.IsAway;

                if (!present && !walker.IsAway)
                {
                    walker.Leave(open ? 0f : order++ * LeaveStaggerSeconds);
                }
                else if (present && walker.IsAway)
                {
                    walker.Arrive(order++ * ArriveStaggerSeconds, _staffRandom);
                }
            }
        }

        private void DrawLights()
        {
            if (_darkness <= 0f || IsEditing)
            {
                return;
            }

            var previousColor = GUI.color;
            GUI.color = new Color(NightColor.r, NightColor.g, NightColor.b, LightsOffAlpha * _darkness);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = previousColor;
        }

        private StaffWalker[] WalkersIn(RoomInstance instance)
        {
            return _walkers.Values
                .Where(walker => walker.Current == instance && walker.IsVisible)
                .OrderBy(walker => walker.Depth)
                .ToArray();
        }

        private void DrawWalker(UiStyle style, StaffWalker walker, OfficeProjection projection, float alpha, bool interactive)
        {
            var cells = walker.Position / PlacedFurniture.CellUnits;
            var half = ShadowCells / 2f;
            var shadow = ShadowColor;

            shadow.a *= alpha;
            projection.DrawFloorPatch(cells.x - half, cells.y - half, ShadowCells, ShadowCells, shadow);
            DrawSelectionRing(walker, projection);

            var foot = projection.WorldToScreen(walker.Position.x, walker.Position.y);
            var size = WalkerUnits * projection.PixelScale;
            var employee = walker.Employee;
            var previousColor = GUI.color;

            GUI.color = new Color(1f, 1f, 1f, alpha);

            if (walker.IsSitting || walker.IsLounging)
            {
                var seatLift = (walker.FacesFront ? FrontSeatLiftUnits : BackSeatLiftUnits) * projection.PixelScale;
                var frame = (walker.FacesFront ? FrontSitFrame : BackSitFrame) + (walker.IsLounging ? 0 : TypingFrame(employee.Name));
                var seatFoot = walker.FacesFront ? foot : foot + BackrestShift(walker.FacesLeft) * projection.PixelScale;
                var sprite = FeetRect(seatFoot, size, seatLift);
                AvatarLibrary.DrawPoseBreathing(sprite, employee.AvatarName, frame, employee.Name, walker.FacesLeft);
                RememberStaff(walker, sprite, size, alpha, interactive);

                if (walker.IsSitting && !walker.FacesFront)
                {
                    DrawBackrest(style, walker, projection);
                }
            }
            else if (walker.IsWalking)
            {
                var step = Mathf.FloorToInt(walker.WalkTime * WalkFramesPerSecond) % WalkFrameCount;
                var lift = step % 2 == 0 ? StepLiftUnits * projection.PixelScale : 0f;
                var frame = (walker.FacesFront ? FrontWalkFrame : BackWalkFrame) + step;
                var sprite = FeetRect(foot, size, lift);
                AvatarLibrary.DrawPose(sprite, employee.AvatarName, frame, walker.FacesLeft);
                RememberStaff(walker, sprite, size, alpha, interactive);
            }
            else
            {
                var frame = walker.FacesFront ? FrontIdleFrame : BackIdleFrame;
                var sprite = FeetRect(foot, size, 0f);
                AvatarLibrary.DrawPoseBreathing(sprite, employee.AvatarName, frame, employee.Name, walker.FacesLeft);
                RememberStaff(walker, sprite, size, alpha, interactive);
            }

            GUI.color = previousColor;
        }

        private static void DrawBackrest(UiStyle style, StaffWalker walker, OfficeProjection projection)
        {
            var seat = walker.Seat;
            var texture = style.Image(FurnitureSprites.BackrestTextureName(seat.Item, walker.SeatFacing));

            if (texture == null)
            {
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            GUI.DrawTexture(
                SpriteRect(projection, texture, seat.Item, walker.SeatFacing, new Vector2Int(seat.CellA, seat.CellB)),
                texture,
                ScaleMode.StretchToFill);
        }

        private static Vector2 BackrestShift(bool facesLeft)
        {
            return new Vector2(facesLeft ? BackrestShiftUnits : -BackrestShiftUnits, BackrestShiftUnits / 2f);
        }

        private static Rect FeetRect(Vector2 foot, float size, float lift)
        {
            return new Rect(foot.x - size / 2f, foot.y - size * WalkerFootRatio - lift, size, size);
        }

        private static int TypingFrame(string seed)
        {
            var time = Time.unscaledTime + AvatarLibrary.PhaseOf(seed);

            if (Mathf.Sin(time * TypingRhythm) < TypingShare)
            {
                return 0;
            }

            return Mathf.FloorToInt(time * TypingFramesPerSecond) % 2;
        }
    }
}
