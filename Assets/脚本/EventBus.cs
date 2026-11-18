using System;

/// <summary>
/// 集中式事件总线，用于各模块之间解耦的广播通信。
/// 事件只能通过 Raise 方法触发，外部只能 +=/-= 订阅。
/// </summary>
public static class EventBus
{
    // 小球点击事件（BallController -> GameManager）
    public static event Action<BallController> OnBallClicked;

    // 游戏模式切换事件（GameManager -> BallController 清空选中状态）
    public static event Action OnModeChanged;

    // 清空选中状态事件（GameManager -> BallController 重置 isClicked 与颜色）
    public static event Action OnSelectionCleared;

    // 合成结果进入待生产队列事件（GameManager -> SpawnController）
    public static event Action<int> OnBallToSpawn;

    // 暂停 / 继续事件（GameManager -> 各模块）
    public static event Action<bool> OnPauseChanged;

    // 进入关卡事件（LevelController -> GameManager）
    public static event Action<LevelData> OnLevelEntered;

    // 关卡通过事件（GameManager -> PlayerData / UI）
    public static event Action<int> OnLevelCompleted;

    // 场景切换事件（SceneController -> AudioManager 切换背景音乐）
    public static event Action<SceneType> OnSceneChanged;

    // 音乐开关事件（MusicToggleButton -> AudioManager）
    public static event Action<bool> OnMusicToggle;

    public static void RaiseOnBallClicked(BallController ball) => OnBallClicked?.Invoke(ball);

    public static void RaiseOnModeChanged() => OnModeChanged?.Invoke();

    public static void RaiseOnSelectionCleared() => OnSelectionCleared?.Invoke();

    public static void RaiseOnBallToSpawn(int number) => OnBallToSpawn?.Invoke(number);

    public static void RaiseOnPauseChanged(bool paused) => OnPauseChanged?.Invoke(paused);

    public static void RaiseOnLevelEntered(LevelData levelData) => OnLevelEntered?.Invoke(levelData);

    public static void RaiseOnLevelCompleted(int levelId) => OnLevelCompleted?.Invoke(levelId);

    public static void RaiseOnSceneChanged(SceneType sceneType) => OnSceneChanged?.Invoke(sceneType);

    public static void RaiseOnMusicToggle(bool isMusicOn) => OnMusicToggle?.Invoke(isMusicOn);
}
