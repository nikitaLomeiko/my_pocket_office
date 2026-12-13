using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class ProfileTab : ITab
    {
        private const int AvatarChoices = 48;
        private const float RowUnits = 3f;
        private const float TileUnits = 6f;
        private const float SaveButtonUnits = 7f;

        private static List<string> _avatars;

        private string _nameDraft;
        private GUIStyle _fieldStyle;

        public string Title => "Profile";

        public string IconName => "tab_team";

        public void Reset()
        {
            _nameDraft = null;
        }

        public void Draw(UiContext context)
        {
            var style = context.Style;
            var owner = context.Company.Owner;

            GUILayout.Label(Loc.T("YOUR NAME"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.4f);
            GUILayout.BeginVertical(style.Card);
            DrawName(style, owner);
            GUILayout.EndVertical();
            GUILayout.Space(style.FontSize * 1.2f);

            GUILayout.Label(Loc.T("YOUR AVATAR"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.4f);
            GUILayout.BeginVertical(style.Card);
            DrawAvatars(context, owner);
            GUILayout.EndVertical();
        }

        private void DrawName(UiStyle style, PlayerProfile owner)
        {
            var rowHeight = style.FontSize * RowUnits;

            _nameDraft ??= owner.Name;
            _fieldStyle ??= new GUIStyle(GUI.skin.textField)
            {
                font = style.Label.font,
                fontSize = style.Label.fontSize,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(style.FontSize / 2, style.FontSize / 2, 0, 0)
            };

            GUILayout.BeginHorizontal();
            _nameDraft = GUILayout.TextField(_nameDraft, Company.MaxOwnerNameLength, _fieldStyle, GUILayout.Height(rowHeight));
            GUILayout.Space(style.FontSize * 0.5f);

            var trimmed = _nameDraft.Trim();
            GUI.enabled = trimmed.Length > 0 && trimmed != owner.Name;

            if (UiButton.Layout(Loc.T("SAVE"), style.Button, GUILayout.Width(style.FontSize * SaveButtonUnits), GUILayout.Height(rowHeight)))
            {
                owner.TryRenameOwner(_nameDraft);
                _nameDraft = owner.Name;
            }

            GUI.enabled = true;
            GUILayout.EndHorizontal();
            GUILayout.Label(Loc.T("Shown next to your avatar in the top bar."), style.SmallMutedLabel);
        }

        private static void DrawAvatars(UiContext context, PlayerProfile owner)
        {
            var style = context.Style;
            var avatars = Avatars();
            var gap = style.FontSize * 0.4f;
            var width = context.ContentWidth - style.Card.padding.horizontal;
            var tile = HudLayout.CrispSize(style.FontSize * TileUnits, 32);
            var columns = Mathf.Max(1, Mathf.FloorToInt((width + gap) / (tile + gap)));

            for (var start = 0; start < avatars.Count; start += columns)
            {
                GUILayout.BeginHorizontal();

                for (var i = start; i < Mathf.Min(start + columns, avatars.Count); i++)
                {
                    var rect = GUILayoutUtility.GetRect(tile, tile, GUILayout.Width(tile), GUILayout.Height(tile));
                    var selected = avatars[i] == owner.AvatarName;

                    if (UiButton.Draw(rect, GUIContent.none, selected ? style.FilterSelectedButton : style.FilterButton))
                    {
                        owner.ChangeAvatar(avatars[i]);
                    }

                    var inset = style.PixelScale * 2f;
                    AvatarLibrary.DrawPortrait(UiWidgets.Snap(new Rect(rect.x + inset, rect.y + inset, rect.width - inset * 2f, rect.height - inset * 2f)), avatars[i]);
                    GUILayout.Space(gap);
                }

                GUILayout.EndHorizontal();
                GUILayout.Space(gap);
            }
        }

        private static List<string> Avatars()
        {
            if (_avatars != null)
            {
                return _avatars;
            }

            _avatars = new List<string> { PlayerProfile.Placeholder().AvatarName };
            _avatars.AddRange(CandidatePool.Create()
                .Select(employee => employee.AvatarName)
                .Distinct()
                .Where(name => !_avatars.Contains(name))
                .Take(AvatarChoices - 1));
            return _avatars;
        }
    }
}
