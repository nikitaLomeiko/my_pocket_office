using System.Collections.Generic;
using PocketCompany.Audio;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI
{
    public sealed class IntroScreen
    {
        private const int ArtWidth = 320;
        private const int ArtHeight = 180;
        private static readonly float[] LoopSeconds = { 0.9f, 0f, 0f, 0.7f, 0.8f };
        private static readonly float[] HoldAt = { 0f, 1.6f, 1.3f, 0f, 0f };
        private const float FadeSeconds = 0.35f;
        private const float TypeDelay = 0.4f;
        private const float CharsPerSecond = 38f;
        private const float AutoAdvanceSeconds = 3f;
        private const float CaptionWidthShare = 0.8f;
        private const float CardWidthUnits = 30f;

        private static readonly string[] Captions =
        {
            "Every day the same: someone else's office, someone else's rules and a boss who is never happy.",
            "One night you decided: enough working for someone else!",
            "You took the piggy bank you had been filling for years...",
            "...and counted every coin. Exactly $1,200 to start a dream.",
            "You rented an old garage. Time to build your own IT company!"
        };

        private const float TypeSoundSeconds = 0.06f;

        private readonly HashSet<string> _played = new();
        private GameAudio _audio;
        private float _lastType = -1f;
        private int _lastTick = -1;
        private int _slide;
        private float _slideStart = -1f;
        private int _nameStep;
        private string _ownerDraft;
        private string _companyDraft;
        private string _error;
        private GUIStyle _fieldStyle;
        private GUIStyle _captionStyle;

        public void Draw(UiContext context, GameAudio audio)
        {
            _audio = audio;

            var company = context.Company;

            if (company.Onboarding == OnboardingStage.Intro)
            {
                DrawCutscene(context);
            }
            else
            {
                DrawNames(context);
            }
        }

        private void DrawCutscene(UiContext context)
        {
            var style = context.Style;
            var now = Time.unscaledTime;

            if (_slideStart < 0f)
            {
                _slideStart = now;
            }

            var age = now - _slideStart;
            var caption = Loc.T(Captions[_slide]);
            var typed = Mathf.Clamp(Mathf.FloorToInt((age - TypeDelay) * CharsPerSecond), 0, caption.Length);
            var finished = typed >= caption.Length;

            if (Event.current.type == EventType.Repaint)
            {
                PlaySlideSounds(age, typed, finished);
            }
            var skip = UiWidgets.Snap(new Rect(Screen.width - style.FontSize * 11f, style.FontSize, style.FontSize * 10f, style.FontSize * 3f));

            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            DrawArt(style, _slide, age);
            DrawCaption(style, caption.Substring(0, typed), finished);

            var fade = 1f - Mathf.Clamp01(age / FadeSeconds);

            if (fade > 0f)
            {
                GUI.color = new Color(0f, 0f, 0f, fade);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }

            if (UiButton.Draw(skip, Loc.T("SKIP"), style.Button))
            {
                context.Company.FinishIntro();
                return;
            }

            var current = Event.current;

            if (current.type == EventType.MouseUp && !skip.Contains(current.mousePosition))
            {
                current.Use();

                if (!finished)
                {
                    _slideStart = now - TypeDelay - caption.Length / CharsPerSecond;
                }
                else
                {
                    NextSlide(context.Company, now);
                }

                return;
            }

            if (current.type == EventType.Repaint && finished && age > TypeDelay + caption.Length / CharsPerSecond + AutoAdvanceSeconds)
            {
                NextSlide(context.Company, now);
            }
        }

        private void PlaySlideSounds(float age, int typed, bool finished)
        {
            Once("whoosh", 0f, age, "intro_whoosh", 0.5f);

            if (!finished && typed > 0 && Time.unscaledTime - _lastType > TypeSoundSeconds)
            {
                _lastType = Time.unscaledTime;
                _audio?.PlayExtra("intro_type", 0.25f);
            }

            switch (_slide)
            {
                case 0:
                    var tick = Mathf.FloorToInt(age / LoopSeconds[0]);

                    if (tick != _lastTick)
                    {
                        _lastTick = tick;
                        _audio?.PlayExtra("intro_tick", 0.35f);
                    }

                    break;
                case 1:
                    Once("chime", HoldAt[1], age, "intro_chime", 0.6f);
                    break;
                case 2:
                    Once("smash", HoldAt[2], age, "intro_smash", 0.9f);
                    break;
                case 3:
                    Once("coins", 0.3f, age, "intro_coins", 0.7f);
                    break;
                case 4:
                    Once("keys", 0.5f, age, "intro_keys", 0.6f);
                    break;
            }
        }

        private void Once(string key, float at, float age, string sound, float volume)
        {
            if (age >= at && _played.Add($"{_slide}_{key}"))
            {
                _audio?.PlayExtra(sound, volume);
            }
        }

        private void NextSlide(Company company, float now)
        {
            if (_slide + 1 >= Captions.Length)
            {
                company.FinishIntro();
                return;
            }

            _slide++;
            _slideStart = now;
            _lastTick = -1;
        }

        private static void DrawArt(UiStyle style, int slide, float age)
        {
            var frame = HoldAt[slide] > 0f
                ? (age >= HoldAt[slide] ? 1 : 0)
                : Mathf.FloorToInt(age / LoopSeconds[slide]) % 2;
            var texture = style.Image($"Intro/intro_{slide}_{frame}");

            if (texture == null)
            {
                return;
            }

            var scale = Mathf.Ceil(Mathf.Max(Screen.width / (float)ArtWidth, Screen.height / (float)ArtHeight));
            var width = ArtWidth * scale;
            var height = ArtHeight * scale;
            var rect = new Rect(Mathf.Round(Screen.width / 2f - width / 2f), Mathf.Round(Screen.height / 2f - height / 2f), width, height);

            GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill);
        }

        private void DrawCaption(UiStyle style, string text, bool finished)
        {
            _captionStyle ??= new GUIStyle(style.BodyLabel) { wordWrap = true, alignment = TextAnchor.UpperLeft };

            var width = Mathf.Min(Screen.width * CaptionWidthShare, style.FontSize * 50f);
            var padding = style.FontSize * 0.9f;
            var height = Mathf.Max(_captionStyle.CalcHeight(new GUIContent(text + " "), width - padding * 2f), style.FontSize * 2f) + padding * 2f + style.FontSize * 1.4f;
            var box = UiWidgets.Snap(new Rect(Screen.width / 2f - width / 2f, Screen.height - height - style.FontSize * 1.5f, width, height));

            GUI.Box(box, GUIContent.none, style.Card);
            GUI.Label(new Rect(box.x + padding, box.y + padding, box.width - padding * 2f, box.height - padding * 2f), text, _captionStyle);

            if (finished && Mathf.Repeat(Time.unscaledTime, 1f) < 0.65f)
            {
                GUI.Label(new Rect(box.x, box.yMax - style.FontSize * 1.8f, box.width - padding, style.FontSize * 1.5f), Loc.T("Tap to continue"), RightAligned(style));
            }
        }

        private static GUIStyle RightAligned(UiStyle style)
        {
            return UiWidgets.Derive(style.SmallMutedLabel, "right", derived => derived.alignment = TextAnchor.MiddleRight);
        }

        private void DrawNames(UiContext context)
        {
            var style = context.Style;
            var company = context.Company;
            var unit = style.FontSize;

            _ownerDraft ??= Loc.IsRussian ? "Алекс Морган" : company.Owner.Name;
            _companyDraft ??= Loc.IsRussian ? "Карманная студия" : company.Owner.CompanyName;
            _fieldStyle ??= new GUIStyle(GUI.skin.textField) { font = style.Label.font, fontSize = style.Label.fontSize, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(unit / 2, unit / 2, 0, 0) };

            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = new Color(1f, 1f, 1f, 0.45f);
            DrawArt(style, Captions.Length - 1, 0f);
            GUI.color = Color.white;

            var width = Mathf.Min(unit * CardWidthUnits, Screen.width * 0.8f);
            var height = unit * 19f;
            var card = UiWidgets.Snap(new Rect(Screen.width / 2f - width / 2f, Screen.height / 2f - height / 2f, width, height));
            var inner = new Rect(card.x + unit, card.y + unit, card.width - unit * 2f, card.height - unit * 2f);
            var avatar = HudLayout.CrispSize(unit * 4.5f, 32);
            var title = _nameStep == 0 ? Loc.T("WHAT IS YOUR NAME, BOSS?") : Loc.T("NAME YOUR COMPANY");
            var hint = _nameStep == 0 ? Loc.T("This is how your team will call you.") : Loc.T("It will shine on the sign above the garage.");

            GUI.Box(card, GUIContent.none, style.Card);

            var face = UiWidgets.Snap(new Rect(inner.center.x - avatar / 2f, inner.y, avatar, avatar));
            GUI.Box(face, GUIContent.none, style.PhotoFrame);
            AvatarLibrary.DrawPortrait(face, company.Owner.AvatarName);

            var y = face.yMax + unit * 0.6f;
            GUI.Label(new Rect(inner.x, y, inner.width, unit * 2f), title, UiWidgets.Derive(style.CenteredLabel, "wrap", derived => derived.wordWrap = true));
            y += unit * 2.2f;
            GUI.Label(new Rect(inner.x, y, inner.width, unit * 1.6f), hint, style.SmallMutedCenteredLabel);
            y += unit * 2f;

            var field = new Rect(inner.x, y, inner.width, unit * 3f);
            GUI.SetNextControlName("OnboardingName");

            if (_nameStep == 0)
            {
                _ownerDraft = GUI.TextField(field, _ownerDraft, Company.MaxOwnerNameLength, _fieldStyle);
            }
            else
            {
                _companyDraft = GUI.TextField(field, _companyDraft, PlayerProfile.MaxCompanyNameLength, _fieldStyle);
            }

            y += unit * 3.6f;

            if (_error != null)
            {
                GUI.Label(new Rect(inner.x, y - unit * 0.5f, inner.width, unit * 1.4f), _error, style.WarningValueLabel);
            }

            var button = UiWidgets.Snap(new Rect(inner.center.x - unit * 6f, inner.yMax - unit * 3f, unit * 12f, unit * 3f));
            var submit = UiButton.Draw(button, _nameStep == 0 ? Loc.T("NEXT") : Loc.T("START"), style.SelectedButton)
                || (Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter));

            if (!submit)
            {
                return;
            }

            var draft = (_nameStep == 0 ? _ownerDraft : _companyDraft).Trim();

            if (draft.Length == 0)
            {
                _error = Loc.T("Please type a name.");
                return;
            }

            _error = null;

            if (_nameStep == 0)
            {
                _nameStep = 1;
                return;
            }

            company.TrySetNames(_ownerDraft, _companyDraft);
        }
    }
}
