using System;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Core;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class SettingsTab : ITab
    {
        private const string RemoveAdsPrice = "$2.99";
        private const float StepButtonUnits = 3.5f;
        private const float ToggleButtonUnits = 7f;
        private const float RowUnits = 3f;
        private const float MeterUnits = 2f;

        private bool _confirmReset;

        public string Title => Loc.T("Settings");

        public string IconName => "settings";

        public void Draw(UiContext context)
        {
            var style = context.Style;

            DrawSection(style, Loc.T("GAME"), () =>
            {
                GUILayout.Label(Loc.T("Progress saves by itself every few seconds and when you leave the game."), style.SmallMutedLabel);
                GUILayout.Label(Loc.T("Reset erases money, team, office, projects and everything else, and starts from day 1. Sound settings stay."), style.SmallMutedLabel);
                GUILayout.Space(style.FontSize * 0.5f);

                if (UiButton.Layout(_confirmReset ? Loc.T("TAP AGAIN TO ERASE EVERYTHING") : Loc.T("RESET ALL PROGRESS"), _confirmReset ? style.SelectedButton : style.Button, GUILayout.Height(style.FontSize * RowUnits)))
                {
                    if (_confirmReset)
                    {
                        context.GameLoop.StartNewGame();
                    }

                    _confirmReset = !_confirmReset;
                }
            });

            DrawSection(style, Loc.T("SOUND"), () =>
            {
                DrawVolume(style, Loc.T("Music"), GameSettings.MusicVolume, value => GameSettings.MusicVolume = value);
                GUILayout.Space(style.FontSize * 0.5f);
                DrawVolume(style, Loc.T("Effects"), GameSettings.EffectsVolume, value => GameSettings.EffectsVolume = value);
            });

            DrawSection(style, Loc.T("NOTIFICATIONS"), () =>
            {
                DrawToggle(
                    style,
                    Loc.T("Push notifications"),
                    Loc.T("Know when orders are done and your team needs you."),
                    GameSettings.PushNotifications,
                    value => GameSettings.PushNotifications = value);
            });

            DrawSection(style, Loc.T("NO ADS"), () => DrawRemoveAds(style));

            DrawSection(style, Loc.T("LANGUAGE"), () =>
            {
                GUILayout.BeginHorizontal();

                foreach (var (language, caption) in new[] { (GameLanguage.English, "ENGLISH"), (GameLanguage.Russian, "РУССКИЙ") })
                {
                    var selected = Loc.Language == language;

                    if (UiButton.Layout(caption, selected ? style.SelectedButton : style.Button, GUILayout.Height(style.FontSize * RowUnits)) && !selected)
                    {
                        Loc.SetLanguage(language);
                    }

                    GUILayout.Space(style.FontSize * 0.3f);
                }

                GUILayout.EndHorizontal();
            });
        }

        private static void DrawSection(UiStyle style, string title, Action drawBody)
        {
            GUILayout.Label(title, style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.4f);
            GUILayout.BeginVertical(style.Card);
            drawBody();
            GUILayout.EndVertical();
            GUILayout.Space(style.FontSize * 1.2f);
        }

        private static void DrawVolume(UiStyle style, string caption, float volume, Action<float> onChange)
        {
            var rowHeight = style.FontSize * RowUnits;
            var buttonWidth = style.FontSize * StepButtonUnits;
            var meterHeight = style.FontSize * MeterUnits;
            var gap = style.FontSize * 0.5f;

            GUILayout.BeginHorizontal(GUILayout.Height(rowHeight));
            GUILayout.Label(caption, style.Label, GUILayout.Width(style.FontSize * 8f), GUILayout.Height(rowHeight));

            GUI.enabled = volume > 0f;

            if (UiButton.Layout("-", style.Button, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
            {
                onChange(volume - GameSettings.VolumeStep);
            }

            GUI.enabled = true;
            GUILayout.Space(gap);

            GUILayout.BeginVertical(GUILayout.Height(rowHeight));
            GUILayout.Space((rowHeight - meterHeight) / 2f);
            var dragged = UiWidgets.DrawSlider(style, volume, meterHeight, UiPalette.FatigueColor(0f), volume <= 0f ? Loc.T("OFF") : $"{Mathf.RoundToInt(volume * 100f)}%");

            if (!Mathf.Approximately(dragged, volume))
            {
                onChange(dragged);
            }

            GUILayout.EndVertical();

            GUILayout.Space(gap);
            GUI.enabled = volume < 1f;

            if (UiButton.Layout("+", style.Button, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
            {
                onChange(volume + GameSettings.VolumeStep);
            }

            GUI.enabled = true;
            GUILayout.EndHorizontal();
        }

        private static void DrawToggle(UiStyle style, string caption, string hint, bool value, Action<bool> onChange)
        {
            var rowHeight = style.FontSize * RowUnits;

            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical();
            GUILayout.Label(caption, style.Label);
            GUILayout.Label(hint, style.SmallMutedLabel);
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();

            if (UiButton.Layout(
                    value ? Loc.T("ON") : Loc.T("OFF"),
                    value ? style.SelectedButton : style.Button,
                    GUILayout.Width(style.FontSize * ToggleButtonUnits),
                    GUILayout.Height(rowHeight)))
            {
                onChange(!value);
            }

            GUILayout.EndHorizontal();
        }

        private static void DrawRemoveAds(UiStyle style)
        {
            var rowHeight = style.FontSize * RowUnits;

            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical();
            GUILayout.Label(Loc.T("Remove ads"), style.Label);
            GUILayout.Label(
                GameSettings.AdsRemoved ? Loc.T("Thank you! Ads are turned off for good.") : Loc.T("One purchase turns off all ads forever."),
                style.SmallMutedLabel);
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();

            GUI.enabled = false;
            UiButton.Layout(
                GameSettings.AdsRemoved ? Loc.T("REMOVED") : RemoveAdsPrice,
                style.Button,
                GUILayout.Width(style.FontSize * ToggleButtonUnits),
                GUILayout.Height(rowHeight));
            GUI.enabled = true;

            GUILayout.EndHorizontal();

            if (!GameSettings.AdsRemoved)
            {
                GUILayout.Space(style.FontSize * 0.4f);
                GUILayout.Label(Loc.T("Payments are not connected yet."), style.SmallMutedLabel);
            }
        }
    }
}
