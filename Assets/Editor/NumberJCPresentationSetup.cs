using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class NumberJCPresentationSetup
{
    private static readonly Color Ink = new Color(0.13f, 0.27f, 0.2f);
    private static readonly Color Green = new Color(0.22f, 0.53f, 0.33f);
    private static readonly Color Cream = new Color(1f, 0.98f, 0.9f);
    private static Sprite panelSprite;
    private static TMP_FontAsset font;
    private static TMP_FontAsset numberFont;

    [MenuItem("Tools/NumberJC/优化全部界面")]
    public static void ApplyAll()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Initialize();
        ConfigureBall();
        BuildStart();
        BuildLevelChoose();
        BuildGame();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/StartScene.unity");
        Debug.Log("NumberJC：小球比例与全部界面已更新。");
    }

    public static void BuildAndVerify()
    {
        ApplyAll();
        string[] arguments = Environment.GetCommandLineArgs();
        int directoryIndex = Array.IndexOf(arguments, "-numberJCPreviewDir");
        string directory = directoryIndex >= 0 && directoryIndex + 1 < arguments.Length
            ? arguments[directoryIndex + 1] : "Temp/PresentationPreviews";
        Directory.CreateDirectory(directory);
        foreach (string sceneName in new[] { "StartScene", "LevelChooseScene", "GameScene" })
        {
            EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity");
            if (sceneName == "LevelChooseScene")
            {
                LevelButton template = UnityEngine.Object.FindObjectOfType<LevelButton>();
                for (int levelId = 1; levelId <= 50; levelId++)
                {
                    LevelButton item = levelId == 1 ? template : UnityEngine.Object.Instantiate(template, template.transform.parent);
                    item.levelId = levelId;
                    item.UpdateLevelIdText();
                    bool completed = levelId <= 6;
                    bool unlocked = levelId <= 7;
                    item.GetComponent<Image>().color = !unlocked ? new Color(0.85f, 0.89f, 0.85f) :
                        completed ? new Color(0.78f, 0.93f, 0.79f) : new Color(1f, 0.83f, 0.36f);
                    item.statusText.text = !unlocked ? "未解锁" : completed ? "已完成" : "开始";
                }
            }
            if (sceneName == "GameScene")
            {
                foreach (UIConmonController popup in UnityEngine.Object.FindObjectsOfType<UIConmonController>()) popup.CloseCanvas();
                GameManager manager = UnityEngine.Object.FindObjectOfType<GameManager>();
                manager.currentLevel = 14;
                manager.targetNumber = 16;
                manager.targetScore = 1;
                manager.UpdateUI();
            }
            Render(directory, sceneName, 540, 960);
            Render(directory, sceneName + "-tall", 540, 1200);
            Render(directory, sceneName + "-compact", 600, 900);
            if (sceneName == "GameScene")
            {
                NextUIController complete = UnityEngine.Object.FindObjectOfType<NextUIController>();
                complete.uiConmonController.OpenCanvas();
                Render(directory, "Completed", 540, 960);
                complete.uiConmonController.CloseCanvas();
                PauseUIController pause = UnityEngine.Object.FindObjectOfType<PauseUIController>();
                pause.pausePanel.OpenCanvas();
                Render(directory, "Paused", 540, 960);
            }
        }
        EditorSceneManager.OpenScene("Assets/Scenes/StartScene.unity");
        Debug.Log("NumberJC：界面预览已生成到 " + directory);
    }

    private static void Initialize()
    {
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath("5dafb2c0b7a7cfc4685564bc7cbf150c"));
        numberFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath("8f586378b4e144a9851e7b34d9b748ee"));
        if (font == null || numberFont == null) throw new InvalidOperationException("找不到界面字体。");
        const string path = "Assets/Resources/Presentation";
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets/Resources", "Presentation");
        string texturePath = path + "/RoundedPanel.png";
        Texture2D texture = new Texture2D(96, 96, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[96 * 96];
        for (int pixelY = 0; pixelY < 96; pixelY++)
        {
            for (int pixelX = 0; pixelX < 96; pixelX++)
            {
                float distance = Vector2.Distance(new Vector2(pixelX, pixelY),
                    new Vector2(Mathf.Clamp(pixelX, 24, 71), Mathf.Clamp(pixelY, 24, 71)));
                pixels[pixelY * 96 + pixelX] = new Color(1f, 1f, 1f, Mathf.Clamp01(24f - distance));
            }
        }
        texture.SetPixels(pixels);
        texture.Apply();
        File.WriteAllBytes(texturePath, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(texturePath);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(texturePath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spriteBorder = new Vector4(26, 26, 26, 26);
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
    }

    private static void ConfigureBall()
    {
        const string path = "Assets/预制体/Ball.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            BallController ball = root.GetComponent<BallController>();
            root.transform.localScale = Vector3.one * 0.34f;
            ball.color1 = new Color(0.78f, 1f, 0.68f);
            ball.color2 = new Color(0.7f, 0.88f, 1f);
            ball.fallbackSprite = Sprite("Assets/素材图片/草莓.png");
            root.GetComponent<SpriteRenderer>().sprite = ball.fallbackSprite;
            Rigidbody2D body = root.GetComponent<Rigidbody2D>();
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            TextMeshPro label = ball.numberText;
            label.font = numberFont;
            label.fontSharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Presentation/FruitNumber.mat");
            label.color = Color.white;
            label.extraPadding = true;
            label.UpdateMeshPadding();
            label.fontStyle = FontStyles.Bold;
            label.enableAutoSizing = true;
            label.fontSizeMin = 1;
            label.fontSizeMax = 14;
            label.enableWordWrapping = false;
            label.alignment = TextAlignmentOptions.Center;
            label.rectTransform.sizeDelta = new Vector2(1.6f, 1.2f);
            label.transform.localPosition = Vector3.zero;
            label.margin = Vector4.zero;
            Transform previousBadge = root.transform.Find("NumberBadge");
            if (previousBadge != null) UnityEngine.Object.DestroyImmediate(previousBadge.gameObject);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void BuildStart()
    {
        OpenAndRemove("StartScene", "StartCanvas");
        Canvas canvas = CreateCanvas("StartCanvas");
        Background(canvas.transform, "Assets/素材图片/fruit-math-quest-start-bg.png");
        RectTransform safe = SafeRoot(canvas.transform);
        RectTransform footer = Panel("StartFooter", safe, new Color(1f, 0.98f, 0.9f, 0.96f));
        Anchored(footer, new Vector2(0.5f, 0f), new Vector2(920, 270), new Vector2(0, 210));
        Text("StartHint", footer, "动动脑筋，让数字开花", 34, Ink, new Vector2(0, 76), new Vector2(820, 52));
        Button start = CreateIconButton("StartButton", footer, "开始游戏", "icon-back", new Vector2(0, -12), new Vector2(800, 118), true);
        Text("StartRule", footer, "选择两个水果  ·  加法 / 整除  ·  达成目标", 24, Ink, new Vector2(0, -104), new Vector2(860, 40));
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }

    private static void BuildLevelChoose()
    {
        OpenAndRemove("LevelChooseScene", "ChooseCanvas");
        Canvas canvas = CreateCanvas("ChooseCanvas");
        Background(canvas.transform, "Assets/素材图片/fruit-number-level-select-bg-mobile-road.png");
        RectTransform safe = SafeRoot(canvas.transform);
        RectTransform header = Panel("ChooseHeader", safe, Cream);
        Anchored(header, new Vector2(0.5f, 1f), new Vector2(984, 210), new Vector2(0, -154));
        Text("ChooseTitle", header, "选择关卡", 62, Ink, new Vector2(0, 32), new Vector2(820, 80));
        Text("ChooseHint", header, "点亮数字，开启下一段冒险", 28, Ink, new Vector2(0, -48), new Vector2(860, 44));
        RectTransform card = Panel("LevelCard", safe, new Color(1f, 0.98f, 0.9f, 0.94f));
        Stretch(card, new Vector2(48, 190), new Vector2(-48, -292));
        RectTransform scrollRoot = Rect("Scroll View", card);
        Stretch(scrollRoot, new Vector2(14, 18), new Vector2(-14, -18));
        ScrollRect scroll = scrollRoot.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 42;
        RectTransform viewport = Rect("Viewport", scrollRoot);
        Stretch(viewport, Vector2.zero, new Vector2(-22, 0));
        viewport.gameObject.AddComponent<RectMask2D>();
        RectTransform content = Rect("Content", viewport);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = Vector2.one;
        content.pivot = new Vector2(0.5f, 1);
        content.sizeDelta = Vector2.zero;
        GridLayoutGroup grid = content.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(210, 210);
        grid.spacing = new Vector2(20, 24);
        grid.padding = new RectOffset(14, 14, 20, 24);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 4;
        grid.childAlignment = TextAnchor.UpperCenter;
        ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;
        scroll.viewport = viewport;
        RectTransform track = Panel("ScrollTrack", scrollRoot, new Color(0.8f, 0.85f, 0.75f));
        track.anchorMin = new Vector2(1, 0);
        track.anchorMax = Vector2.one;
        track.offsetMin = new Vector2(-10, 12);
        track.offsetMax = new Vector2(0, -12);
        RectTransform handle = Panel("Handle", track, Green);
        Stretch(handle, Vector2.zero, Vector2.zero);
        Scrollbar bar = track.gameObject.AddComponent<Scrollbar>();
        bar.handleRect = handle;
        bar.targetGraphic = handle.GetComponent<Image>();
        bar.direction = Scrollbar.Direction.BottomToTop;
        scroll.verticalScrollbar = bar;
        Button template = CreateButton("LevelButton", content, "1", Vector2.zero, new Vector2(210, 210), Cream);
        TextMeshProUGUI number = template.GetComponentInChildren<TextMeshProUGUI>();
        number.font = numberFont;
        number.fontSize = 76;
        number.fontSizeMax = 76;
        number.color = Ink;
        Anchored(number.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(180, 100), new Vector2(0, 24));
        TextMeshProUGUI status = Text("StatusText", template.transform, "开始", 26, Ink, new Vector2(0, -55), new Vector2(180, 44));
        LevelButton level = template.gameObject.AddComponent<LevelButton>();
        level.levelIdText = number;
        level.statusText = status;
        Text("UnlockHint", safe, "完成当前关卡，即可解锁下一关", 26, Cream, new Vector2(0, 0), new Vector2(900, 44));
        RectTransform hint = safe.Find("UnlockHint") as RectTransform;
        Anchored(hint, new Vector2(0.5f, 0), new Vector2(900, 44), new Vector2(0, 155));
        Button back = CreateIconButton("HomeButton", safe, "返回首页", "icon-back", new Vector2(0, 82), new Vector2(420, 96));
        Anchored((RectTransform)back.transform, new Vector2(0.5f, 0), new Vector2(420, 96), new Vector2(0, 82));
        SceneController scenes = UnityEngine.Object.FindObjectOfType<SceneController>();
        UnityEventTools.AddStringPersistentListener(back.onClick, scenes.LoadSceneByName, "StartScene");
        LevelController controller = UnityEngine.Object.FindObjectOfType<LevelController>();
        SerializedObject serialized = new SerializedObject(controller);
        serialized.FindProperty("levelButtonPrefab").objectReferenceValue = null;
        serialized.FindProperty("levelButtonParent").objectReferenceValue = content;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }

    private static void BuildGame()
    {
        OpenAndRemove("GameScene", "GameCanvas", "GameBackground", "NextCanvas", "PauseCanvas", "BasicMap", "GameplayWorld");
        GameManager manager = UnityEngine.Object.FindObjectOfType<GameManager>();
        LevelController levels = UnityEngine.Object.FindObjectOfType<LevelController>();
        Canvas canvas = CreateCanvas("GameCanvas");
        Canvas backdrop = CreateCanvas("GameBackground", -10);
        backdrop.renderMode = RenderMode.ScreenSpaceCamera;
        backdrop.worldCamera = Camera.main;
        backdrop.planeDistance = 20;
        Background(backdrop.transform, "Assets/素材图片/fruit-math-quest-gameplay-bg.png");
        RectTransform backdropSafe = SafeRoot(backdrop.transform);
        RectTransform boardVisual = Panel("BoardBackground", backdropSafe, new Color(1f, 0.99f, 0.94f, 0.96f));
        Stretch(boardVisual, new Vector2(48, 356), new Vector2(-48, -580));
        boardVisual.GetComponent<Image>().raycastTarget = false;
        RectTransform safe = SafeRoot(canvas.transform);
        RectTransform header = Panel("LevelTextBG", safe, Cream);
        Anchored(header, new Vector2(0.5f, 1), new Vector2(984, 132), new Vector2(0, -108));
        manager.levelText = Text("LevelLabel", header, "关卡 1", 58, Ink, Vector2.zero, new Vector2(900, 92));
        Button back = CreateIconButton("BackButton", safe, "选关", "icon-back", Vector2.zero, new Vector2(164, 144));
        Anchored((RectTransform)back.transform, new Vector2(0.5f, 1), new Vector2(164, 144), new Vector2(-344, -250));
        Button pause = CreateIconButton("PauseButton", safe, "暂停", "icon-pause", Vector2.zero, new Vector2(164, 144));
        Anchored((RectTransform)pause.transform, new Vector2(0.5f, 1), new Vector2(164, 144), new Vector2(0, -250));
        UnityEventTools.AddPersistentListener(pause.onClick, manager.TogglePause);
        manager.pauseButton = pause;
        Button reset = CreateIconButton("ReSetButton", safe, "重置", "icon-reset", Vector2.zero, new Vector2(164, 144));
        Anchored((RectTransform)reset.transform, new Vector2(0.5f, 1), new Vector2(164, 144), new Vector2(344, -250));
        RectTransform target = Panel("TargetBG", safe, Cream);
        Anchored(target, new Vector2(0.5f, 1), new Vector2(984, 180), new Vector2(0, -452));
        manager.targetNumberText = Text("TargetLabel", target, "目标数字：3", 62, Ink, new Vector2(0, 30), new Vector2(900, 90));
        manager.scoreText = Text("ScoreLabel", target, "当前分数：0/1", 30, Ink, new Vector2(0, -48), new Vector2(900, 48));
        RectTransform board = Panel("PlayArea", safe, Color.clear);
        Stretch(board, new Vector2(48, 356), new Vector2(-48, -580));
        board.GetComponent<Image>().raycastTarget = false;
        Shadow outline = boardVisual.gameObject.AddComponent<Shadow>();
        outline.effectColor = new Color(0.16f, 0.34f, 0.24f, 0.2f);
        outline.effectDistance = new Vector2(0, -10);
        Text("PlayHint", board, "选择两个水果，合成目标数字", 27, new Color(0.4f, 0.52f, 0.4f), Vector2.zero, new Vector2(850, 50));
        Anchored(board.Find("PlayHint") as RectTransform, new Vector2(0.5f, 1), new Vector2(850, 50), new Vector2(0, -50));
        RectTransform controls = Panel("Controls", safe, Cream);
        Anchored(controls, new Vector2(0.5f, 0), new Vector2(984, 272), new Vector2(0, 174));
        manager.modeText = Text("ModeLabel", controls, "当前模式：加法", 29, Ink, new Vector2(0, 106), new Vector2(880, 42));
        Button add = CreateIconButton("SumButton", controls, null, "icon-plus", new Vector2(-230, -8), new Vector2(220, 164));
        UnityEventTools.AddPersistentListener(add.onClick, manager.SetAddMode);
        StyleMode(add, GameMode.Add);
        Button divide = CreateIconButton("CutButton", controls, null, "icon-divide", new Vector2(230, -8), new Vector2(220, 164));
        UnityEventTools.AddPersistentListener(divide.onClick, manager.SetDivideMode);
        StyleMode(divide, GameMode.Divide);
        Text("DivideHint", controls, "除法按点击顺序计算，结果须为整数", 24, Ink, new Vector2(0, -112), new Vector2(900, 36));
        GameObject world = new GameObject("GameplayWorld");
        GameplayLayout layout = world.AddComponent<GameplayLayout>();
        layout.gameCamera = Camera.main;
        layout.playArea = board;
        GameObject spawnRoot = new GameObject("FruitSpawner");
        spawnRoot.transform.SetParent(world.transform);
        SpawnController spawner = spawnRoot.AddComponent<SpawnController>();
        spawner.ballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/预制体/Ball.prefab").GetComponent<BallController>();
        GameObject balls = new GameObject("Balls");
        balls.transform.SetParent(world.transform);
        spawner.spawnParent = balls.transform;
        spawner.spawnInterval = 0.35f;
        layout.spawner = spawner;
        layout.leftWall = Wall(world.transform, "LeftWall");
        layout.rightWall = Wall(world.transform, "RightWall");
        layout.floor = Wall(world.transform, "Floor");
        layout.ceiling = Wall(world.transform, "Ceiling");
        RectTransform completedCard;
        UIConmonController completed = Popup("NextCanvas", "挑战成功", "你又收获了一个新数字！", out completedCard);
        Button next = CreateIconButton("NextButton", completedCard, "下一关", "icon-back", new Vector2(0, -50), new Vector2(660, 112), true);
        Button choose = CreateIconButton("ChooseButton", completedCard, "返回选关", "icon-back", new Vector2(0, -194), new Vector2(660, 100));
        UnityEventTools.AddPersistentListener(choose.onClick, levels.LoadLevelChooseScene);
        NextUIController nextUI = completed.gameObject.AddComponent<NextUIController>();
        nextUI.uiConmonController = completed;
        nextUI.summaryText = completedCard.Find("Summary").GetComponent<TextMeshProUGUI>();
        nextUI.nextButtonText = next.GetComponentInChildren<TextMeshProUGUI>();
        RectTransform pausedCard;
        UIConmonController paused = Popup("PauseCanvas", "休息一下", "准备好了，就继续数字冒险吧", out pausedCard);
        Button resume = CreateIconButton("ResumeButton", pausedCard, "继续游戏", "icon-back", new Vector2(0, -50), new Vector2(660, 112), true);
        UnityEventTools.AddPersistentListener(resume.onClick, manager.ResumeGame);
        Button leave = CreateIconButton("LeaveButton", pausedCard, "返回选关", "icon-back", new Vector2(0, -194), new Vector2(660, 100));
        UnityEventTools.AddPersistentListener(leave.onClick, levels.LoadLevelChooseScene);
        PauseUIController pauseUI = paused.gameObject.AddComponent<PauseUIController>();
        pauseUI.pausePanel = paused;
        manager.pendingSpawnQueue.Clear();
        manager.currentScore = 0;
        manager.currentLevel = 1;
        manager.currentMode = GameMode.Add;
        EditorUtility.SetDirty(manager);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }

    private static void StyleMode(Button button, GameMode mode)
    {
        CalcModeButton style = button.gameObject.AddComponent<CalcModeButton>();
        style.mode = mode;
        style.color0 = Cream;
        style.color1 = new Color(1f, 0.84f, 0.35f);
        button.GetComponent<Image>().color = mode == GameMode.Add ? style.color1 : style.color0;
    }

    private static UIConmonController Popup(string name, string title, string summary, out RectTransform card)
    {
        Canvas canvas = CreateCanvas(name, 20);
        RectTransform shade = Panel("Dimmer", canvas.transform, new Color(0.05f, 0.14f, 0.1f, 0.62f));
        shade.GetComponent<Image>().sprite = null;
        Stretch(shade, Vector2.zero, Vector2.zero);
        RectTransform safe = SafeRoot(canvas.transform);
        card = Panel("Card", safe, Cream);
        Anchored(card, new Vector2(0.5f, 0.5f), new Vector2(880, 700), Vector2.zero);
        Text("Title", card, title, 68, Green, new Vector2(0, 216), new Vector2(800, 110));
        Text("Summary", card, summary, 30, Ink, new Vector2(0, 110), new Vector2(780, 90));
        UIConmonController controller = canvas.gameObject.AddComponent<UIConmonController>();
        SerializedObject serialized = new SerializedObject(controller);
        serialized.FindProperty("openOnStart").boolValue = false;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        controller.CloseCanvas();
        return controller;
    }

    private static BoxCollider2D Wall(Transform parent, string name)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent);
        return root.AddComponent<BoxCollider2D>();
    }

    private static void OpenAndRemove(string sceneName, params string[] names)
    {
        EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity");
        foreach (string name in names)
        {
            GameObject root = GameObject.Find(name);
            if (root != null) UnityEngine.Object.DestroyImmediate(root);
        }
    }

    private static Canvas CreateCanvas(string name, int order = 0)
    {
        GameObject root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0;
        return canvas;
    }

    private static RectTransform SafeRoot(Transform parent)
    {
        RectTransform root = Rect("SafeArea", parent);
        Stretch(root, Vector2.zero, Vector2.zero);
        root.gameObject.AddComponent<SafeAreaLayout>();
        return root;
    }

    private static void Background(Transform parent, string path)
    {
        RectTransform root = Rect("Background", parent);
        Stretch(root, Vector2.zero, Vector2.zero);
        Image image = root.gameObject.AddComponent<Image>();
        image.sprite = Sprite(path);
        image.raycastTarget = false;
        AspectRatioFitter aspect = root.gameObject.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        aspect.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
    }

    private static Sprite Sprite(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static RectTransform Rect(string name, Transform parent)
    {
        RectTransform root = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(parent, false);
        return root;
    }

    private static RectTransform Panel(string name, Transform parent, Color color)
    {
        RectTransform root = Rect(name, parent);
        Image image = root.gameObject.AddComponent<Image>();
        image.sprite = panelSprite;
        image.type = Image.Type.Sliced;
        image.color = color;
        return root;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, string value, float size, Color color, Vector2 position, Vector2 dimensions)
    {
        RectTransform root = Rect(name, parent);
        Anchored(root, new Vector2(0.5f, 0.5f), dimensions, position);
        TextMeshProUGUI text = root.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.enableAutoSizing = true;
        text.fontSizeMin = size * 0.75f;
        text.fontSizeMax = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = false;
        text.raycastTarget = false;
        text.margin = Vector4.zero;
        return text;
    }

    private static Button CreateButton(string name, Transform parent, string label, Vector2 position, Vector2 dimensions, Color color)
    {
        RectTransform root = Panel(name, parent, color);
        Anchored(root, new Vector2(0.5f, 0.5f), dimensions, position);
        Button button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = root.GetComponent<Image>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.96f, 0.84f);
        colors.pressedColor = new Color(0.8f, 0.9f, 0.78f);
        colors.disabledColor = Color.white;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        TextMeshProUGUI text = Text("Label", root, label, 42, Cream, Vector2.zero, dimensions - new Vector2(40, 16));
        text.fontStyle = FontStyles.Bold;
        return button;
    }

    private static Button CreateIconButton(string name, Transform parent, string label, string iconName, Vector2 position, Vector2 dimensions, bool flip = false)
    {
        RectTransform root = Panel(name, parent, Cream);
        Anchored(root, new Vector2(0.5f, 0.5f), dimensions, position);
        Shadow shadow = root.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0.08f, 0.32f, 0.16f, 0.4f);
        shadow.effectDistance = new Vector2(0, -7);
        Outline border = root.gameObject.AddComponent<Outline>();
        border.effectColor = new Color(0.13f, 0.4f, 0.2f, 0.6f);
        border.effectDistance = new Vector2(2, -2);
        Button button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = root.GetComponent<Image>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.94f, 0.7f);
        colors.pressedColor = new Color(0.86f, 0.91f, 0.7f);
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        bool horizontal = dimensions.x > dimensions.y * 2;
        float iconSize = dimensions.y - (horizontal ? 12 : 4);
        RectTransform icon = Rect("Icon", root);
        Anchored(icon, new Vector2(0.5f, 0.5f), new Vector2(iconSize, iconSize), horizontal ? new Vector2(-dimensions.x * 0.32f, 0) : Vector2.zero);
        Image image = icon.gameObject.AddComponent<Image>();
        image.sprite = Sprite("Assets/素材图片/按钮/" + iconName + ".png");
        image.preserveAspect = true;
        image.raycastTarget = false;
        if (flip) icon.localScale = new Vector3(-1, 1, 1);
        if (!string.IsNullOrEmpty(label))
        {
            TextMeshProUGUI caption = Text("Label", root, label, horizontal ? 42 : 26, Ink,
                horizontal ? new Vector2(44, 0) : new Vector2(0, -dimensions.y * 0.5f - 23),
                horizontal ? new Vector2(dimensions.x * 0.67f, dimensions.y - 16) : new Vector2(220, 42));
            caption.fontStyle = FontStyles.Bold;
        }
        return button;
    }

    private static void Anchored(RectTransform root, Vector2 anchor, Vector2 dimensions, Vector2 position)
    {
        root.anchorMin = anchor;
        root.anchorMax = anchor;
        root.pivot = new Vector2(0.5f, 0.5f);
        root.sizeDelta = dimensions;
        root.anchoredPosition = position;
    }

    private static void Stretch(RectTransform root, Vector2 minimum, Vector2 maximum)
    {
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = minimum;
        root.offsetMax = maximum;
    }

    private static void Render(string directory, string name, int width, int height)
    {
        Camera camera = Camera.main;
        RenderTexture target = new RenderTexture(width, height, 24);
        camera.targetTexture = target;
        camera.aspect = (float)width / height;
        camera.orthographicSize = 2.85f / camera.aspect;
        Canvas[] canvases = UnityEngine.Object.FindObjectsOfType<Canvas>();
        foreach (Canvas canvas in canvases)
        {
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = canvas.name == "GameBackground" ? 20 : 1;
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.enabled = false;
                canvas.scaleFactor = width / 1080f;
            }
        }
        foreach (SafeAreaLayout safe in UnityEngine.Object.FindObjectsOfType<SafeAreaLayout>()) Stretch((RectTransform)safe.transform, Vector2.zero, Vector2.zero);
        Canvas.ForceUpdateCanvases();
        camera.Render();
        Canvas.ForceUpdateCanvases();
        foreach (ScrollRect scroll in UnityEngine.Object.FindObjectsOfType<ScrollRect>())
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
            scroll.verticalNormalizedPosition = 1;
        }
        GameplayLayout gameplay = UnityEngine.Object.FindObjectOfType<GameplayLayout>();
        if (gameplay != null)
        {
            gameplay.RefreshLayout();
            GameObject existing = GameObject.Find("PreviewBalls");
            if (existing != null) UnityEngine.Object.DestroyImmediate(existing);
            GameObject samples = new GameObject("PreviewBalls");
            int[] numbers = { 1, 3, 8, 16, 60 };
            for (int index = 0; index < numbers.Length; index++)
            {
                BallController ball = UnityEngine.Object.Instantiate(gameplay.spawner.ballPrefab, samples.transform);
                ball.SetNumber(numbers[index]);
                ball.numberText.ForceMeshUpdate();
                float diameter = ball.GetComponent<SpriteRenderer>().bounds.size.x;
                ball.transform.position = new Vector3(-1.9f + index * 0.95f, gameplay.floor.transform.position.y + diameter * 0.5f + 0.18f, 0);
                ball.GetComponent<Rigidbody2D>().simulated = false;
                if (diameter < 0.7f || diameter > 1.1f) throw new InvalidOperationException("小球尺寸超出预期范围。");
            }
        }
        Canvas.ForceUpdateCanvases();
        camera.Render();
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        Texture2D capture = new Texture2D(width, height, TextureFormat.RGB24, false);
        capture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        capture.Apply();
        File.WriteAllBytes(Path.Combine(directory, name + ".png"), capture.EncodeToPNG());
        RenderTexture.active = previous;
        camera.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(capture);
        UnityEngine.Object.DestroyImmediate(target);
    }
}
