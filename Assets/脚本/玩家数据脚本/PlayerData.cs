using System;
using System.IO;
using UnityEngine;

/// <summary>写入磁盘的玩家存档结构。</summary>
[Serializable]
public class PlayerSaveData
{
    public int version = 1;
    public int maxCompletedLevel;
}

/// <summary>玩家进度数据：使用 JSON 记录并持久化已经通过的最大关卡编号。</summary>
[DefaultExecutionOrder(-1100)]
public class PlayerData : MonoBehaviour
{
    private const string SaveFileName = "player-data.json";
    private const string LegacyPlayerLevelKey = "NumberJC.MaxCompletedLevel";

    public static PlayerData Instance { get; private set; }

    [SerializeField] private int playerLevel;

    /// <summary>实际 JSON 存档路径，位于 Unity 的持久化数据目录。</summary>
    public string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadData();
    }

    private void OnEnable()
    {
        EventBus.OnLevelCompleted += HandleLevelCompleted;
    }

    private void OnDisable()
    {
        EventBus.OnLevelCompleted -= HandleLevelCompleted;
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) SaveData();
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }

    public int GetPlayerLevel()
    {
        return playerLevel;
    }

    private void HandleLevelCompleted(int completedLevelId)
    {
        int newLevel = Mathf.Max(playerLevel, completedLevelId);
        if (newLevel == playerLevel) return;

        playerLevel = newLevel;
        SaveData();
    }

    /// <summary>将当前玩家数据保存为 JSON。可供“保存”按钮或其他系统调用。</summary>
    public bool SaveData()
    {
        try
        {
            string directory = Path.GetDirectoryName(SaveFilePath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            PlayerSaveData data = new PlayerSaveData
            {
                maxCompletedLevel = Mathf.Max(0, playerLevel)
            };

            string json = JsonUtility.ToJson(data, true);
            string temporaryPath = SaveFilePath + ".tmp";
            File.WriteAllText(temporaryPath, json);

            // 先写临时文件，再替换正式存档，降低写入中断造成存档损坏的概率。
            if (File.Exists(SaveFilePath)) File.Delete(SaveFilePath);
            File.Move(temporaryPath, SaveFilePath);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"PlayerData：保存玩家数据失败。路径：{SaveFilePath}\n{exception.Message}", this);
            return false;
        }
    }

    /// <summary>从 JSON 读取玩家数据；无存档时创建默认存档。</summary>
    public bool LoadData()
    {
        if (!File.Exists(SaveFilePath))
        {
            MigrateLegacyData();
            return SaveData();
        }

        try
        {
            string json = File.ReadAllText(SaveFilePath);
            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);
            if (data == null || data.version <= 0)
            {
                throw new InvalidDataException("存档内容为空或版本无效。");
            }

            playerLevel = Mathf.Max(0, data.maxCompletedLevel);
            return true;
        }
        catch (Exception exception)
        {
            playerLevel = 0;
            BackupBrokenSave();
            Debug.LogError($"PlayerData：读取玩家数据失败，已重置为空存档。\n{exception.Message}", this);
            SaveData();
            return false;
        }
    }

    /// <summary>清空本地关卡记录，供开发调试或“清除存档”按钮使用。</summary>
    public void ClearProgress()
    {
        playerLevel = 0;
        PlayerPrefs.DeleteKey(LegacyPlayerLevelKey);
        PlayerPrefs.Save();
        SaveData();
    }

    private void MigrateLegacyData()
    {
        playerLevel = Mathf.Max(0, PlayerPrefs.GetInt(LegacyPlayerLevelKey, 0));
        if (!PlayerPrefs.HasKey(LegacyPlayerLevelKey)) return;

        PlayerPrefs.DeleteKey(LegacyPlayerLevelKey);
        PlayerPrefs.Save();
        Debug.Log("PlayerData：已将旧 PlayerPrefs 进度迁移到 JSON 存档。", this);
    }

    private void BackupBrokenSave()
    {
        try
        {
            if (!File.Exists(SaveFilePath)) return;
            string backupPath = SaveFilePath + ".broken-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            File.Move(SaveFilePath, backupPath);
        }
        catch (Exception backupException)
        {
            Debug.LogWarning("PlayerData：损坏存档备份失败：" + backupException.Message, this);
        }
    }
}
