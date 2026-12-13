using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using PocketCompany.Core;
using UnityEngine;

namespace PocketCompany.UI
{
    public static class Loc
    {
        private const string TablePath = "Localization/ru";
        private const int MaxCache = 4000;

        private static readonly Dictionary<string, string> Exact = new();
        private static readonly Dictionary<string, string> ExactUpper = new();
        private static readonly List<(Regex Pattern, string Template)> Patterns = new();
        private static readonly List<(Regex Pattern, string Template)> WeakPatterns = new();
        private static readonly Dictionary<string, string> Cache = new();
        private static bool _loaded;

        public static GameLanguage Language => GameSettings.Language;

        public static bool IsRussian => Language == GameLanguage.Russian;

        public static void SetLanguage(GameLanguage language)
        {
            GameSettings.Language = language;
            Cache.Clear();
        }

        public static string T(string text)
        {
            if (string.IsNullOrEmpty(text) || !IsRussian)
            {
                return text;
            }

            EnsureLoaded();

            if (Cache.TryGetValue(text, out var cached))
            {
                return cached;
            }

            var result = Translate(text, 0);

            if (Cache.Count > MaxCache)
            {
                Cache.Clear();
            }

            Cache[text] = result;
            return result;
        }

        public static string Upper(string text)
        {
            return T(text).ToUpper(IsRussian ? CultureInfo.GetCultureInfo("ru-RU") : CultureInfo.InvariantCulture);
        }

        private static string Translate(string text, int depth)
        {
            if (Exact.TryGetValue(text, out var exact))
            {
                return exact;
            }

            if (depth > 6)
            {
                return text;
            }

            var trimmed = text.Trim();

            if (trimmed.Length != text.Length && trimmed.Length > 0)
            {
                var inner = Translate(trimmed, depth + 1);
                return inner == trimmed ? text : text.Replace(trimmed, inner);
            }

            var upper = text.ToUpperInvariant() == text && text.Any(char.IsLetter);

            if (upper && ExactUpper.TryGetValue(text, out var shouted))
            {
                return shouted;
            }

            if (TryPatterns(Patterns, text, depth, out var patterned))
            {
                return patterned;
            }

            if (text.Contains('\n'))
            {
                return string.Join("\n", text.Split('\n').Select(line => Translate(line, depth + 1)));
            }

            if (TryPatterns(WeakPatterns, text, depth, out var strict, true))
            {
                return strict;
            }

            var sentences = Regex.Split(text, @"(?<=[.!?])\s+");

            if (sentences.Length > 1)
            {
                return TranslateSentences(sentences, depth);
            }

            if (text.Length > 1 && text.EndsWith("."))
            {
                var bare = text.Substring(0, text.Length - 1);
                var translated = Translate(bare, depth + 1);

                if (translated != bare)
                {
                    return translated.EndsWith(".") ? translated : translated + ".";
                }
            }

            if (TryPatterns(WeakPatterns, text, depth, out var weak))
            {
                return weak;
            }

            var colored = Regex.Match(text, @"^(.+) \(([^()]+)\)$");

            if (colored.Success)
            {
                return $"{Translate(colored.Groups[1].Value, depth + 1)} ({Translate(colored.Groups[2].Value, depth + 1)})";
            }

            return text;
        }

        private static string TranslateSentences(string[] sentences, int depth)
        {
            var parts = new List<string>();
            var index = 0;

            while (index < sentences.Length)
            {
                var taken = 1;

                for (var end = sentences.Length; end > index + 1; end--)
                {
                    if (Exact.ContainsKey(string.Join(" ", sentences.Skip(index).Take(end - index))))
                    {
                        taken = end - index;
                        break;
                    }
                }

                parts.Add(Translate(string.Join(" ", sentences.Skip(index).Take(taken)), depth + 1));
                index += taken;
            }

            return string.Join(" ", parts);
        }

        private static bool TryPatterns(List<(Regex Pattern, string Template)> patterns, string text, int depth, out string result, bool strict = false)
        {
            foreach (var (pattern, template) in patterns)
            {
                var match = pattern.Match(text);

                if (!match.Success)
                {
                    continue;
                }

                var groups = match.Groups.Cast<Group>().Skip(1).Select(group => group.Value).ToArray();
                var translated = groups.Select(group => Translate(group, depth + 1)).ToArray();

                if (strict && groups.Where((group, i) => group.Length > 0 && translated[i] == group).Any())
                {
                    continue;
                }

                var args = translated.Cast<object>().ToArray();
                result = string.Format(CultureInfo.InvariantCulture, template, args);
                return true;
            }

            result = null;
            return false;
        }

        private static void EnsureLoaded()
        {
            if (_loaded)
            {
                return;
            }

            _loaded = true;
            var asset = Resources.Load<TextAsset>(TablePath);

            if (asset == null)
            {
                Debug.LogWarning($"Translation table not found: Resources/{TablePath}");
                return;
            }

            foreach (var raw in asset.text.Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                var tab = line.IndexOf('\t');

                if (line.Length == 0 || line.StartsWith("#") || tab <= 0)
                {
                    continue;
                }

                var key = Unescape(line.Substring(0, tab));
                var value = Unescape(line.Substring(tab + 1));

                if (key.Contains("{0}"))
                {
                    var pattern = BuildPattern(key);
                    (LiteralLength(pattern) <= 3 ? WeakPatterns : Patterns).Add((pattern, value));
                }
                else
                {
                    Exact[key] = value;
                    ExactUpper[key.ToUpperInvariant()] = value.ToUpper(CultureInfo.GetCultureInfo("ru-RU"));
                }
            }

            Patterns.Sort((a, b) => LiteralLength(b.Pattern) - LiteralLength(a.Pattern));
        }

        private static Regex BuildPattern(string key)
        {
            var builder = new StringBuilder("^");
            var parts = Regex.Split(key, @"(\{\d+\})");

            for (var i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                var last = i == parts.Length - 1 || (i == parts.Length - 2 && parts[i + 1].Length == 0);

                if (Regex.IsMatch(part, @"^\{\d+\}$"))
                {
                    builder.Append(last ? "(.*?)" : "(.+?)");
                }
                else
                {
                    builder.Append(Regex.Escape(part));
                }
            }

            builder.Append('$');
            return new Regex(builder.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant);
        }

        private static int LiteralLength(Regex pattern)
        {
            return pattern.ToString().Replace("(.+?)", string.Empty).Replace("(.*?)", string.Empty).Replace("^", string.Empty).Replace("$", string.Empty).Length;
        }

        private static string Unescape(string value)
        {
            return value.Replace("\\n", "\n").Replace("\\t", "\t");
        }
    }
}
