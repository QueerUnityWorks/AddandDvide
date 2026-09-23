using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 通用 Canvas 开关控制器。
/// 只关闭 Canvas 的显示和交互，不禁用 GameObject，确保脚本仍可接收事件并重新打开 UI。
/// </summary>
[RequireComponent(typeof(Canvas))]
public class UIConmonController : MonoBehaviour
{
    [Header("Canvas 绑定（留空时自动获取自身 Canvas）")]
    public Canvas targetCanvas;

    [Header("交互组件（留空时自动获取）")]
    [SerializeField] private GraphicRaycaster graphicRaycaster;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("初始状态")]
    [SerializeField] private bool openOnStart = true;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        CacheComponents();
        SetCanvasActive(openOnStart);
    }

    /// <summary>打开 Canvas，供按钮和其他脚本调用。</summary>
    public void OpenCanvas()
    {
        SetCanvasActive(true);
    }

    /// <summary>关闭 Canvas，供按钮和其他脚本调用。</summary>
    public void CloseCanvas()
    {
        SetCanvasActive(false);
    }

    /// <summary>切换 Canvas 开关状态。</summary>
    public void ToggleCanvas()
    {
        SetCanvasActive(!IsOpen);
    }

    /// <summary>按指定状态控制 Canvas。</summary>
    public void SetCanvasActive(bool active)
    {
        CacheComponents();
        IsOpen = active;

        if (targetCanvas != null) targetCanvas.enabled = active;
        if (graphicRaycaster != null) graphicRaycaster.enabled = active;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = active ? 1f : 0f;
            canvasGroup.interactable = active;
            canvasGroup.blocksRaycasts = active;
        }
    }

    // 保留简短别名，便于在 Button OnClick 中查找和绑定。
    public void OpenUI() => OpenCanvas();
    public void CloseUI() => CloseCanvas();
    public void ToggleUI() => ToggleCanvas();

    private void CacheComponents()
    {
        if (targetCanvas == null) targetCanvas = GetComponent<Canvas>();
        if (graphicRaycaster == null && targetCanvas != null)
        {
            graphicRaycaster = targetCanvas.GetComponent<GraphicRaycaster>();
        }
        if (canvasGroup == null && targetCanvas != null)
        {
            canvasGroup = targetCanvas.GetComponent<CanvasGroup>();
        }
    }

    private void OnValidate()
    {
        CacheComponents();
    }
}
