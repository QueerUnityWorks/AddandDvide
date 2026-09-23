using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// GameScene 一键搭建工具：生成圆形小球图、小球预制体，
/// 以及完整场景（相机 / GameManager / SpawnController / UI 按钮）。
/// 菜单：Tools / NumberJC / 一键搭建 GameScene
/// </summary>
public class NumberJCAutoSetup
{
    private const string GeneratedDir = "Assets/脚本/Generated";
    private const string SpritePath = GeneratedDir + "/BallCircle.png";
    private const string PrefabPath = GeneratedDir + "/Ball.prefab";
    private const string ScenePath = "Assets/Scenes/GameScene.unity";

    [MenuItem("Tools/NumberJC/一键搭建 GameScene")]
    public static void BuildGameScene()
    {
        EnsureFolder(GeneratedDir);

        Sprite sprite = GetOrCreateCircleSprite();
        GameObject ballPrefab = GetOrCreateBallPrefab(sprite);
        BuildScene(ballPrefab);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("GameScene 搭建完成：" + ScenePath);
    }

    #region 场景
    private static void BuildScene(GameObject ballPrefab)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 相机
        GameObject camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        camGO.transform.position = new Vector3(0f, 0f, -10f);
        Camera cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.12f, 0.18f);
        camGO.AddComponent<AudioListener>();

        // 游戏控制器
        GameManager gm = new GameObject("GameManager").AddComponent<GameManager>();

        // 小球生成器
        GameObject spawnGO = new GameObject("SpawnController");
        spawnGO.transform.position = new Vector3(0f, 1.5f, 0f);
        SpawnController spawn = spawnGO.AddComponent<SpawnController>();
        spawn.ballPrefab = ballPrefab.GetComponent<BallController>();
        spawn.offset = Vector2.zero;
        spawn.spawnInterval = 0.8f;

        // 生成父物体：生成的小球都挂到它下面，保持层级整洁
        GameObject containerGO = new GameObject("BallContainer");
        spawn.spawnParent = containerGO.transform;

        BuildUI(gm, spawn);

        EditorSceneManager.SaveScene(scene, ScenePath);
    }
    #endregion

    #region UI
    private static void BuildUI(GameManager gm, SpawnController spawn)
    {
        // Canvas
        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGO.AddComponent<GraphicRaycaster>();

        // 事件系统
        GameObject esGO = new GameObject("EventSystem");
        esGO.AddComponent<EventSystem>();
        esGO.AddComponent<StandaloneInputModule>();

        // 顶部模式显示
        gm.modeText = CreateText(canvasGO.transform, "当前模式：加法", new Vector2(0f, 480f), 44);

        // 目标数字显示
        gm.targetNumberText = CreateText(canvasGO.transform, "目标数字：0", new Vector2(0f, 320f), 40);

        // 当前分数显示
        gm.scoreText = CreateText(canvasGO.transform, "当前分数：0", new Vector2(0f, 240f), 40);

        // 按钮（参数都是无参 public 方法，可持久化绑定）
        Button addBtn = CreateButton(canvasGO.transform, "加法模式", new Vector2(-450f, 400f), new UnityAction(gm.SetAddMode));
        AddCalcModeButton(addBtn, GameMode.Add);

        Button divideBtn = CreateButton(canvasGO.transform, "除法模式", new Vector2(-150f, 400f), new UnityAction(gm.SetDivideMode));
        AddCalcModeButton(divideBtn, GameMode.Divide);

        CreateButton(canvasGO.transform, "随机小球", new Vector2(150f, 400f), new UnityAction(spawn.AddRandomBall));

        Button pauseBtn = CreateButton(canvasGO.transform, "暂停", new Vector2(450f, 400f), new UnityAction(gm.TogglePause));
        gm.pauseButton = pauseBtn;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string label, Vector2 anchoredPos, float fontSize)
    {
        GameObject go = new GameObject("Text_" + label);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(600f, 80f);
        rt.anchoredPosition = anchoredPos;

        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.font = GetDefaultTMPFont();
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.enableWordWrapping = false;
        return text;
    }

    private static Button CreateButton(Transform parent, string label, Vector2 anchoredPos, UnityAction onClick)
    {
        GameObject go = new GameObject("Button_" + label);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(240f, 80f);
        rt.anchoredPosition = anchoredPos;

        Image img = go.AddComponent<Image>();
        img.color = new Color(0.25f, 0.5f, 0.9f, 1f);

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        UnityEventTools.AddPersistentListener(btn.onClick, onClick);

        TextMeshProUGUI text = CreateText(go.transform, label, Vector2.zero, 30);
        text.color = Color.white;
        text.rectTransform.sizeDelta = new Vector2(240f, 80f);

        return btn;
    }

    private static void AddCalcModeButton(Button button, GameMode mode)
    {
        CalcModeButton cmb = button.gameObject.AddComponent<CalcModeButton>();
        cmb.mode = mode;
    }
    #endregion

    #region 资源生成
    private static Sprite GetOrCreateCircleSprite()
    {
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        if (existing != null) return existing;

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] px = new Color[size * size];
        float radius = size / 2f - 2f;
        Vector2 center = new Vector2((size - 1) / 2f, (size - 1) / 2f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                float a = Mathf.Clamp01(radius - d + 0.5f);
                px[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }
        tex.SetPixels(px);
        tex.Apply();

        string absDir = Path.Combine(Application.dataPath, "脚本", "Generated");
        Directory.CreateDirectory(absDir);
        File.WriteAllBytes(Path.Combine(absDir, "BallCircle.png"), tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.Refresh();
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(SpritePath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 128f;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
    }

    private static GameObject GetOrCreateBallPrefab(Sprite sprite)
    {
        GameObject ball = new GameObject("Ball");
        SpriteRenderer sr = ball.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Color.white;

        CircleCollider2D col = ball.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;

        BallController bc = ball.AddComponent<BallController>();

        GameObject textGO = new GameObject("NumberText");
        textGO.transform.SetParent(ball.transform, false);
        textGO.transform.localPosition = new Vector3(0f, 0f, -0.1f);
        TextMeshPro tm = textGO.AddComponent<TextMeshPro>();
        tm.text = "0";
        TMP_FontAsset font = GetDefaultTMPFont();
        if (font != null)
        {
            tm.font = font;
        }
        tm.fontSize = 5f;                      // 世界空间字号（约半个球体大小，可调）
        tm.alignment = TextAlignmentOptions.Center;
        tm.color = Color.black;

        // 挂载排序组件，暴露渲染顺序（避免黑字被白色球体盖住）
        MeshRendererSorting sorting = textGO.AddComponent<MeshRendererSorting>();
        sorting.sortingOrder = 5;
        sorting.Apply();

        bc.numberText = tm;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(ball, PrefabPath);
        Object.DestroyImmediate(ball);
        return prefab;
    }
    #endregion

    #region 工具
    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = path.Substring(0, path.LastIndexOf('/'));
        string name = path.Substring(path.LastIndexOf('/') + 1);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static TMP_FontAsset GetDefaultTMPFont()
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        if (font == null)
        {
            Debug.LogWarning("未找到 TMP 默认字体，请确认已导入 TMP Essentials（Window > TextMeshPro > Import TMP Essential Resources）");
        }
        return font;
    }

    #endregion
}
