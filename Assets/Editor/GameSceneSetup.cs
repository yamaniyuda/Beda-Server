// Jalankan dari Unity: menu Tools → Batu Gelinding → Buat Semua Scene
#if UNITY_EDITOR
using System.Reflection;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class GameSceneSetup
{
    static Font _fnt;
    static Font Fnt => _fnt != null ? _fnt : (_fnt = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));

    // ════════════════════════════════════════════════════════
    //  TAMBAH GAME UI KE SCENE YANG SEDANG DIBUKA
    // ════════════════════════════════════════════════════════
    [MenuItem("Tools/Batu Gelinding/Tambah Game UI ke Scene Ini")]
    public static void AddUIToCurrentScene()
    {
        // Cek apakah sudah ada GameUIManager di scene
        var existing = Object.FindFirstObjectByType<GameUIManager>();
        if (existing != null)
        {
            EditorUtility.DisplayDialog("Sudah Ada",
                "GameUIManager sudah ada di scene ini.\nHapus dulu jika ingin buat ulang.", "OK");
            return;
        }

        EnsureEventSystem();

        // Cek apakah sudah ada Canvas
        var existingCanvas = Object.FindFirstObjectByType<Canvas>();
        Canvas canvas;
        if (existingCanvas != null &&
            EditorUtility.DisplayDialog("Canvas Ditemukan",
                $"Scene ini sudah punya Canvas '{existingCanvas.gameObject.name}'.\n" +
                "Tambahkan UI ke canvas yang ada?", "Ya", "Buat Canvas Baru"))
        {
            canvas = existingCanvas;
        }
        else
        {
            canvas = CreateCanvas("UICanvas");
        }

        var root = canvas.transform;

        // ── PanelHUD ──
        var panelHUD = MakeStretchGO(root, "PanelHUD");

        var counterGO = new GameObject("Txt_Counter");
        counterGO.transform.SetParent(panelHUD.transform, false);
        var cRt = counterGO.AddComponent<RectTransform>();
        cRt.anchorMin = cRt.anchorMax = cRt.pivot = new Vector2(0.5f, 1f);
        cRt.sizeDelta = new Vector2(700, 100);
        cRt.anchoredPosition = new Vector2(0, -20);
        var cText = counterGO.AddComponent<Text>();
        cText.text = "Kumpulkan: 0 / 5"; cText.font = Fnt;
        cText.fontSize = 56; cText.fontStyle = FontStyle.Bold;
        cText.color = Color.white; cText.alignment = TextAnchor.MiddleCenter;
        counterGO.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.8f);

        var btnPauseGO = MakeButton(panelHUD.transform, "II", Vector2.zero, new Vector2(110, 110), new Color(0, 0, 0, 0.55f));
        var pRt = btnPauseGO.GetComponent<RectTransform>();
        pRt.anchorMin = pRt.anchorMax = pRt.pivot = new Vector2(0, 1);
        pRt.anchoredPosition = new Vector2(30, -40);

        // ── PanelPause ──
        var panelPause = MakePanel(root, "PanelPause", new Color(0f, 0f, 0f, 0.82f));
        MakeLabel(panelPause.transform, "PAUSE", 70, new Vector2(0, 300));
        var btnResume  = MakeButton(panelPause.transform, "LANJUT",     new Vector2(0,  120), new Vector2(400, 100), new Color(0.15f, 0.65f, 1f));
        var btnSettP   = MakeButton(panelPause.transform, "PENGATURAN", new Vector2(0,  -10), new Vector2(400, 100), new Color(0.2f,  0.5f,  0.8f));
        var btnRestart = MakeButton(panelPause.transform, "RESTART",    new Vector2(0, -140), new Vector2(400, 100), new Color(0.85f, 0.3f,  0.2f));
        var btnMenu    = MakeButton(panelPause.transform, "MENU UTAMA", new Vector2(0, -270), new Vector2(400, 100), new Color(0.4f,  0.4f,  0.4f));

        // ── PanelSettings ──
        var panelSettings = MakePanel(root, "PanelSettings", new Color(0.05f, 0.05f, 0.1f, 0.95f));
        MakeLabel(panelSettings.transform, "PENGATURAN",   65, new Vector2(0, 650));
        MakeLabel(panelSettings.transform, "MODE KONTROL", 42, new Vector2(0, 480));
        var btnGyro  = MakeButton(panelSettings.transform, "GYRO\n(Miringkan HP)",      new Vector2(-230, 330), new Vector2(380, 160), new Color(0.3f, 0.3f, 0.3f));
        var btnJoy   = MakeButton(panelSettings.transform, "JOYSTICK\n(Layar Sentuh)",  new Vector2( 230, 330), new Vector2(380, 160), new Color(0.3f, 0.3f, 0.3f));
        MakeLabel(panelSettings.transform, "Gyro = Portrait  |  Joystick = Landscape",  32, new Vector2(0, 180));
        var btnBackS = MakeButton(panelSettings.transform, "KEMBALI", new Vector2(0, -200), new Vector2(380, 100), new Color(0.4f, 0.4f, 0.4f));

        // ── PanelJoystick ──
        var panelJoystick = MakeStretchGO(root, "PanelJoystick");
        var (jLBg, jLHandle) = MakeJoystick(panelJoystick.transform, "L");
        var (jRBg, jRHandle) = MakeJoystick(panelJoystick.transform, "R");
        MakeJoyLabel(panelJoystick.transform, "GERAK",  new Vector2(0.18f, 0.18f));
        MakeJoyLabel(panelJoystick.transform, "KAMERA", new Vector2(0.82f, 0.18f));
        var btnJump = MakeButton(panelJoystick.transform, "JUMP", Vector2.zero, new Vector2(180, 180), new Color(0.2f, 0.6f, 0.2f, 0.85f));
        var jJumpRt = btnJump.GetComponent<RectTransform>();
        jJumpRt.anchorMin = jJumpRt.anchorMax = jJumpRt.pivot = new Vector2(1, 0);
        jJumpRt.anchoredPosition = new Vector2(-30, 30);
        jLBg.gameObject.SetActive(false);
        jRBg.gameObject.SetActive(false);

        // ── PanelWin ──
        var panelWin = MakePanel(root, "PanelWin", new Color(0f, 0f, 0f, 0.85f));
        var winLbl = MakeLabel(panelWin.transform, "LEVEL SELESAI!", 90, new Vector2(0, 200));
        winLbl.GetComponent<Text>().color = new Color(1f, 0.85f, 0f);
        var btnRestartW = MakeButton(panelWin.transform, "MAIN LAGI",  new Vector2(0,  -60), new Vector2(460, 120), new Color(0.15f, 0.75f, 0.3f));
        var btnMenuW    = MakeButton(panelWin.transform, "MENU UTAMA", new Vector2(0, -210), new Vector2(460, 120), new Color(0.2f,  0.5f,  0.8f));

        panelPause.SetActive(false);
        panelSettings.SetActive(false);
        panelJoystick.SetActive(false);
        panelWin.SetActive(false);

        // ── GameUIManager ──
        var uiGO = new GameObject("GameUIManager");
        var ui   = uiGO.AddComponent<GameUIManager>();
        SetRef(ui, "panelHUD",       panelHUD);
        SetRef(ui, "panelPause",     panelPause);
        SetRef(ui, "panelSettings",  panelSettings);
        SetRef(ui, "panelJoystick",  panelJoystick);
        SetRef(ui, "panelWin",       panelWin);
        SetRef(ui, "counterText",    cText);
        SetRef(ui, "btnGyro",        btnGyro.GetComponent<Button>());
        SetRef(ui, "btnJoystick",    btnJoy.GetComponent<Button>());
        SetRef(ui, "joyLBg",         jLBg);
        SetRef(ui, "joyLHandle",     jLHandle);
        SetRef(ui, "joyRBg",         jRBg);
        SetRef(ui, "joyRHandle",     jRHandle);

        Wire(btnPauseGO, ui, "PauseGame");
        Wire(btnResume,  ui, "ResumeGame");
        Wire(btnSettP,   ui, "ShowSettingsFromPause");
        Wire(btnRestart, ui, "RestartLevel");
        Wire(btnMenu,    ui, "BackToMenu");
        Wire(btnGyro,    ui, "OnSelectGyro");
        Wire(btnJoy,     ui, "OnSelectJoystick");
        Wire(btnBackS,   ui, "GoBackFromSettings");
        Wire(btnJump,    ui, "OnJumpPressed");
        Wire(btnRestartW, ui, "RestartLevel");
        Wire(btnMenuW,   ui, "BackToMenu");

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        EditorUtility.DisplayDialog("Berhasil!",
            "Game UI berhasil ditambahkan ke scene ini!\n\n" +
            "Jangan lupa:\n" +
            "• Simpan scene (Ctrl+S)\n" +
            "• Pastikan ada LevelManager di scene", "OK");
    }

    [MenuItem("Tools/Batu Gelinding/Buat Semua Scene")]
    public static void SetupAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        BuildMainMenuScene("Assets/Scenes/MainMenu.unity");
        BuildLevelScene("Assets/Scenes/Level1.unity", 1);
        BuildLevelScene("Assets/Scenes/Level2.unity", 2);
        BuildLevelScene("Assets/Scenes/Level3.unity", 3);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity",   true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2.unity",   true),
            new EditorBuildSettingsScene("Assets/Scenes/Level3.unity",   true),
        };

        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");

        EditorUtility.DisplayDialog("Berhasil!",
            "4 Scene dibuat & ditambahkan ke Build Settings:\n\n" +
            "  Scene 0 → MainMenu\n" +
            "  Scene 1 → Level1\n" +
            "  Scene 2 → Level2\n" +
            "  Scene 3 → Level3\n\n" +
            "Pindahkan GameObject game kamu (Player, Terrain, Camera)\nke Level1 melalui Hierarchy.",
            "OK");
    }

    // ════════════════════════════════════════════════════════
    //  MAIN MENU SCENE (Scene 0)
    // ════════════════════════════════════════════════════════
    static void BuildMainMenuScene(string path)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EnsureEventSystem();

        var canvas = CreateCanvas("UICanvas");
        var root   = canvas.transform;

        // ── Panels ──
        var panelMain     = MakePanel(root, "PanelMainMenu",    new Color(0f,    0f,    0f,    0.88f));
        var panelLevel    = MakePanel(root, "PanelLevelSelect", new Color(0f,    0f,    0f,    0.88f));
        var panelSettings = MakePanel(root, "PanelSettings",    new Color(0.05f, 0.05f, 0.1f,  0.95f));

        // ── PanelMainMenu ──
        MakeLabel(panelMain.transform, "BATU GELINDING", 80, new Vector2(0, 300));
        var btnMain = MakeButton(panelMain.transform, "MAIN",        new Vector2(0,   80), new Vector2(420, 120), new Color(0.15f, 0.75f, 0.3f));
        var btnSett = MakeButton(panelMain.transform, "PENGATURAN",  new Vector2(0,  -80), new Vector2(420, 100), new Color(0.2f,  0.5f,  0.8f));

        // ── PanelLevelSelect ──
        MakeLabel(panelLevel.transform, "PILIH LEVEL", 70, new Vector2(0, 550));
        var btnL1 = MakeButton(panelLevel.transform, "LEVEL 1",                    new Vector2(0,  200), new Vector2(500, 120), new Color(0.15f, 0.75f, 0.3f));
        MakeButtonDisabled(panelLevel.transform,     "LEVEL 2  (Segera Hadir)",    new Vector2(0,   40), new Vector2(500, 110));
        MakeButtonDisabled(panelLevel.transform,     "LEVEL 3  (Segera Hadir)",    new Vector2(0, -120), new Vector2(500, 110));
        var btnBack1 = MakeButton(panelLevel.transform, "KEMBALI",                 new Vector2(0, -350), new Vector2(380, 100), new Color(0.4f, 0.4f, 0.4f));

        // ── PanelSettings ──
        MakeLabel(panelSettings.transform, "PENGATURAN",   65, new Vector2(0, 650));
        MakeLabel(panelSettings.transform, "MODE KONTROL", 42, new Vector2(0, 480));
        var btnGyro = MakeButton(panelSettings.transform, "GYRO\n(Miringkan HP)",       new Vector2(-230, 330), new Vector2(380, 160), new Color(0.3f, 0.3f, 0.3f));
        var btnJoy  = MakeButton(panelSettings.transform, "JOYSTICK\n(Layar Sentuh)",   new Vector2( 230, 330), new Vector2(380, 160), new Color(0.3f, 0.3f, 0.3f));
        MakeLabel(panelSettings.transform, "Gyro = Portrait  |  Joystick = Landscape",  32, new Vector2(0, 180));
        var btnBackS = MakeButton(panelSettings.transform, "KEMBALI", new Vector2(0, -200), new Vector2(380, 100), new Color(0.4f, 0.4f, 0.4f));

        panelLevel.SetActive(false);
        panelSettings.SetActive(false);

        // ── MenuManager ──
        var mgrGO = new GameObject("MenuManager");
        var mgr   = mgrGO.AddComponent<MenuManager>();
        SetRef(mgr, "panelMainMenu",   panelMain);
        SetRef(mgr, "panelLevelSelect", panelLevel);
        SetRef(mgr, "panelSettings",   panelSettings);
        SetRef(mgr, "btnGyro",         btnGyro.GetComponent<Button>());
        SetRef(mgr, "btnJoystick",     btnJoy.GetComponent<Button>());

        // ── Wire buttons ──
        Wire(btnMain,  mgr, "ShowLevelSelect");
        Wire(btnSett,  mgr, "ShowSettingsFromMenu");
        Wire(btnL1,    mgr, "LoadLevel1");
        Wire(btnBack1, mgr, "ShowMainMenu");
        Wire(btnGyro,  mgr, "OnSelectGyro");
        Wire(btnJoy,   mgr, "OnSelectJoystick");
        Wire(btnBackS, mgr, "GoBackFromSettings");

        EditorSceneManager.SaveScene(scene, path);
        Debug.Log($"[SceneSetup] Saved: {path}");
    }

    // ════════════════════════════════════════════════════════
    //  LEVEL SCENE (Scene 1/2/3)
    // ════════════════════════════════════════════════════════
    static void BuildLevelScene(string path, int levelNum)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EnsureEventSystem();

        var canvas = CreateCanvas("UICanvas");
        var root   = canvas.transform;

        // ── PanelHUD ──
        var panelHUD = MakeStretchGO(root, "PanelHUD");

        var counterGO = new GameObject("Txt_Counter");
        counterGO.transform.SetParent(panelHUD.transform, false);
        var cRt = counterGO.AddComponent<RectTransform>();
        cRt.anchorMin = cRt.anchorMax = cRt.pivot = new Vector2(0.5f, 1f);
        cRt.sizeDelta = new Vector2(700, 100);
        cRt.anchoredPosition = new Vector2(0, -20);
        var cText = counterGO.AddComponent<Text>();
        cText.text = "Kumpulkan: 0 / 5"; cText.font = Fnt;
        cText.fontSize = 56; cText.fontStyle = FontStyle.Bold;
        cText.color = Color.white; cText.alignment = TextAnchor.MiddleCenter;
        counterGO.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.8f);

        var btnPauseGO = MakeButton(panelHUD.transform, "II", Vector2.zero, new Vector2(110, 110), new Color(0, 0, 0, 0.55f));
        var pRt = btnPauseGO.GetComponent<RectTransform>();
        pRt.anchorMin = pRt.anchorMax = pRt.pivot = new Vector2(0, 1);
        pRt.anchoredPosition = new Vector2(30, -40);

        // ── PanelPause ──
        var panelPause = MakePanel(root, "PanelPause", new Color(0f, 0f, 0f, 0.82f));
        MakeLabel(panelPause.transform, "PAUSE", 70, new Vector2(0, 300));
        var btnResume  = MakeButton(panelPause.transform, "LANJUT",     new Vector2(0,  120), new Vector2(400, 100), new Color(0.15f, 0.65f, 1f));
        var btnSettP   = MakeButton(panelPause.transform, "PENGATURAN", new Vector2(0,  -10), new Vector2(400, 100), new Color(0.2f,  0.5f,  0.8f));
        var btnRestart = MakeButton(panelPause.transform, "RESTART",    new Vector2(0, -140), new Vector2(400, 100), new Color(0.85f, 0.3f,  0.2f));
        var btnMenu    = MakeButton(panelPause.transform, "MENU UTAMA", new Vector2(0, -270), new Vector2(400, 100), new Color(0.4f,  0.4f,  0.4f));

        // ── PanelSettings (in level) ──
        var panelSettings = MakePanel(root, "PanelSettings", new Color(0.05f, 0.05f, 0.1f, 0.95f));
        MakeLabel(panelSettings.transform, "PENGATURAN",   65, new Vector2(0, 650));
        MakeLabel(panelSettings.transform, "MODE KONTROL", 42, new Vector2(0, 480));
        var btnGyro  = MakeButton(panelSettings.transform, "GYRO\n(Miringkan HP)",      new Vector2(-230, 330), new Vector2(380, 160), new Color(0.3f, 0.3f, 0.3f));
        var btnJoy   = MakeButton(panelSettings.transform, "JOYSTICK\n(Layar Sentuh)",  new Vector2( 230, 330), new Vector2(380, 160), new Color(0.3f, 0.3f, 0.3f));
        MakeLabel(panelSettings.transform, "Gyro = Portrait  |  Joystick = Landscape",  32, new Vector2(0, 180));
        var btnBackS = MakeButton(panelSettings.transform, "KEMBALI", new Vector2(0, -200), new Vector2(380, 100), new Color(0.4f, 0.4f, 0.4f));

        // ── PanelJoystick ──
        var panelJoystick = MakeStretchGO(root, "PanelJoystick");
        var (jLBg, jLHandle) = MakeJoystick(panelJoystick.transform, "L");
        var (jRBg, jRHandle) = MakeJoystick(panelJoystick.transform, "R");
        MakeJoyLabel(panelJoystick.transform, "GERAK",  new Vector2(0.18f, 0.18f));
        MakeJoyLabel(panelJoystick.transform, "KAMERA", new Vector2(0.82f, 0.18f));
        var btnJump = MakeButton(panelJoystick.transform, "JUMP", Vector2.zero, new Vector2(180, 180), new Color(0.2f, 0.6f, 0.2f, 0.85f));
        var jJumpRt = btnJump.GetComponent<RectTransform>();
        jJumpRt.anchorMin = jJumpRt.anchorMax = jJumpRt.pivot = new Vector2(1, 0);
        jJumpRt.anchoredPosition = new Vector2(-30, 30);
        jLBg.gameObject.SetActive(false);
        jRBg.gameObject.SetActive(false);

        // ── PanelWin ──
        var panelWin = MakePanel(root, "PanelWin", new Color(0f, 0f, 0f, 0.85f));
        var winLbl = MakeLabel(panelWin.transform, "LEVEL SELESAI!", 90, new Vector2(0, 200));
        winLbl.GetComponent<Text>().color = new Color(1f, 0.85f, 0f);
        var btnRestartW = MakeButton(panelWin.transform, "MAIN LAGI",  new Vector2(0,  -60), new Vector2(460, 120), new Color(0.15f, 0.75f, 0.3f));
        var btnMenuW    = MakeButton(panelWin.transform, "MENU UTAMA", new Vector2(0, -210), new Vector2(460, 120), new Color(0.2f,  0.5f,  0.8f));

        panelPause.SetActive(false);
        panelSettings.SetActive(false);
        panelJoystick.SetActive(false);
        panelWin.SetActive(false);

        // ── GameUIManager ──
        var uiGO = new GameObject("GameUIManager");
        var ui   = uiGO.AddComponent<GameUIManager>();
        SetRef(ui, "panelHUD",       panelHUD);
        SetRef(ui, "panelPause",     panelPause);
        SetRef(ui, "panelSettings",  panelSettings);
        SetRef(ui, "panelJoystick",  panelJoystick);
        SetRef(ui, "panelWin",       panelWin);
        SetRef(ui, "counterText",    cText);
        SetRef(ui, "btnGyro",        btnGyro.GetComponent<Button>());
        SetRef(ui, "btnJoystick",    btnJoy.GetComponent<Button>());
        SetRef(ui, "joyLBg",         jLBg);
        SetRef(ui, "joyLHandle",     jLHandle);
        SetRef(ui, "joyRBg",         jRBg);
        SetRef(ui, "joyRHandle",     jRHandle);

        // ── Wire buttons ──
        Wire(btnPauseGO, ui, "PauseGame");
        Wire(btnResume,  ui, "ResumeGame");
        Wire(btnSettP,   ui, "ShowSettingsFromPause");
        Wire(btnRestart, ui, "RestartLevel");
        Wire(btnMenu,    ui, "BackToMenu");
        Wire(btnGyro,    ui, "OnSelectGyro");
        Wire(btnJoy,     ui, "OnSelectJoystick");
        Wire(btnBackS,   ui, "GoBackFromSettings");
        Wire(btnJump,    ui, "OnJumpPressed");
        Wire(btnRestartW, ui, "RestartLevel");
        Wire(btnMenuW,   ui, "BackToMenu");

        EditorSceneManager.SaveScene(scene, path);
        Debug.Log($"[SceneSetup] Saved: {path}");
    }

    // ════════════════════════════════════════════════════════
    //  UI HELPERS
    // ════════════════════════════════════════════════════════
    static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
    }

    static Canvas CreateCanvas(string name)
    {
        var go     = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode    = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder  = 99;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode          = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution  = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight   = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    static GameObject MakeStretchGO(Transform parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return go;
    }

    static GameObject MakePanel(Transform parent, string name, Color bg)
    {
        var go = MakeStretchGO(parent, name);
        go.AddComponent<Image>().color = bg;
        return go;
    }

    static GameObject MakeLabel(Transform parent, string text, int fontSize, Vector2 pos)
    {
        var go = new GameObject("Lbl_" + text.Replace("\n", ""));
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(900, 140); rt.anchoredPosition = pos;
        var t = go.AddComponent<Text>();
        t.text = text; t.font = Fnt; t.fontSize = fontSize;
        t.fontStyle = FontStyle.Bold; t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter;
        return go;
    }

    static GameObject MakeButton(Transform parent, string label, Vector2 pos, Vector2 size, Color color)
    {
        var go = new GameObject("Btn_" + label.Replace("\n", ""));
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size; rt.anchoredPosition = pos;
        var img = go.AddComponent<Image>();
        img.color = color;
        var btn = go.AddComponent<Button>();
        var cb  = btn.colors;
        cb.pressedColor = new Color(color.r * 0.7f, color.g * 0.7f, color.b * 0.7f);
        btn.colors = cb;

        var tgo = new GameObject("Text");
        tgo.transform.SetParent(go.transform, false);
        var trt = tgo.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var t = tgo.AddComponent<Text>();
        t.text = label; t.font = Fnt; t.fontSize = 46;
        t.fontStyle = FontStyle.Bold; t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter;
        return go;
    }

    static void MakeButtonDisabled(Transform parent, string label, Vector2 pos, Vector2 size)
    {
        var go = new GameObject("Btn_Disabled");
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = size; rt.anchoredPosition = pos;
        go.AddComponent<Image>().color = new Color(0.22f, 0.22f, 0.22f);
        var tgo = new GameObject("Text");
        tgo.transform.SetParent(go.transform, false);
        var trt = tgo.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var t = tgo.AddComponent<Text>();
        t.text = label; t.font = Fnt; t.fontSize = 40;
        t.fontStyle = FontStyle.Bold;
        t.color = new Color(0.45f, 0.45f, 0.45f);
        t.alignment = TextAnchor.MiddleCenter;
    }

    static (RectTransform bg, RectTransform handle) MakeJoystick(Transform parent, string side)
    {
        const float r = 130f;
        var bg = new GameObject("Joy" + side + "Bg");
        bg.transform.SetParent(parent, false);
        var bgRt = bg.AddComponent<RectTransform>();
        bgRt.sizeDelta = new Vector2(r * 2, r * 2);
        bgRt.anchorMin = bgRt.anchorMax = bgRt.pivot = new Vector2(0.5f, 0.5f);
        bgRt.anchoredPosition = Vector2.zero;
        bg.AddComponent<Image>().color = new Color(1, 1, 1, 0.12f);

        var handle = new GameObject("Joy" + side + "Handle");
        handle.transform.SetParent(bg.transform, false);
        var hRt = handle.AddComponent<RectTransform>();
        hRt.sizeDelta = new Vector2(r * 0.72f, r * 0.72f);
        handle.AddComponent<Image>().color = new Color(1, 1, 1, 0.5f);
        return (bgRt, hRt);
    }

    static void MakeJoyLabel(Transform parent, string text, Vector2 anchor)
    {
        var go = new GameObject("JoyLbl_" + text);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.sizeDelta = new Vector2(220, 50);
        rt.anchoredPosition = Vector2.zero;
        var t = go.AddComponent<Text>();
        t.text = text; t.font = Fnt; t.fontSize = 32;
        t.fontStyle = FontStyle.Bold;
        t.color = new Color(1, 1, 1, 0.5f);
        t.alignment = TextAnchor.MiddleCenter;
    }

    // ── Assign serialized field via reflection ──────────────
    static void SetRef(MonoBehaviour target, string fieldName, Object value)
    {
        var so   = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);
        if (prop == null) { Debug.LogWarning($"[SceneSetup] Field not found: {fieldName}"); return; }
        prop.objectReferenceValue = value;
        so.ApplyModifiedProperties();
    }

    // ── Wire button OnClick via UnityEventTools ─────────────
    static void Wire(GameObject btnGO, MonoBehaviour target, string methodName)
    {
        var btn    = btnGO.GetComponent<Button>();
        if (btn == null) return;
        var method = target.GetType().GetMethod(methodName,
            BindingFlags.Public | BindingFlags.Instance);
        if (method == null) { Debug.LogWarning($"[SceneSetup] Method not found: {methodName}"); return; }
        var action = (UnityEngine.Events.UnityAction)
            System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), target, method);
        UnityEventTools.AddVoidPersistentListener(btn.onClick, action);
    }
}
#endif
