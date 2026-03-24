using UnityEngine;
using System;

[Serializable]
public class SaveData
{
    public int   highScore;
    public int   lastLevel;
    public int   totalCoins;
    public float masterVolume = 1f;
    public float musicVolume  = 0.7f;
    public float sfxVolume    = 1f;
}

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    private const string SaveKey = "SuperMarioSave";
    private SaveData data = new SaveData();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
        }
    }

    public void SaveScore(int score)
    {
        if (score > data.highScore)
        {
            data.highScore = score;
            Save();
        }
    }

    public void SaveLevel(int level)
    {
        if (level > data.lastLevel)
        {
            data.lastLevel = level;
            Save();
        }
    }

    public void SaveVolumes(float master, float music, float sfx)
    {
        data.masterVolume = master;
        data.musicVolume  = music;
        data.sfxVolume    = sfx;
        Save();
    }

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        data = new SaveData();
    }

    public SaveData Data => data;
}
