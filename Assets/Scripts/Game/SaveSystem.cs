using System;
using System.IO;
using UnityEngine;

namespace ChickenOmelette.Core
{
    public static class SaveSystem
    {
        private const string FileName = "savegame.json";

        public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);
        public static bool Exists => File.Exists(FilePath);

        public static bool Save(SaveData data)
        {
            if (data == null)
            {
                return false;
            }

            string path = FilePath;
            string temp = path + ".tmp";

            try
            {
                File.WriteAllText(temp, JsonUtility.ToJson(data, true));

                if (File.Exists(path))
                {
                    File.Replace(temp, path, null);
                }
                else
                {
                    File.Move(temp, path);
                }

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"SaveSystem: could not write {path}: {e.Message}");
                return false;
            }
        }

        public static bool TryLoad(out SaveData data)
        {
            data = null;
            string path = FilePath;

            if (!File.Exists(path))
            {
                return false;
            }

            try
            {
                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"SaveSystem: {path} could not be read ({e.Message}). Treating it as no save.");
                data = null;
                return false;
            }

            if (data == null || !data.IsValid)
            {
                Debug.LogWarning($"SaveSystem: {path} is not a valid save file. Treating it as no save.");
                data = null;
                return false;
            }

            data.Sanitize();
            return true;
        }

        public static void Delete()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"SaveSystem: could not delete {FilePath}: {e.Message}");
            }
        }
    }
}