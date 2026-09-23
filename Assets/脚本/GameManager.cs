using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 游戏控制器：负责游戏模式、关卡、分数、小球点击计算、待生产队列与暂停控制。
/// 单例，通过 EventBus 与 BallController / SpawnController 解耦通信。
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("当前游戏模式")]
    public GameMode currentMode = GameMode.Add;

    [Header("当前关卡编号")]
    public int currentLevel = 1;

    [Header("当前目标数字")]
    public int targetNumber = 0;

    [Header("本关目标数字数组")]
    public List<int> targetNumbers = new List<int>();

    [Header("本关目标分数")]
    public int targetScore = 1;

    [Header("当前分数")]
    public int currentScore = 0;

    [Header("待生产小球")]
    public List<int> pendingSpawnQueue = new List<int>();

    [Header("UI 显示（可选）")]
    public TextMeshProUGUI modeText;
    public TextMeshProUGUI targetNumberText; // 目标数字文本
    public TextMeshProUGUI scoreText;   // 当前分数文本
    public TextMeshProUGUI levelText;   // 当前关卡文本
    public Button pauseButton; // 暂停按钮（直接绑定 Button，函数内读取其子文字更新显示）

    // 选中数字数组（大小为 2）
    private readonly int[] selectedNumbers = new int[2];
    private int selectedCount = 0;

    // 选中小球引用（合成成功后用于销毁）
    private readonly BallController[] selectedBalls = new BallController[2];

    private bool isPaused = false;
    private bool isLevelCompleted = false;
    private bool hasLevelConfiguration = false;

    #region 生命周期
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // 确保只有一个实例
        }
    }

    private void Start()
    {
        AutoBindOptionalUI();
        if (!hasLevelConfiguration && LevelController.Instance != null && LevelController.Instance.HasCurrentLevel)
        {
            ConfigureLevel(LevelController.Instance.CurrentLevelData);
        }
        UpdateUI();
        SyncSpawnQueue();
    }

    private void OnEnable()
    {
        EventBus.OnBallClicked += OnBallClicked;
        EventBus.OnLevelEntered += ConfigureLevel;
    }

    private void OnDisable()
    {
        EventBus.OnBallClicked -= OnBallClicked;
        EventBus.OnLevelEntered -= ConfigureLevel;
    }
    #endregion

    #region 修改游戏模式
    /// <summary>
    /// 修改游戏模式（加 / 除），供按钮绑定。修改成功后广播，并清空选中状态。
    /// </summary>
    public void SetGameMode(GameMode mode)
    {
        currentMode = mode;
        UpdateModeText();
        ClearSelection();             // 选中数字数组清空
        EventBus.RaiseOnModeChanged(); // 广播模式修改成功，BallController 监听清空状态
    }

    /// <summary>Inspector 按钮兼容重载（参数填 0-1）</summary>
    public void SetGameMode(int mode)
    {
        SetGameMode((GameMode)mode);
    }

    /// <summary>切到加法模式（供按钮直接绑定）。</summary>
    public void SetAddMode() => SetGameMode(GameMode.Add);

    /// <summary>切到除法模式（供按钮直接绑定）。</summary>
    public void SetDivideMode() => SetGameMode(GameMode.Divide);
    #endregion

    #region 小球点击
    /// <summary>
    /// 小球被点击：置 isClicked=1，把数字存入选中数组；凑满 2 个后执行计算。
    /// </summary>
    private void OnBallClicked(BallController ball)
    {
        if (isPaused || isLevelCompleted || ball == null) return;
        if (ball.isClicked) return;    // 已被选中，忽略
        if (selectedCount >= 2) return; // 已选满

        ball.isClicked = true;
        ball.ApplyClickMode(currentMode);
        ball.UpdateColor();

        selectedNumbers[selectedCount] = ball.number;
        selectedBalls[selectedCount] = ball;
        selectedCount++;

        if (selectedCount == 2)
        {
            TryCalculate();
        }
    }
    #endregion

    #region 计算
    /// <summary>
    /// 选中两个数字后执行 a[0] 加/除 a[1]。
    /// 除法结果不是整数时清空状态；成功则结果进入待生产队列并广播。
    /// </summary>
    private void TryCalculate()
    {
        int a = selectedNumbers[0];
        int b = selectedNumbers[1];

        int result;
        if (currentMode == GameMode.Add)
        {
            result = a + b;
        }
        else // Divide
        {
            if (b == 0 || a % b != 0)
            {
                // 除法结果不是整数：清空状态（BallController 接受广播重置）
                ClearSelection();
                return;
            }
            result = a / b;
        }

        // 合成成功：销毁两个源小球
        for (int i = 0; i < 2; i++)
        {
            if (selectedBalls[i] != null)
            {
                Destroy(selectedBalls[i].gameObject);
            }
        }

        // 结果等于当前目标数：分数 +1 并切换到下一个目标，不进入待生产队列。
        if (result == targetNumber)
        {
            AddScore(1);
        }
        else
        {
            // 否则结果进入待生产小球队列，并广播通知小球生成器
            pendingSpawnQueue.Add(result);
            EventBus.RaiseOnBallToSpawn(result);
        }

        ClearSelection();
    }
    #endregion

    #region 清空选中状态
    /// <summary>
    /// 清空选中数字数组，并广播让 BallController 清空自身状态。
    /// </summary>
    public void ClearSelection()
    {
        selectedCount = 0;
        for (int i = 0; i < 2; i++)
        {
            selectedNumbers[i] = 0;
            selectedBalls[i] = null;
        }
        EventBus.RaiseOnSelectionCleared();
    }
    #endregion

    #region 暂停 / 继续
    /// <summary>暂停游戏，供按钮绑定。</summary>
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        UpdatePauseUI();
        EventBus.RaiseOnPauseChanged(true);
    }

    /// <summary>继续游戏，供按钮绑定。</summary>
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        UpdatePauseUI();
        EventBus.RaiseOnPauseChanged(false);
    }

    /// <summary>暂停 / 继续切换，供按钮绑定。</summary>
    public void TogglePause()
    {
        if (isPaused) ResumeGame();
        else PauseGame();
    }
    #endregion

    #region 初始生成与 UI
    /// <summary>应用关卡控制器广播的配置。</summary>
    private void ConfigureLevel(LevelData levelData)
    {
        if (levelData == null) return;

        AutoBindOptionalUI();
        hasLevelConfiguration = true;
        ResumeGame();
        currentLevel = levelData.levelId;
        targetScore = Mathf.Max(1, levelData.targetScore);
        currentScore = 0;
        isLevelCompleted = false;

        targetNumbers.Clear();
        if (levelData.targetNumbers != null) targetNumbers.AddRange(levelData.targetNumbers);

        pendingSpawnQueue.Clear();
        if (levelData.initialBalls != null) pendingSpawnQueue.AddRange(levelData.initialBalls);

        UpdateCurrentTarget();
        ClearSelection();
        SyncSpawnQueue();
        UpdateUI();
    }

    /// <summary>初始化时把待生产队列同步赋值给小球生成器。</summary>
    private void SyncSpawnQueue()
    {
        SpawnController spawner = FindObjectOfType<SpawnController>();
        if (spawner != null)
        {
            spawner.pendingSpawnQueue = pendingSpawnQueue;
        }
    }

    /// <summary>刷新所有 UI 信息（模式、分数、暂停按钮）。</summary>
    public void UpdateUI()
    {
        UpdateModeText();
        UpdateTargetNumberText();
        UpdateScoreText();
        UpdateLevelText();
        UpdatePauseUI();
    }

    /// <summary>更新模式文本显示（可选）。</summary>
    private void UpdateModeText()
    {
        if (modeText != null)
        {
            modeText.text = "当前模式：" + (currentMode == GameMode.Add ? "加法" : "除法");
        }
    }

    /// <summary>更新暂停按钮文字显示（可选）：读取按钮子 Text，按状态显示「暂停 / 继续」。</summary>
    private void UpdatePauseUI()
    {
        if (pauseButton != null)
        {
            TextMeshProUGUI label = pauseButton.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = isPaused ? "继续" : "暂停";
            }
        }
    }

    /// <summary>更新目标数字文本显示（可选）。</summary>
    private void UpdateTargetNumberText()
    {
        if (targetNumberText != null)
        {
            targetNumberText.text = isLevelCompleted ? "关卡完成" : "目标数字：" + targetNumber;
        }
    }

    /// <summary>设置目标数字并刷新显示。</summary>
    public void SetTargetNumber(int value)
    {
        targetNumber = value;
        UpdateTargetNumberText();
    }

    /// <summary>更新当前分数文本显示（可选）。</summary>
    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = $"当前分数：{currentScore}/{targetScore}";
        }
    }

    private void UpdateLevelText()
    {
        if (levelText != null) levelText.text = "关卡 " + currentLevel;
    }

    private void AutoBindOptionalUI()
    {
        if (levelText != null) return;

        GameObject levelTextRoot = GameObject.Find("LevelTextBG");
        if (levelTextRoot != null) levelText = levelTextRoot.GetComponentInChildren<TextMeshProUGUI>();
    }

    /// <summary>增加分数并刷新显示（供各逻辑调用）。</summary>
    public void AddScore(int amount)
    {
        if (isLevelCompleted || amount <= 0) return;

        currentScore += amount;
        if (currentScore >= targetScore)
        {
            currentScore = targetScore;
            isLevelCompleted = true;
            targetNumber = 0;
            ClearSelection();
            UpdateUI();
            EventBus.RaiseOnLevelCompleted(currentLevel);
            return;
        }

        UpdateCurrentTarget();
        UpdateTargetNumberText();
        UpdateScoreText();
    }

    /// <summary>设置分数并刷新显示。</summary>
    public void SetScore(int value)
    {
        currentScore = Mathf.Clamp(value, 0, targetScore);
        isLevelCompleted = currentScore >= targetScore;
        UpdateCurrentTarget();
        UpdateUI();
    }

    private void UpdateCurrentTarget()
    {
        if (!isLevelCompleted && currentScore >= 0 && currentScore < targetNumbers.Count)
        {
            targetNumber = targetNumbers[currentScore];
        }
    }

    /// <summary>重置当前关卡，供按钮绑定。</summary>
    public void ResetLevel()
    {
        if (LevelController.Instance != null) LevelController.Instance.RestartCurrentLevel();
        else Debug.LogError("GameManager：LevelController 尚未初始化。", this);
    }

    /// <summary>进入下一关，供过关界面按钮绑定。</summary>
    public void NextLevel()
    {
        if (!isLevelCompleted) return;
        if (LevelController.Instance != null) LevelController.Instance.LoadNextLevel();
    }
    #endregion
}
