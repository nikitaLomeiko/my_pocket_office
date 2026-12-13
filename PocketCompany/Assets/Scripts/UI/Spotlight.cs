using System.Collections.Generic;
using UnityEngine;

namespace PocketCompany.UI
{
    public static class Spotlight
    {
        private const int FreshFrames = 3;

        private static readonly Dictionary<string, (Rect Rect, int Frame)> Rects = new();

        public static void Mark(string id, Rect rect)
        {
            if (Event.current == null || Event.current.type != EventType.Repaint)
            {
                return;
            }

            var min = GUIUtility.GUIToScreenPoint(rect.min);
            var max = GUIUtility.GUIToScreenPoint(rect.max);
            Rects[id] = (Rect.MinMaxRect(min.x, min.y, max.x, max.y), Time.frameCount);
        }

        public static bool TryGet(string id, out Rect rect)
        {
            foreach (var option in id.Split('|'))
            {
                if (Rects.TryGetValue(option, out var mark) && Time.frameCount - mark.Frame <= FreshFrames)
                {
                    rect = mark.Rect;
                    return true;
                }
            }

            rect = default;
            return false;
        }

        public static void Forget(string id)
        {
            Rects.Remove(id);
        }
    }
}
