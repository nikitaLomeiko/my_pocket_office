using System;
using PocketCompany.Business;
using PocketCompany.Business.Save;
using PocketCompany.Core.Calendar;
using PocketCompany.Economy;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PocketCompany.Core
{
    public sealed class GameLoop : MonoBehaviour
    {
        [SerializeField] private int _dayStartHour = 6;
        [SerializeField] private int _nightStartHour = 22;
        [SerializeField] private int _workStartHour = 9;
        [SerializeField] private int _workEndHour = 18;
        [SerializeField] private double _startHour = 8.0;
        [SerializeField] private int _randomSeed = 42;

        private const float AutosaveSeconds = 10f;
        private const float RealTimeSlack = 0.02f;

        private readonly System.Diagnostics.Stopwatch _realClock = System.Diagnostics.Stopwatch.StartNew();
        private double _lastRealSeconds;

        private GameClock _clock;
        private float _autosaveTimer;
        private bool _resetting;
        private Company _company;

        public GameClock Clock => _clock;

        public Company Company => _company;

        private void OnEnable()
        {
            if (_clock != null)
            {
                return;
            }

            var save = SaveStorage.Read();

            _clock = new GameClock(_dayStartHour, _nightStartHour, save?.totalHours ?? Math.Max(_startHour, _workStartHour));
            _company = new Company(new WorkSchedule(_workStartHour, _workEndHour), save != null ? Environment.TickCount : _randomSeed);

            if (save != null)
            {
                _company.Restore(save.company);
            }
            else
            {
                _company.BeginOnboarding();
            }

            GrantEditorGold();
            _company.SyncTime(_clock.Day, _clock.Hour);
            _clock.HourChanged += hour =>
            {
                _company.SyncTime(_clock.Day, hour);
                _company.OnHourChanged(hour);
                SaveNow();
            };
            _clock.DayStarted += _company.OnDayStarted;
        }

        private void GrantEditorGold()
        {
#if UNITY_EDITOR
            const string key = "editor_gold_grant_1";

            if (PlayerPrefs.GetInt(key, 0) == 1)
            {
                return;
            }

            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
            _company.Wallet.Add(CurrencyType.GoldCoins, 1000);
#endif
        }

        private float RealDelta()
        {
            var now = _realClock.Elapsed.TotalSeconds;
            var real = (float)(now - _lastRealSeconds);
            _lastRealSeconds = now;
            return Mathf.Min(Time.deltaTime, real + RealTimeSlack);
        }

        private void Update()
        {
            var delta = RealDelta();
            var multiplier = _company.TimeMultiplier;
            var paused = _clock.IsPaused
                || UI.Ads.AdService.IsShowing
                || _company.IsBankrupt
                || _company.Onboarding < OnboardingStage.Tutorial
                || (_company.Onboarding == OnboardingStage.Tutorial && _company.Stats.OrdersAccepted == 0);

            if (!paused)
            {
                _clock.Tick(delta * multiplier);
            }

            if (!paused)
            {
                _company.ConsumeTime(delta * multiplier / GameClock.RealSecondsPerGameHour);
            }

            if (!paused && _company.Onboarding >= OnboardingStage.Tutorial)
            {
                _company.TickMarket(delta);
            }

            _company.SetHourFraction(_clock.Minute / (float)GameClock.MinutesPerHour);
            _autosaveTimer += Time.unscaledDeltaTime;

            if (_autosaveTimer >= AutosaveSeconds)
            {
                SaveNow();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                SaveNow();
            }
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }

        public void SaveNow()
        {
            if (_company == null || _resetting)
            {
                return;
            }

            _autosaveTimer = 0f;
            SaveStorage.Write(new GameSave { totalHours = _clock.TotalHours, company = _company.ToSave() });
        }

        public void StartNewGame()
        {
            _resetting = true;
            SaveStorage.Delete();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void TogglePause()
        {
            _clock.SetPaused(!_clock.IsPaused);
        }

        public void TestSkipToNight()
        {
            var hours = (_nightStartHour - _clock.Hour + GameClock.HoursPerDay) % GameClock.HoursPerDay;
            _clock.SkipHours(hours == 0 ? GameClock.HoursPerDay : hours);
        }

        public bool SkipClosedTimeForAd()
        {
            var hours = _company.HoursUntilOpen();

            if (_company.IsOfficeOpen || hours <= 0 || !_company.RewardAd(Business.AdPlacement.SkipNight))
            {
                return false;
            }

            _clock.SkipHours(hours);
            return true;
        }

        public bool TrySkipClosedTime()
        {
            if (_company.IsOfficeOpen)
            {
                return false;
            }

            var hours = _company.HoursUntilOpen();

            if (hours <= 0 || !_company.Wallet.TrySpend(CurrencyType.GoldCoins, _company.SkipCost(hours)))
            {
                return false;
            }

            _clock.SkipHours(hours);
            return true;
        }
    }
}
