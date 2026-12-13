using PocketCompany.Core;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.Audio
{
    public sealed class GameAudio : MonoBehaviour
    {
        private const string Folder = "Audio/";
        private const float MusicVolume = 0.35f;
        private const float ClickVolume = 0.6f;
        private const float PaymentVolume = 0.45f;
        private const float VictoryVolume = 0.9f;
        private const float CoinVolume = 0.35f;

        private AudioSource _music;
        private AudioSource _effects;
        private AudioClip _click;
        private AudioClip _payment;
        private AudioClip _victory;
        private AudioClip _broken;
        private AudioClip _levelUp;
        private readonly System.Collections.Generic.Dictionary<string, AudioClip> _extra = new();

        private const float MusicFadePerSecond = 0.8f;

        public bool MusicMuted { get; set; }

        public bool IsNight { get; set; }

        private const float NightVolume = 0.4f;

        private AudioSource _night;
        private Wallet _wallet;

        private void Awake()
        {
            EnsureListener();

            _click = LoadEffect("ui_click");
            _payment = LoadEffect("payment");
            _victory = LoadEffect("victory");
            _broken = LoadEffect("broken");
            _levelUp = LoadEffect("level_up");

            _effects = gameObject.AddComponent<AudioSource>();
            _effects.playOnAwake = false;

            _music = gameObject.AddComponent<AudioSource>();
            _music.clip = Resources.Load<AudioClip>(Folder + "music_office");
            _music.loop = true;
            _music.volume = MusicVolume * GameSettings.MusicVolume;
            _music.playOnAwake = false;

            if (_music.clip != null)
            {
                _music.Play();
            }

            _night = gameObject.AddComponent<AudioSource>();
            _night.clip = Resources.Load<AudioClip>(Folder + "music_night");
            _night.loop = true;
            _night.volume = 0f;
            _night.playOnAwake = false;

            if (_night.clip != null)
            {
                _night.Play();
            }
        }

        private void Update()
        {
            var target = MusicMuted || IsNight ? 0f : MusicVolume * GameSettings.MusicVolume;
            var nightTarget = MusicMuted || !IsNight ? 0f : NightVolume * GameSettings.MusicVolume;
            var step = MusicFadePerSecond * Time.unscaledDeltaTime;

            _music.volume = MusicMuted && Time.timeSinceLevelLoad < 1f
                ? 0f
                : Mathf.MoveTowards(_music.volume, target, step);
            _night.volume = Mathf.MoveTowards(_night.volume, nightTarget, step);
        }

        public void PlayExtra(string name, float volume)
        {
            if (!_extra.TryGetValue(name, out var clip))
            {
                clip = LoadEffect(name);
                _extra[name] = clip;
            }

            Play(clip, volume);
        }

        private void OnDestroy()
        {
            if (_wallet != null)
            {
                _wallet.Spent -= OnSpent;
            }
        }

        public void Bind(Wallet wallet)
        {
            if (_wallet == wallet)
            {
                return;
            }

            if (_wallet != null)
            {
                _wallet.Spent -= OnSpent;
            }

            _wallet = wallet;
            _wallet.Spent += OnSpent;
        }

        public void PlayClick()
        {
            Play(_click, ClickVolume);
        }

        public void PlayPayment()
        {
            Play(_payment, PaymentVolume);
        }

        public void PlayVictory()
        {
            PlayJingle(_victory);
        }

        public void PlayLevelUp()
        {
            PlayJingle(_levelUp);
        }

        public void PlayBroken()
        {
            PlayJingle(_broken);
        }

        public void PlayCoin()
        {
            Play(_payment, CoinVolume);
        }

        private void OnSpent(CurrencyType currency, long amount)
        {
            PlayPayment();
        }

        private void PlayJingle(AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }

            Debug.Log($"[Audio] Jingle {clip.name}: state={clip.loadState}, effects={GameSettings.EffectsVolume}");
            Play(clip, VictoryVolume);
        }

        private void Play(AudioClip clip, float volume)
        {
            if (clip != null && GameSettings.EffectsVolume > 0f)
            {
                _effects.PlayOneShot(clip, volume * GameSettings.EffectsVolume);
            }
        }

        private static AudioClip LoadEffect(string name)
        {
            var clip = Resources.Load<AudioClip>(Folder + name);

            if (clip == null)
            {
                Debug.LogWarning($"Sound not found: Resources/{Folder}{name}");
                return null;
            }

            clip.LoadAudioData();
            return clip;
        }

        private static void EnsureListener()
        {
            if (FindAnyObjectByType<AudioListener>() != null)
            {
                return;
            }

            var listener = Camera.main != null ? Camera.main.gameObject : new GameObject("Audio Listener");
            listener.AddComponent<AudioListener>();
        }
    }
}
