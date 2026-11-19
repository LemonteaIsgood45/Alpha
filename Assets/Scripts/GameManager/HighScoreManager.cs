using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class HighScoreEntry
{
    public string name;
    public int score;
}

[Serializable]
public class HighScoreData
{
    public List<HighScoreEntry> entries = new List<HighScoreEntry>();
}

public class HighScoreManager : MonoBehaviour
{
    private const string SaveKey = "HighScores";
    [SerializeField] private int maxEntries = 10;

    private HighScoreData data = new HighScoreData();

    public IReadOnlyList<HighScoreEntry> Entries => data.entries;

    private void Awake()
    {
        Load();
    }

    public bool AddScore(string playerName, int score)
    {
        data.entries.Add(new HighScoreEntry { name = playerName, score = score });

        data.entries.Sort((a, b) => b.score.CompareTo(a.score));
        if (data.entries.Count > maxEntries)
            data.entries.RemoveRange(maxEntries, data.entries.Count - maxEntries);

        Save();
        return data.entries.Exists(e => e.name == playerName && e.score == score);
    }

    public bool IsHighScore(int score)
    {
        return data.entries.Count < maxEntries || score > data.entries[data.entries.Count - 1].score;
    }

    public void Clear()
    {
        data.entries.Clear();
        Save();
    }

    private void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (PlayerPrefs.HasKey(SaveKey))
            data = JsonUtility.FromJson<HighScoreData>(PlayerPrefs.GetString(SaveKey));
    }
}