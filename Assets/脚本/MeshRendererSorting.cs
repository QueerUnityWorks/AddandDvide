using UnityEngine;

/// <summary>
/// 在 Inspector 中暴露 MeshRenderer 的渲染排序（sortingLayerName / sortingOrder）。
/// 挂到任意带 MeshRenderer 的物体上（如小球数字文字），即可直接调整其渲染顺序，
/// 解决 MeshRenderer 默认 Inspector 不显示 Sorting Order 的问题。
/// </summary>
[RequireComponent(typeof(MeshRenderer))]
[ExecuteAlways]
public class MeshRendererSorting : MonoBehaviour
{
    [Header("渲染排序")]
    [Tooltip("排序层名称，默认 Default")]
    public string sortingLayerName = "Default";

    [Tooltip("同一排序层内的顺序，值越大越靠前")]
    public int sortingOrder = 0;

    private MeshRenderer meshRenderer;

    private void OnEnable()
    {
        Apply();
    }

    // 编辑器中修改数值后立即生效
    private void OnValidate()
    {
        Apply();
    }

    /// <summary>把当前的排序层与顺序应用到 MeshRenderer 上。</summary>
    public void Apply()
    {
        if (meshRenderer == null)
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }

        if (meshRenderer != null)
        {
            meshRenderer.sortingLayerName = sortingLayerName;
            meshRenderer.sortingOrder = sortingOrder;
        }
    }
}
