using TMPro;
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 小球控制器：挂载在小球预制体上。
/// 负责小球的数字、选中状态、颜色变化与自身缩放。
/// </summary>
public class BallController : MonoBehaviour
{
    [Serializable]
    public class FruitSpriteRange
    {
        public int minNumber;
        public int maxNumber;
        public Sprite sprite;
        public bool Contains(int value) { return sprite != null && value >= minNumber && value <= maxNumber; }
    }

    // 1. 数字
    public int number;

    // 2. 自身 object 引用（缓存自身 GameObject）
    public GameObject selfObject;

    // 3. 状态量：是否被点击选中
    public bool isClicked = false;

    // 4. 点击模式（当前游戏模式）
    private GameMode clickMode;

    [Header("颜色（未选择 / 加法 / 除法）")]
    public Color color0 = Color.white;  // 未选择
    public Color color1 = Color.green;  // 加法模式选中
    public Color color2 = Color.blue;   // 除法模式选中

    [Header("数字显示文本")]
    public TextMeshPro numberText;

    [Header("Fruit sprites by number range")]
    public List<FruitSpriteRange> fruitSpriteRanges = new List<FruitSpriteRange>();
    public Sprite fallbackSprite;

    [Header("碰撞体（可拖拽绑定，默认自动获取自身 Collider2D）")]
    public Collider2D ballCollider;

    [Header("显示直径（世界单位）")]
    [SerializeField, Min(0.1f)] private float minimumDiameter = 0.78f;
    [SerializeField, Min(0.1f)] private float maximumDiameter = 1.02f;
    [SerializeField, Min(2)] private int maximumSizeNumber = 60;

    private SpriteRenderer spriteRenderer;

    #region 生命周期
    private void Awake()
    {
        CacheComponents();

        EnsureDefaultFruitRanges();
        ApplyFruitSprite();
        SyncColliderSize();

        if (GameManager.Instance != null)
        {
            clickMode = GameManager.Instance.currentMode;
        }
    }

    private void Start()
    {
        UpdateColor();
        UpdateNumberText();
        ApplyScale();
    }

    private void OnEnable()
    {
        EventBus.OnModeChanged += HandleModeChanged;
        EventBus.OnSelectionCleared += ClearState;
    }

    private void OnDisable()
    {
        EventBus.OnModeChanged -= HandleModeChanged;
        EventBus.OnSelectionCleared -= ClearState;
    }

    private void LateUpdate()
    {
        if (numberText == null || spriteRenderer == null) return;
        numberText.transform.rotation = Quaternion.identity;
        numberText.transform.position = spriteRenderer.bounds.center;
    }
    #endregion

    #region 点击
    /// <summary>小球被点击（需要小球带有 Collider2D）。</summary>
    private void OnMouseDown()
    {
        EventBus.RaiseOnBallClicked(this);
    }
    #endregion

    #region 模式与状态
    /// <summary>应用点击模式（由 GameManager 在点击时调用）。</summary>
    public void ApplyClickMode(GameMode mode)
    {
        clickMode = mode;
    }

    private void HandleModeChanged()
    {
        if (GameManager.Instance != null)
        {
            clickMode = GameManager.Instance.currentMode;
        }
        ClearState();
    }

    /// <summary>清空自身状态：重置 isClicked 并恢复颜色。</summary>
    public void ClearState()
    {
        isClicked = false;
        UpdateColor();
    }
    #endregion

    #region 颜色与文本
    /// <summary>根据选中状态与点击模式更新颜色。</summary>
    public void UpdateColor()
    {
        if (spriteRenderer == null) return;

        if (!isClicked)
        {
            spriteRenderer.color = color0;       // 未选择
        }
        else if (clickMode == GameMode.Add)
        {
            spriteRenderer.color = color1;       // 加法模式选中
        }
        else
        {
            spriteRenderer.color = color2;       // 除法模式选中
        }
    }

