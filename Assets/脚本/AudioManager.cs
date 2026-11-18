using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 背景音乐管理器：单例，跨场景持续播放音乐。
/// 监听 EventBus 的场景切换事件，自动在主菜单 / 选关 / 游戏内三种 BGM 间淡入淡出切换。
/// 同时支持播放 / 暂停 / 继续 / 停止 / 音量调节。
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("音乐播放器（可留空，会自动创建）")]
    [SerializeField] private AudioSource musicSource;

    [Header("默认音量（0~1）")]
    [SerializeField] private float defaultVolume = 1f;

    [Header("三种场景的背景音乐")]
    [SerializeField] private AudioClip mainMenuBgm;     // 主菜单
    [SerializeField] private AudioClip levelChooseBgm;  // 选关
    [SerializeField] private AudioClip gameBgm;         // 游戏内

    [Header("场景切换时音乐淡入淡出时间（秒）")]
    [SerializeField] private float crossFadeTime = 1f;

    private Coroutine fadeCoroutine;

    #region 生命周期
    private void Awake()
    {
        // 单例：保证全局只有一个，且切换场景时不销毁
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        EnsureMusicSource();
    }

    private void Start()
    {
        if (Instance != this) return; // 重复实例已被销毁，跳过

        // 首次进入场景不会触发切换事件，按当前场景直接播放对应音乐
        SceneType type = SceneTypeFromName(SceneManager.GetActiveScene().name);
        AudioClip clip = GetBgmForScene(type);
        if (clip != null)
        {
            PlayMusic(clip, 0f);
        }
    }

    private void OnEnable()
    {
        EventBus.OnSceneChanged += HandleSceneChanged;
        EventBus.OnMusicToggle += HandleMusicToggle;
    }

    private void OnDisable()
    {
        EventBus.OnSceneChanged -= HandleSceneChanged;
        EventBus.OnMusicToggle -= HandleMusicToggle;
    }
    #endregion

    #region 场景切换监听
    /// <summary>收到场景切换事件，切换到对应场景的背景音乐。</summary>
    private void HandleSceneChanged(SceneType sceneType)
    {
        if (Instance != this) return;

        AudioClip clip = GetBgmForScene(sceneType);
        if (clip == null) return; // 该场景未配置音乐，保持当前不变

        PlayMusic(clip, crossFadeTime);
    }

    /// <summary>根据场景类型取对应的音乐片段。</summary>
    private AudioClip GetBgmForScene(SceneType sceneType)
    {
        switch (sceneType)
        {
            case SceneType.LevelChoose: return levelChooseBgm;
            case SceneType.Game: return gameBgm;
            case SceneType.MainMenu:
            default: return mainMenuBgm;
        }
    }

    /// <summary>由场景名称解析出场景类型。</summary>
    private static SceneType SceneTypeFromName(string sceneName)
    {
        switch (sceneName)
        {
            case "LevelChooseScene": return SceneType.LevelChoose;
            case "GameScene": return SceneType.Game;
            case "StartScene":
            default: return SceneType.MainMenu;
        }
    }
    #endregion

    #region 音乐开关
    /// <summary>当前音乐是否开启（未静音）。</summary>
    public bool IsMusicOn => musicSource != null && !musicSource.mute;

    /// <summary>收到音乐开关事件：开启 / 关闭（静音）音乐。</summary>
    private void HandleMusicToggle(bool isMusicOn)
    {
        if (Instance != this) return;
        musicSource.mute = !isMusicOn;
    }
    #endregion

    #region 初始化
    /// <summary>若未在 Inspector 中指定 AudioSource，则自动创建一个并做基础设置。</summary>
    private void EnsureMusicSource()
    {
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        musicSource.loop = true;        // 背景音乐循环播放
        musicSource.playOnAwake = false; // 由代码控制播放时机
        musicSource.volume = defaultVolume;
    }
    #endregion

    #region 播放控制
    /// <summary>播放背景音乐（fadeTime 为淡入时间，0 表示立即播放）。</summary>
    public void PlayMusic(AudioClip clip, float fadeTime = 0f)
    {
        if (clip == null)
        {
            Debug.LogWarning("AudioManager：播放失败，音乐片段为空。", this);
            return;
        }

        // 正在播放同一首音乐，不重复切换
        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }

        if (fadeTime > 0f)
        {
            StartFade(clip, fadeTime);
        }
        else
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
    }

    /// <summary>暂停音乐。</summary>
    public void PauseMusic() => musicSource.Pause();

    /// <summary>继续播放。</summary>
    public void ResumeMusic() => musicSource.UnPause();

    /// <summary>停止播放。</summary>
    public void StopMusic() => musicSource.Stop();

    /// <summary>暂停 / 继续切换，供按钮绑定。</summary>
    public void ToggleMusic()
    {
        if (musicSource.isPlaying) PauseMusic();
        else ResumeMusic();
    }
    #endregion

    #region 音量
    /// <summary>设置音乐音量（自动限制在 0~1）。</summary>
    public void SetMusicVolume(float volume)
    {
        musicSource.volume = Mathf.Clamp01(volume);
    }
    #endregion

    #region 淡入淡出
    private void StartFade(AudioClip clip, float fadeTime)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(FadeTo(clip, fadeTime));
    }

    /// <summary>先淡出旧音乐，再切换到新音乐并淡入。</summary>
    private IEnumerator FadeTo(AudioClip clip, float fadeTime)
    {
        float targetVolume = musicSource.volume;

        // 淡出旧音乐（用 unscaledDeltaTime，暂停时也能正常过渡）
        if (musicSource.isPlaying)
        {
            for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                musicSource.volume = Mathf.Lerp(targetVolume, 0f, t / fadeTime);
                yield return null;
            }
        }

        // 切换并淡入新音乐
        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();

        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            musicSource.volume = Mathf.Lerp(0f, targetVolume, t / fadeTime);
            yield return null;
        }

        musicSource.volume = targetVolume;
        fadeCoroutine = null;
    }
    #endregion
}
