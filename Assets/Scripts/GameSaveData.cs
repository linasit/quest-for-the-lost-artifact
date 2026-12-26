using System.IO;
using UnityEngine;

[System.Serializable]
public class GameSaveData
{
    public string Hero;
    public float PlayerX;
    public float PlayerY;
    public float PlayerZ;
    public float Health;
    public float Stamina;
    public int Level;
    public int Experience;
    public int Gold;
    public int WeaponTier;
    public int ArmorTier;
    public int Potions;
    public int ArtifactClues;
    public bool RuneSolved;
    public int MainQuestState;
    public int SideQuestState;
    public int TreasureQuestState;
    public int ChestsOpened;
    public bool SliceComplete;
    public bool[] OpenedChests;
    public string[] DeadEnemies;
}

public static class GameSaveManager
{
    private const string FileName = "quest_advanced_save.json";

    public static bool Exists()
    {
        return File.Exists(GetPath());
    }

    public static bool Save(GameSaveData data)
    {
        try
        {
            File.WriteAllText(GetPath(), JsonUtility.ToJson(data, true));
            return true;
        }
        catch (System.Exception)
        {
            return false;
        }
    }

    public static bool TryLoad(out GameSaveData data)
    {
        data = null;

        if (!Exists())
        {
            return false;
        }

        try
        {
            data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(GetPath()));
            return data != null;
        }
        catch (System.Exception)
        {
            data = null;
            return false;
        }
    }

    private static string GetPath()
    {
        return Path.Combine(Application.persistentDataPath, FileName);
    }
}
