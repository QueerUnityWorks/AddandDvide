using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 音乐开关按钮：点击后翻转开关状态、切换按钮图案，并广播事件给 AudioManager。
/// </summary>
public class MusicToggleButton : MonoBehaviour
{
    [Header("按钮（可留空，会自动获取）")]
    [SerializeField] private Button button;

    [Header("显示图案的 Image（可留空，自动用按钮自身 Image）")]
    [SerializeField] private Image targetImage;

    [Header("音乐开启时图案")]
    [SerializeField] private Sprite musicOnSprite;

    [Header("音乐关闭时图案")]
    [SerializeField] private Sprite musicOffSprite;

    [Header("初始是否开启音乐")]
    [SerializeField] private bool isMusicOn = true;

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (targetImage == null) targetImage = GetComponent<Image>();

        if (button != null)
        {
            button.onClick.AddListener(Toggle);
        }
    }

    private void Start()
    {
        // 若 AudioManager 已存在，以它的状态为准，保持按钮图案一致
        if (AudioManager.Instance != null)
        {
            isMusicOn = AudioManager.Instance.IsMusicOn;
        }
        UpdateIcon();
    }

    /// <summary>点击切换：翻转开关状态、刷新图案并广播事件。</summary>
    public void Toggle()
    {
        isMusicOn = !isMusicOn;
        UpdateIcon();
        EventBus.RaiseOnMusicToggle(isMusicOn);
    }

    /// <summary>根据开关状态切换按钮图案。</summary>
    private void UpdateIcon()
    {
        if (targetImage == null) return;
        targetImage.sprite = isMusicOn ? musicOnSprite : musicOffSprite;
    }
}
