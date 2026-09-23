using UnityEngine;

/// <summary>监听关卡完成事件，并打开绑定的下一关 Canvas。</summary>
public class NextUIController : MonoBehaviour
{
    [Header("下一关 UI")]
    public UIConmonController uiConmonController;

    [Header("进入关卡时自动关闭")]
    [SerializeField] private bool closeWhenLevelEntered = true;

    private void Awake()
    {
        if (uiConmonController == null)
        {
            uiConmonController = GetComponent<UIConmonController>();
        }

        if (uiConmonController == null)
        {
            Debug.LogError("NextUIController：未绑定 UIConmonController。", this);
            return;
        }

        uiConmonController.CloseCanvas();
    }

    private void OnEnable()
    {
        EventBus.OnLevelCompleted += HandleLevelCompleted;
        EventBus.OnLevelEntered += HandleLevelEntered;
    }

    private void OnDisable()
    {
        EventBus.OnLevelCompleted -= HandleLevelCompleted;
        EventBus.OnLevelEntered -= HandleLevelEntered;
    }

    private void HandleLevelCompleted(int completedLevelId)
    {
        if (uiConmonController != null) uiConmonController.OpenCanvas();
    }

    private void HandleLevelEntered(LevelData levelData)
    {
        if (closeWhenLevelEntered && uiConmonController != null)
        {
            uiConmonController.CloseCanvas();
        }
    }
}
