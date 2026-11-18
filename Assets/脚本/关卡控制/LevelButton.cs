using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>选关按钮：保存关卡 ID、自动绑定点击事件，并根据玩家进度控制显示。</summary>
[RequireComponent(typeof(Button))]
public class LevelButton : MonoBehaviour
{
    [Header("关卡配置")]
    [Min(1)] public int levelId = 1;

    [Header("组件绑定")]
    [SerializeField] private Button button;
    public TextMeshProUGUI levelIdText;
    public TextMeshProUGUI statusText;

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (levelIdText == null) levelIdText = GetComponentInChildren<TextMeshProUGUI>();
        button.onClick.AddListener(EnterLevel);
    }

    private void OnEnable()
    {
        EventBus.OnLevelCompleted += HandleLevelCompleted;
        Refresh();
    }

    private void OnDisable()
    {
        EventBus.OnLevelCompleted -= HandleLevelCompleted;
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(EnterLevel);
    }

    public void Refresh()
    {
        int maxCompletedLevel = PlayerData.Instance != null ? PlayerData.Instance.GetPlayerLevel() : 0;
        bool hasConfig = LevelController.Instance == null || LevelController.Instance.HasLevel(levelId);
        bool isUnlocked = levelId <= maxCompletedLevel + 1;
        gameObject.SetActive(hasConfig);
        if (button == null) button = GetComponent<Button>();
        button.interactable = hasConfig && isUnlocked;
        bool isCompleted = levelId <= maxCompletedLevel;
        if (button.targetGraphic != null)
        {
            button.targetGraphic.color = !isUnlocked ? new Color(0.85f, 0.89f, 0.85f) :
                isCompleted ? new Color(0.78f, 0.93f, 0.79f) : new Color(1f, 0.83f, 0.36f);
        }
        if (levelIdText != null)
        {
            levelIdText.color = isUnlocked ? new Color(0.15f, 0.28f, 0.2f) : new Color(0.47f, 0.55f, 0.49f);
        }
        if (statusText != null)
        {
            statusText.text = !isUnlocked ? "未解锁" : isCompleted ? "已完成" : "开始";
            statusText.color = isUnlocked ? new Color(0.22f, 0.38f, 0.25f) : new Color(0.47f, 0.55f, 0.49f);
        }

        UpdateLevelIdText();
    }

    /// <summary>把关卡 ID 显示到绑定的 TMP 文本中。</summary>
    public void UpdateLevelIdText()
    {
        if (levelIdText != null) levelIdText.text = levelId.ToString();
    }

    private void OnValidate()
    {
        if (button == null) button = GetComponent<Button>();
        if (levelIdText == null) levelIdText = GetComponentInChildren<TextMeshProUGUI>();
        UpdateLevelIdText();
    }

    public void EnterLevel()
    {
        if (LevelController.Instance != null) LevelController.Instance.LoadLevel(levelId);
        else Debug.LogError("LevelButton：LevelController 尚未初始化。", this);
    }

    private void HandleLevelCompleted(int completedLevelId)
    {
        Refresh();
    }
}
