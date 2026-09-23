using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 计算模式按钮样式控制器：绑定一个按钮和它对应的计算模式。
/// 当前游戏模式等于该模式时按钮用颜色1，否则用颜色0。
/// </summary>
[RequireComponent(typeof(Button))]
public class CalcModeButton : MonoBehaviour
{
    [Header("该按钮对应的计算模式")]
    public GameMode mode = GameMode.Add;

    [Header("颜色：未选中 / 选中")]
    public Color color0 = new Color(0.25f, 0.5f, 0.9f); // 未选中
    public Color color1 = Color.green;                 // 选中

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        Refresh();
    }

    private void OnEnable()
    {
        EventBus.OnModeChanged += Refresh;
    }

    private void OnDisable()
    {
        EventBus.OnModeChanged -= Refresh;
    }

    /// <summary>根据当前游戏模式刷新按钮颜色。</summary>
    public void Refresh()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }
        if (button == null) return;

        bool selected = GameManager.Instance != null && GameManager.Instance.currentMode == mode;
        Color target = selected ? color1 : color0;

        if (button.targetGraphic != null)
        {
            button.targetGraphic.color = target;
        }
    }
}
