using System;
using System.IO;
using PocketCompany.Business.Save;
using UnityEngine;

namespace PocketCompany.Core
{
    public static class SaveStorage
    {
        public const int Version = 1;

        private const string FileName = "save.json";
        private const string BackupName = "save.bak";
        private const string RejectedName = "save.rejected";
        private const string SignedKey = "save.signed";
        private const char Separator = '\n';

        private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        private static string BackupPath => Path.Combine(Application.persistentDataPath, BackupName);

        public static bool Exists => File.Exists(FilePath);

        public static void Write(GameSave save)
        {
            try
            {
                save.version = Version;
                var json = JsonUtility.ToJson(save);
                var temp = FilePath + ".tmp";
                File.WriteAllText(temp, Integrity.Sign(json) + Separator + json);

                if (File.Exists(FilePath))
                {
                    File.Copy(FilePath, BackupPath, true);
                    File.Delete(FilePath);
                }

                File.Move(temp, FilePath);

                if (PlayerPrefs.GetInt(SignedKey, 0) != 1)
                {
                    PlayerPrefs.SetInt(SignedKey, 1);
                    PlayerPrefs.Save();
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not save the game: {exception.Message}");
            }
        }

        public static GameSave Read()
        {
            if (!Exists)
            {
                return null;
            }

            var save = ReadFile(FilePath);

            if (save != null)
            {
                return save;
            }

            Reject(FilePath);
            return File.Exists(BackupPath) ? ReadFile(BackupPath) : null;
        }

        public static void Delete()
        {
            if (Exists)
            {
                File.Delete(FilePath);
            }

            if (File.Exists(BackupPath))
            {
                File.Delete(BackupPath);
            }
        }

        private static GameSave ReadFile(string path)
        {
            try
            {
                var text = File.ReadAllText(path);
                var json = Unwrap(text);

                if (json == null)
                {
                    Debug.LogWarning("The save does not pass the integrity check and is ignored.");
                    return null;
                }

                var save = JsonUtility.FromJson<GameSave>(json);
                return save != null && save.version == Version && save.company != null ? save : null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not load the save: {exception.Message}");
                return null;
            }
        }

        private static string Unwrap(string text)
        {
            var split = text.IndexOf(Separator);

            if (text.StartsWith("{"))
            {
                return PlayerPrefs.GetInt(SignedKey, 0) == 1 ? null : text;
            }

            if (split <= 0)
            {
                return null;
            }

            var json = text.Substring(split + 1);
            return Integrity.Verify(json, text.Substring(0, split)) ? json : null;
        }

        private static void Reject(string path)
        {
            try
            {
                File.Copy(path, Path.Combine(Application.persistentDataPath, RejectedName), true);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not keep the rejected save: {exception.Message}");
            }
        }
    }
}
