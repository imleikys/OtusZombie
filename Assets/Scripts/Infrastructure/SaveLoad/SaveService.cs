using UnityEngine;
using System.IO;

namespace ZombieSurvivors.Infrastructure.SaveLoad
{
    public class SaveService
    {
        private string _path = Path.Combine(Application.persistentDataPath, "save.json");
        public PlayerData Data { get; private set; }

        public SaveService()
        {
            Load();
        }

        public void Save(int level, float time)
        {
            if (level > Data.MaxLevelReached) Data.MaxLevelReached = level;
            if (time > Data.BestTime) Data.BestTime = time;

            string json = JsonUtility.ToJson(Data);
            File.WriteAllText(_path, json);
            Debug.Log($"Game Saved at {_path}");
        }

        private void Load()
        {
            if (File.Exists(_path))
            {
                string json = File.ReadAllText(_path);
                Data = JsonUtility.FromJson<PlayerData>(json);
            }
            else
            {
                Data = new PlayerData();
            }
        }
    }
}