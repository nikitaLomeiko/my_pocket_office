using UnityEngine;

namespace PocketCompany.Core
{
    public static class GameSettings
    {
        public const float VolumeStep = 0.1f;

        private const string MusicVolumeKey = "settings.musicVolume";
        private const string EffectsVolumeKey = "settings.effectsVolume";
        private const string PushNotificationsKey = "settings.pushNotifications";
        private const string AdsRemovedKey = "settings.adsRemoved";
        private const string LanguageKey = "settings.language";
        private const float DefaultVolume = 0.8f;

        public static GameLanguage Language
        {
            get => (GameLanguage)PlayerPrefs.GetInt(LanguageKey, Application.systemLanguage == SystemLanguage.Russian ? (int)GameLanguage.Russian : (int)GameLanguage.English);
            set
            {
                PlayerPrefs.SetInt(LanguageKey, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicVolumeKey, DefaultVolume);
            set => SaveFloat(MusicVolumeKey, Snap(value));
        }

        public static float EffectsVolume
        {
            get => PlayerPrefs.GetFloat(EffectsVolumeKey, DefaultVolume);
            set => SaveFloat(EffectsVolumeKey, Snap(value));
        }

        public static bool PushNotifications
        {
            get => PlayerPrefs.GetInt(PushNotificationsKey, 1) == 1;
            set => SaveInt(PushNotificationsKey, value ? 1 : 0);
        }

        public static bool AdsRemoved
        {
            get
            {
                var stored = PlayerPrefs.GetString(AdsRemovedKey, string.Empty);
                return stored.Length > 0 && Integrity.Verify(AdsRemovedKey + ":1", stored);
            }
            set
            {
                PlayerPrefs.SetString(AdsRemovedKey, value ? Integrity.Sign(AdsRemovedKey + ":1") : string.Empty);
                PlayerPrefs.Save();
            }
        }

        private const float VolumePrecision = 0.01f;

        private static float Snap(float value)
        {
            return Mathf.Clamp01(Mathf.Round(value / VolumePrecision) * VolumePrecision);
        }

        private static void SaveFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }

        private static void SaveInt(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }
    }
}
