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
        gameObject.SetActive(hasConfig && levelId <= maxCompletedLevel + 1);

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