    /// <summary>更新数字文本显示。</summary>
    public void UpdateNumberText()
    {
        if (numberText != null)
        {
            numberText.text = number.ToString();
            numberText.enableWordWrapping = false;
            numberText.enableAutoSizing = true;
            numberText.fontSizeMin = 1f;
            numberText.fontSizeMax = 14f;
            numberText.alignment = TextAlignmentOptions.Center;
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                Vector2 size = spriteRenderer.sprite.bounds.size;
                numberText.rectTransform.sizeDelta = new Vector2(size.x * 0.68f, size.y * 0.5f);
                numberText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                numberText.margin = Vector4.zero;
                numberText.transform.localPosition = spriteRenderer.sprite.bounds.center;
            }
        }
    }

    public void ApplyFruitSprite()
    {
        if (spriteRenderer == null) return;
        for (int i = 0; i < fruitSpriteRanges.Count; i++)
        {
            if (fruitSpriteRanges[i].Contains(number))
            {
                spriteRenderer.sprite = fruitSpriteRanges[i].sprite;
                return;
            }
        }
        if (fallbackSprite != null) spriteRenderer.sprite = fallbackSprite;
    }

    public void SetNumber(int value)
    {
        CacheComponents();
        number = value;
        ApplyFruitSprite();
        UpdateNumberText();
        ApplyScale();
        SyncColliderSize();
    }

    private void CacheComponents()
    {
        selfObject = gameObject;
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (ballCollider == null) ballCollider = GetComponent<Collider2D>();
    }

    private void EnsureDefaultFruitRanges()
    {
        if (fruitSpriteRanges == null) fruitSpriteRanges = new List<FruitSpriteRange>();
        if (fruitSpriteRanges.Count == 0)
        {
            AddDefaultRange(1, 2, "草莓");
            AddDefaultRange(3, 5, "橙子");
            AddDefaultRange(6, 8, "香蕉");
            AddDefaultRange(9, 12, "西瓜");
        }
        if (fallbackSprite == null) fallbackSprite = Resources.Load<Sprite>("FruitSprites/草莓");
    }
    private void AddDefaultRange(int min, int max, string resourceName)
    {
        Sprite sprite = Resources.Load<Sprite>("FruitSprites/" + resourceName);
        fruitSpriteRanges.Add(new FruitSpriteRange { minNumber = min, maxNumber = max, sprite = sprite });
    }
    #endregion

    #region 缩放
    /// <summary>控制自身 scale 的自动函数。</summary>
    public void ApplyScale()
    {
        if (spriteRenderer == null || spriteRenderer.sprite == null) return;

        Vector2 size = spriteRenderer.sprite.bounds.size;
        float spriteDiameter = Mathf.Max(size.x, size.y);
        if (spriteDiameter <= 0f) return;

        float progress = Mathf.Clamp01(Mathf.Log(Mathf.Max(1, number), 2f) /
            Mathf.Log(Mathf.Max(2, maximumSizeNumber), 2f));
        float diameter = Mathf.Lerp(minimumDiameter, Mathf.Max(minimumDiameter, maximumDiameter), progress);
        Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        float worldScale = diameter / spriteDiameter;
        transform.localScale = new Vector3(
            worldScale / Mathf.Max(0.0001f, Mathf.Abs(parentScale.x)),
            worldScale / Mathf.Max(0.0001f, Mathf.Abs(parentScale.y)),
            1f);
        SyncColliderSize();
    }

    /// <summary>
    /// 同步碰撞体尺寸，使其与精灵大小一致。
    /// 碰撞体与精灵同挂一个小球上时，随 transform 缩放自动等比匹配。
    /// </summary>
    public void SyncColliderSize()
    {
        if (ballCollider == null || spriteRenderer == null || spriteRenderer.sprite == null) return;

        Vector2 size = spriteRenderer.sprite.bounds.size;

        if (ballCollider is CircleCollider2D circle)
        {
            circle.offset = spriteRenderer.sprite.bounds.center;
            circle.radius = Mathf.Max(size.x, size.y) * 0.5f;
        }
        else if (ballCollider is BoxCollider2D box)
        {
            box.offset = spriteRenderer.sprite.bounds.center;
            box.size = size;
        }
    }
    #endregion
}

