using System;
using UnityEngine;

namespace PocketCompany.UI.Ads
{
    public static class AdService
    {
        public const float SimulatedSeconds = 5f;

        private static Action _onReward;

        public static bool IsShowing { get; private set; }

        public static float StartedAt { get; private set; }

        public static int Creative { get; private set; }

        public static void ShowRewarded(Action onReward)
        {
            if (IsShowing)
            {
                return;
            }

            _onReward = onReward;
            IsShowing = true;
            StartedAt = Time.unscaledTime;
            Creative = UnityEngine.Random.Range(0, int.MaxValue);
        }

        public static void Complete()
        {
            var reward = _onReward;
            _onReward = null;
            IsShowing = false;
            reward?.Invoke();
        }
    }
}
