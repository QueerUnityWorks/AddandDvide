using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 关卡控制器：读取 JSON 配置、校验关卡解锁状态并负责进入、重置和下一关。
/// 控制器会在游戏启动时自动创建，并跨场景保留。
/// </summary>
[DefaultExecutionOrder(-1000)]
public class LevelController : MonoBehaviour
{
    public static LevelController Instance { get; private set; }

    [Header("场景名称")]
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private string fallbackSceneName = "LevelChooseScene";

    [Header("Resources 中的配置路径（无需扩展名）")]
    [SerializeField] private string configResourcePath = "LevelConfigs/levels";

    [Header("选关场景关卡按钮生成")]
    [SerializeField] private GameObject levelButtonPrefab;
    [SerializeField] private Transform levelButtonParent;

    public int CurrentLevelId { get; private set; }
    public LevelData CurrentLevelData { get; private set; }
    public bool HasCurrentLevel => CurrentLevelData != null;

    private readonly Dictionary<int, LevelData> levelMap = new Dictionary<int, LevelData>();
    private SceneController sceneController;
    private bool shouldEnterLevelAfterLoad;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void EnsureInstance()
    {
        if (Instance != null || FindObjectOfType<LevelController>() != null) return;

        GameObject root = new GameObject("LevelSystem");
        root.AddComponent<SceneController>();
        root.AddComponent<PlayerData>();
        root.AddComponent<LevelController>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        sceneController = GetComponent<SceneController>();
        if (sceneController == null) sceneController = gameObject.AddComponent<SceneController>();
        LoadConfig();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>从选关场景进入指定关卡。供关卡按钮直接调用。</summary>
    public void LoadLevel(int levelId)
    {
        LevelData data;
        if (!TryGetLevel(levelId, out data))
        {
            GoToFallback($"找不到关卡 {levelId} 的配置");
            return;
        }

        int maxCompletedLevel = PlayerData.Instance != null ? PlayerData.Instance.GetPlayerLevel() : 0;
        if (levelId > maxCompletedLevel + 1)
        {
            GoToFallback($"关卡 {levelId} 尚未解锁");
            return;
        }

        CurrentLevelId = levelId;
        CurrentLevelData = data;
        shouldEnterLevelAfterLoad = true;

        // 加载游戏场景（单场景模式下会销毁旧场景并重新加载，自动清理上一关残留的小球和状态）。
        sceneController.LoadSceneByName(gameSceneName);
    }

    /// <summary>进入当前关卡的下一关。通常绑定在过关界面的“下一关”按钮。</summary>
    public void LoadNextLevel()
    {
        if (!HasCurrentLevel)
        {
            GoToFallback("当前没有正在进行的关卡");
            return;
        }

        // 与选关场景进入游戏场景一致：把下一关的关卡 id 作为参数传给 LoadLevel。
        if (HasLevel(CurrentLevelId + 1)) LoadLevel(CurrentLevelId + 1);
        else LoadLevelChooseScene();
    }

    /// <summary>重新加载当前关卡。</summary>
    public void RestartCurrentLevel()
    {
        if (!HasCurrentLevel)
        {
            GoToFallback("当前没有可重置的关卡");
            return;
        }

        shouldEnterLevelAfterLoad = true;
        sceneController.LoadSceneByName(gameSceneName);
    }

    public bool TryGetLevel(int levelId, out LevelData levelData)
    {
        return levelMap.TryGetValue(levelId, out levelData);
    }

    public bool HasLevel(int levelId)
    {
        return levelMap.ContainsKey(levelId);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindBuiltInButtons(scene.name);

        if (scene.name != gameSceneName) return;

        // 方便从编辑器直接运行 GameScene；正式流程仍由 LoadLevel 设置关卡。
        if (CurrentLevelData == null)
        {
            LevelData firstLevel;
            if (!TryGetLevel(1, out firstLevel))
            {
                GoToFallback("找不到默认关卡 1");
                return;
            }
            CurrentLevelId = 1;
            CurrentLevelData = firstLevel;
            shouldEnterLevelAfterLoad = true;
        }

        if (!shouldEnterLevelAfterLoad) return;

        shouldEnterLevelAfterLoad = false;
        EventBus.RaiseOnLevelEntered(CurrentLevelData);
    }

    private void BindBuiltInButtons(string sceneName)
    {
        if (sceneName == "StartScene")
        {
            BindButton("StartButton", LoadLevelChooseScene);
        }
        else if (sceneName == gameSceneName)
        {
            BindButton("ReSetButton", RestartCurrentLevel);
            BindButton("BackButton", LoadLevelChooseScene);
            BindButton("NextButton", LoadNextLevel);
        }
        else if (sceneName == fallbackSceneName)
        {
            EnsureLevelButtons();
        }
    }

    private void EnsureLevelButtons()
    {
        List<int> levelIds = new List<int>(levelMap.Keys);
        levelIds.Sort();

        // 优先使用绑定的预制体生成按钮；未绑定预制体时才搜索场景中的目标父物体（沿用“LevelButton”模板及其父物体）。
        GameObject template = levelButtonPrefab;
        Transform parent = levelButtonParent;
        bool reuseSceneTemplate = false;

        if (template == null)
        {
            template = GameObject.Find("LevelButton");
            if (template == null || template.GetComponent<Button>() == null) return;
            if (parent == null) parent = template.transform.parent;
            reuseSceneTemplate = true;
        }
        else if (parent == null)
        {
            Debug.LogWarning("LevelController：已绑定关卡按钮预制体，但未绑定父物体，无法生成关卡按钮。", this);
            return;
        }
        else
        {
            // 使用预制体生成时，隐藏场景中遗留的“LevelButton”模板，避免出现重复按钮。
            GameObject sceneTemplate = GameObject.Find("LevelButton");
            if (sceneTemplate != null) sceneTemplate.SetActive(false);
        }

        if (levelIds.Count == 0)
        {
            if (reuseSceneTemplate) template.SetActive(false);
            return;
        }

        List<GameObject> buttons = new List<GameObject>();
        if (reuseSceneTemplate) buttons.Add(template);
        for (int i = buttons.Count; i < levelIds.Count; i++)
        {
            buttons.Add(Instantiate(template, parent));
        }

        for (int i = 0; i < levelIds.Count; i++)
        {
            GameObject item = buttons[i];
            item.name = "LevelButton_" + levelIds[i];

            LevelButton levelButton = item.GetComponent<LevelButton>();
            if (levelButton == null) levelButton = item.AddComponent<LevelButton>();
            levelButton.levelId = levelIds[i];
            levelButton.Refresh();
        }
    }

    private void BindButton(string objectName, UnityEngine.Events.UnityAction action)
    {
        GameObject target = GameObject.Find(objectName);
        if (target == null) return;

        Button button = target.GetComponent<Button>();
        if (button == null) return;

        // 当前场景模板中的返回、重置按钮仍错误绑定为加法模式，在运行时替换为正确行为。
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    public void LoadLevelChooseScene()
    {
        Time.timeScale = 1f;
        sceneController.LoadSceneByName(fallbackSceneName);
    }

    private void LoadConfig()
    {
        levelMap.Clear();
        TextAsset json = Resources.Load<TextAsset>(configResourcePath);
        if (json == null)
        {
            Debug.LogError($"LevelController：找不到关卡配置 Resources/{configResourcePath}.json", this);
            return;
        }

        LevelDatabase database;
        try
        {
            database = JsonUtility.FromJson<LevelDatabase>(json.text);
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"LevelController：关卡配置 JSON 解析失败。\n{exception.Message}", this);
            return;
        }

        if (database == null || database.levels == null)
        {
            Debug.LogError("LevelController：关卡配置中没有 levels 数组。", this);
            return;
        }

        foreach (LevelData level in database.levels)
        {
            if (!IsValidLevel(level)) continue;
            if (levelMap.ContainsKey(level.levelId))
            {
                Debug.LogError($"LevelController：关卡 ID {level.levelId} 重复，已忽略后一个配置。", this);
                continue;
            }
            levelMap.Add(level.levelId, level);
        }
    }

    private bool IsValidLevel(LevelData level)
    {
        if (level == null || level.levelId <= 0 || level.targetScore <= 0 ||
            level.targetNumbers == null || level.targetNumbers.Length < level.targetScore ||
            level.initialBalls == null)
        {
            Debug.LogError("LevelController：发现无效关卡配置。ID 和目标分数必须大于 0，目标数组数量不能少于目标分数。", this);
            return false;
        }
        return true;
    }

    private void GoToFallback(string reason)
    {
        Debug.LogWarning($"LevelController：{reason}，返回场景 {fallbackSceneName}。", this);
        CurrentLevelId = 0;
        CurrentLevelData = null;
        shouldEnterLevelAfterLoad = false;
        sceneController.LoadSceneByName(fallbackSceneName);
    }
}
