using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;

public static class SceneSetup
{
    static Sprite btnNormal, btnOver, popupBg;
    static Sprite[] xSprites = new Sprite[3];
    static Sprite[] oSprites = new Sprite[3];
    static TMP_FontAsset gameFont;

    static readonly Color BrownText = new Color(0.25f, 0.10f, 0.02f);
    static readonly Color WhiteText = Color.white;

    static void LoadAssets()
    {
        ForceSprite("Assets/Sprites/MyButtonNormal.psd");
        ForceSprite("Assets/Sprites/MyButtonOver.psd");
        ForceSprite("Assets/Sprites/genericPopup.psd");
        SliceXOSprites();

        btnNormal = Load<Sprite>("Assets/Sprites/MyButtonNormal.psd");
        btnOver   = Load<Sprite>("Assets/Sprites/MyButtonOver.psd");
        popupBg   = Load<Sprite>("Assets/Sprites/genericPopup.psd");

        gameFont = Load<TMP_FontAsset>(
            "Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Roboto-Bold SDF.asset");
    }

    static void SliceXOSprites()
    {
        string path = "Assets/Sprites/XO.psd";
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("[SceneSetup] XO.psd not found!"); return; }

        ti.textureType      = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.filterMode       = FilterMode.Bilinear;

        // 270x548 image: 2 cols x 3 rows
        int w = 135;
        int[] rowY = { 0, 183, 366 };
        int[] rowH = { 183, 183, 182 };

        var metas = new SpriteMetaData[6];
        for (int row = 0; row < 3; row++)
        {
            metas[row * 2 + 0] = new SpriteMetaData
                { name = $"XO_X{row}", rect = new Rect(0, rowY[row], w, rowH[row]),
                  pivot = new Vector2(0.5f, 0.5f), alignment = 9 };
            metas[row * 2 + 1] = new SpriteMetaData
                { name = $"XO_O{row}", rect = new Rect(w, rowY[row], w, rowH[row]),
                  pivot = new Vector2(0.5f, 0.5f), alignment = 9 };
        }
        ti.spritesheet = metas;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (!(asset is Sprite s)) continue;
            for (int i = 0; i < 3; i++)
            {
                if (s.name == $"XO_X{i}") xSprites[i] = s;
                if (s.name == $"XO_O{i}") oSprites[i] = s;
            }
        }
    }

    static void ForceSprite(string path)
    {
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) return;
        if (ti.textureType != TextureImporterType.Sprite)
        {
            ti.textureType  = TextureImporterType.Sprite;
            ti.spriteBorder = Vector4.zero;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
    }

    static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

    // ---------------------------------------------------------------
    [MenuItem("Tools/TicTacToe/1 - Build Play Scene")]
    public static void BuildPlayScene()
    {
        LoadAssets();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var canvas = MakeCanvas();
        var bg = MakeImage(canvas, "Background", new Color(0.07f, 0.07f, 0.13f), null);
        Stretch(bg);

        // ── GridContainer — always square, centered, constrained to shorter screen side ─
        var gridContainer = new GameObject("GridContainer");
        gridContainer.transform.SetParent(canvas.transform, false);
        var gcRt = gridContainer.AddComponent<RectTransform>();
        gcRt.anchorMin = gcRt.anchorMax = new Vector2(0.5f, 0.5f);
        gcRt.pivot     = new Vector2(0.5f, 0.5f);
        gcRt.sizeDelta = new Vector2(1080f, 1080f);
        gridContainer.AddComponent<SquareAspect>();

        // ── Tic-Tac-Toe grid lines (inside GridContainer) ──────────────────
        var lc = new Color(1f, 1f, 1f, 0.55f);
        GridLine(gridContainer, "LineV1", new Vector2(0.333f, 0f), new Vector2(0.333f, 1f), new Vector2(8f, 0f), lc);
        GridLine(gridContainer, "LineV2", new Vector2(0.667f, 0f), new Vector2(0.667f, 1f), new Vector2(8f, 0f), lc);
        GridLine(gridContainer, "LineH1", new Vector2(0f, 0.333f), new Vector2(1f, 0.333f), new Vector2(0f, 8f), lc);
        GridLine(gridContainer, "LineH2", new Vector2(0f, 0.667f), new Vector2(1f, 0.667f), new Vector2(0f, 8f), lc);

        // ── TIC / TAC / TOE labels (col, row — 0-based, top-left origin) ──────
        var ticLabel = MakeCellLabel(gridContainer, "TicLabel", "TIC", 0, 0);  // top-left
        var tacLabel = MakeCellLabel(gridContainer, "TacLabel", "TAC", 1, 1);  // centre
        var toeLabel = MakeCellLabel(gridContainer, "ToeLabel", "TOE", 2, 2);  // bottom-right

        // ── Menu buttons placed in the remaining cells ──────────────────────────
        var playBtn     = MakeCellMenuBtn(gridContainer, "PlayButton",     "PLAY",       1, 0); // top-centre
        var statsBtn    = MakeCellMenuBtn(gridContainer, "StatsButton",    "STATISTICS", 0, 1); // mid-left
        var settingsBtn = MakeCellMenuBtn(gridContainer, "SettingsButton", "SETTINGS",   2, 1); // mid-right
        var exitBtn     = MakeCellMenuBtn(gridContainer, "ExitButton",     "EXIT",       1, 2); // bot-centre

        // ── Theme Popup ───────────────────────────────────────────────────────
        var themePopup = MakeWidePopup(canvas, "ThemePopup");
        MakePopupTitle(themePopup, "ThemeTitle", "SELECT THEME", 40);

        // X theme buttons — 3 sprite options in a row, centered
        var (xBtn0, xFrame0) = MakeThemeSpriteBtn(themePopup, "XTheme_0", xSprites[0], -240, 140);
        var (xBtn1, xFrame1) = MakeThemeSpriteBtn(themePopup, "XTheme_1", xSprites[1],    0, 140);
        var (xBtn2, xFrame2) = MakeThemeSpriteBtn(themePopup, "XTheme_2", xSprites[2],  240, 140);

        // O theme buttons — 3 sprite options in a row, centered
        var (oBtn0, oFrame0) = MakeThemeSpriteBtn(themePopup, "OTheme_0", oSprites[0], -240, -60);
        var (oBtn1, oFrame1) = MakeThemeSpriteBtn(themePopup, "OTheme_1", oSprites[1],    0, -60);
        var (oBtn2, oFrame2) = MakeThemeSpriteBtn(themePopup, "OTheme_2", oSprites[2],  240, -60);

        // Divider line between rows
        var divLine = new GameObject("Divider");
        divLine.transform.SetParent(themePopup.transform, false);
        var dlRt = divLine.AddComponent<RectTransform>();
        dlRt.anchorMin = new Vector2(0.05f, 0.5f); dlRt.anchorMax = new Vector2(0.95f, 0.5f);
        dlRt.sizeDelta = new Vector2(0f, 3f);
        dlRt.anchoredPosition = new Vector2(0f, 70f);
        divLine.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.18f);

        // START GAME + CANCEL side by side
        var startBtn       = MakeButton(themePopup, "StartButton", "START GAME", new Vector2(-180, -260), new Vector2(310, 110));
        var themeCancelBtn = MakeButton(themePopup, "CancelBtn",   "CANCEL",     new Vector2( 180, -260), new Vector2(310, 110));

        // ── Stats Popup ───────────────────────────────────────────────────────
        var statsPopup = MakeWidePopup(canvas, "StatsPopup");
        MakePopupTitle(statsPopup, "StatsTitle", "STATISTICS", 38);
        var totalT = PlacedText(statsPopup, "TotalGamesText",  "Total Games: 0",      36, FontStyles.Normal, BrownText, 0,  200);
        var winsXT = PlacedText(statsPopup, "WinsXText",       "X wins: 0",           36, FontStyles.Normal, BrownText, 0,  110);
        var winsOT = PlacedText(statsPopup, "WinsOText",       "O wins: 0",           36, FontStyles.Normal, BrownText, 0,   20);
        var drawsT = PlacedText(statsPopup, "DrawsText",       "Draws: 0",            36, FontStyles.Normal, BrownText, 0,  -70);
        var avgT   = PlacedText(statsPopup, "AvgDurationText", "Avg Duration: 00:00", 36, FontStyles.Normal, BrownText, 0, -160);
        var resetBtn       = MakeButton(statsPopup, "ResetBtn",  "RESET", new Vector2(-150, -320), new Vector2(286, 109));
        var statsCancelBtn = MakeButton(statsPopup, "CancelBtn", "CLOSE", new Vector2( 150, -320), new Vector2(286, 109));

        // ── Settings Popup ────────────────────────────────────────────────────
        var settingsPopup = MakeWidePopup(canvas, "SettingsPopup");
        MakePopupTitle(settingsPopup, "SettingsTitle", "SETTINGS", 38);
        var musicToggle       = MakeToggle(settingsPopup, "MusicToggle", "Background Music", new Vector2(0,  80));
        var sfxToggle         = MakeToggle(settingsPopup, "SFXToggle",   "Sound Effects",    new Vector2(0, -10));
        var settingsCancelBtn = MakeButton(settingsPopup, "CancelBtn", "CLOSE", new Vector2(0, -180), new Vector2(266, 109));

        // ── Exit Popup ────────────────────────────────────────────────────
        var exitPopup  = MakeWidePopup(canvas, "ExitPopup");
        MakePopupTitle(exitPopup, "ExitTitle", "EXIT GAME", 38);
        var confirmBtn = MakeButton(exitPopup, "ConfirmBtn", "QUIT",   new Vector2(-150, 0), new Vector2(266, 109));
        var cancelBtn  = MakeButton(exitPopup, "CancelBtn",  "CANCEL", new Vector2( 150, 0), new Vector2(266, 109));

        themePopup.SetActive(false);
        statsPopup.SetActive(false);
        settingsPopup.SetActive(false);
        exitPopup.SetActive(false);

        // Wire MainMenuUI
        var ui = canvas.AddComponent<MainMenuUI>();
        var so = new SerializedObject(ui);
        SP(so, "playButton",          playBtn.GetComponent<Button>());
        SP(so, "statsButton",         statsBtn.GetComponent<Button>());
        SP(so, "settingsButton",      settingsBtn.GetComponent<Button>());
        SP(so, "exitButton",          exitBtn.GetComponent<Button>());
        SP(so, "themePopup",          themePopup);
        SP(so, "statsPopup",          statsPopup);
        SP(so, "settingsPopup",       settingsPopup);
        SP(so, "exitPopup",           exitPopup);
        SP(so, "totalGamesText",      totalT.GetComponent<TextMeshProUGUI>());
        SP(so, "winsXText",           winsXT.GetComponent<TextMeshProUGUI>());
        SP(so, "winsOText",           winsOT.GetComponent<TextMeshProUGUI>());
        SP(so, "drawsText",           drawsT.GetComponent<TextMeshProUGUI>());
        SP(so, "avgDurationText",     avgT.GetComponent<TextMeshProUGUI>());
        SP(so, "musicToggle",         musicToggle);
        SP(so, "sfxToggle",           sfxToggle);
        SP(so, "startButton",         startBtn.GetComponent<Button>());
        SP(so, "exitConfirmButton",   confirmBtn.GetComponent<Button>());
        SP(so, "exitCancelButton",    cancelBtn.GetComponent<Button>());
        SP(so, "themeCloseButton",    themeCancelBtn.GetComponent<Button>());
        SP(so, "statsCloseButton",    statsCancelBtn.GetComponent<Button>());
        SP(so, "settingsCloseButton", settingsCancelBtn.GetComponent<Button>());
        SP(so, "resetStatsButton",    resetBtn.GetComponent<Button>());
        // X theme buttons
        var xBtns    = so.FindProperty("xThemeBtns");     xBtns.arraySize    = 3;
        var xBorders = so.FindProperty("xThemeBorders");  xBorders.arraySize = 3;
        var oBtns    = so.FindProperty("oThemeBtns");     oBtns.arraySize    = 3;
        var oBorders = so.FindProperty("oThemeBorders");  oBorders.arraySize = 3;
        xBtns.GetArrayElementAtIndex(0).objectReferenceValue    = xBtn0;
        xBtns.GetArrayElementAtIndex(1).objectReferenceValue    = xBtn1;
        xBtns.GetArrayElementAtIndex(2).objectReferenceValue    = xBtn2;
        xBorders.GetArrayElementAtIndex(0).objectReferenceValue = xFrame0;
        xBorders.GetArrayElementAtIndex(1).objectReferenceValue = xFrame1;
        xBorders.GetArrayElementAtIndex(2).objectReferenceValue = xFrame2;
        oBtns.GetArrayElementAtIndex(0).objectReferenceValue    = oBtn0;
        oBtns.GetArrayElementAtIndex(1).objectReferenceValue    = oBtn1;
        oBtns.GetArrayElementAtIndex(2).objectReferenceValue    = oBtn2;
        oBorders.GetArrayElementAtIndex(0).objectReferenceValue = oFrame0;
        oBorders.GetArrayElementAtIndex(1).objectReferenceValue = oFrame1;
        oBorders.GetArrayElementAtIndex(2).objectReferenceValue = oFrame2;

        // Staggered reveal order: PLAY, TIC, SETTINGS, TAC, STATS, TOE, EXIT
        var seq = new GameObject[] { playBtn, ticLabel, settingsBtn, tacLabel, statsBtn, toeLabel, exitBtn };
        foreach (var go in seq)
        {
            var cg = go.AddComponent<CanvasGroup>();
            cg.alpha = 0f; cg.interactable = false; cg.blocksRaycasts = false;
        }
        var revProp = so.FindProperty("revealSequence");
        revProp.arraySize = 7;
        for (int i = 0; i < 7; i++)
            revProp.GetArrayElementAtIndex(i).objectReferenceValue = seq[i];

        so.ApplyModifiedProperties();

        SetupAudio();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/PlayScene.unity");
        Debug.Log("PlayScene built!");
    }

    // ---------------------------------------------------------------
    [MenuItem("Tools/TicTacToe/2 - Build Game Scene")]
    public static void BuildGameScene()
    {
        LoadAssets();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var canvas = MakeCanvas();
        var bg = MakeImage(canvas, "Background", new Color(0.07f, 0.07f, 0.13f), null);
        Stretch(bg);

        // ── HUD — fixed height, always pinned to top ──────────────────────
        var hud = new GameObject("HUD");
        hud.transform.SetParent(canvas.transform, false);
        var hudRt = hud.AddComponent<RectTransform>();
        hudRt.anchorMin = new Vector2(0f, 1f);
        hudRt.anchorMax = new Vector2(1f, 1f);
        hudRt.pivot     = new Vector2(0.5f, 1f);
        hudRt.offsetMin = new Vector2(0f, -160f);
        hudRt.offsetMax = new Vector2(0f,   0f);
        var hudBg = hud.AddComponent<Image>();
        hudBg.color = new Color(0.95f, 0.60f, 0.10f, 1f);
        hud.AddComponent<HudSizer>();

        // Turn counters — X left-centre, O right-centre
        var turnXText = MakeText(hud, "TurnXText", "X: 0", 40, FontStyles.Bold, BrownText);
        {
            var rt = turnXText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.30f, 0.05f);
            rt.anchorMax = new Vector2(0.49f, 0.95f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            turnXText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Midline;
        }

        var turnOText = MakeText(hud, "TurnOText", "O: 0", 40, FontStyles.Normal, BrownText);
        {
            var rt = turnOText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.51f, 0.05f);
            rt.anchorMax = new Vector2(0.70f, 0.95f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            turnOText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Midline;
        }

        // Timer — top-left
        var timerText = MakeText(hud, "TimerText", "00:00", 46, FontStyles.Bold, BrownText);
        {
            var rt = timerText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.01f, 0.05f);
            rt.anchorMax = new Vector2(0.30f, 0.95f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            timerText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.MidlineLeft;
        }

        // Underlines — pivot at left edge, grow via localScale.x
        var underlXGO = new GameObject("UnderlineX");
        underlXGO.transform.SetParent(hud.transform, false);
        var uxRt = underlXGO.AddComponent<RectTransform>();
        uxRt.anchorMin = new Vector2(0.348f, 0.12f);
        uxRt.anchorMax = new Vector2(0.442f, 0.16f);
        uxRt.offsetMin = uxRt.offsetMax = Vector2.zero;
        uxRt.pivot = new Vector2(0f, 0.5f);
        underlXGO.AddComponent<Image>().color = BrownText;
        underlXGO.transform.localScale = Vector3.one; // X starts active

        var underlOGO = new GameObject("UnderlineO");
        underlOGO.transform.SetParent(hud.transform, false);
        var uoRt = underlOGO.AddComponent<RectTransform>();
        uoRt.anchorMin = new Vector2(0.558f, 0.12f);
        uoRt.anchorMax = new Vector2(0.652f, 0.16f);
        uoRt.offsetMin = uoRt.offsetMax = Vector2.zero;
        uoRt.pivot = new Vector2(0f, 0.5f);
        underlOGO.AddComponent<Image>().color = BrownText;
        underlOGO.transform.localScale = new Vector3(0f, 1f, 1f); // O starts hidden

        // Settings button — top-right, fixed size via ButtonSizer
        var settingsHudBtn = MakeSmallButton(hud, "SettingsBtn", "=");
        {
            var rt = settingsHudBtn.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.94f, 0.5f);
            rt.pivot     = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(90f, 90f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var bs = settingsHudBtn.AddComponent<ButtonSizer>();
            bs.width = 90f; bs.height = 90f;
        }

        // ── GridArea — fills everything below HUD (HudSizer keeps this in sync at runtime) ──
        var gridArea = new GameObject("GridArea");
        gridArea.transform.SetParent(canvas.transform, false);
        var gaRt = gridArea.AddComponent<RectTransform>();
        gaRt.anchorMin = new Vector2(0f, 0f);
        gaRt.anchorMax = new Vector2(1f, 1f);
        gaRt.offsetMin = new Vector2(0f, 0f);
        gaRt.offsetMax = new Vector2(0f, -160f);

        // ── Grid — always square, centered inside GridArea ────────
        var grid = new GameObject("Grid");
        grid.transform.SetParent(gridArea.transform, false);
        var gridRt = grid.AddComponent<RectTransform>();
        gridRt.anchorMin = gridRt.anchorMax = new Vector2(0.5f, 0.5f);
        gridRt.pivot     = new Vector2(0.5f, 0.5f);
        gridRt.sizeDelta = new Vector2(800f, 800f);
        grid.AddComponent<SquareAspect>();
        var glg = grid.AddComponent<GridLayoutGroup>();
        glg.constraint      = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 3;
        glg.spacing         = new Vector2(10, 10);
        glg.cellSize        = new Vector2(310, 310);
        glg.childAlignment  = TextAnchor.MiddleCenter;
        grid.AddComponent<GridAutoSize>();

        var cells = new GameObject[9];
        for (int i = 0; i < 9; i++)
            cells[i] = MakeCellButton(grid, $"Cell_{i/3}_{i%3}");

        // ── Game Over Popup — NO close button, PLAY AGAIN + MAIN MENU side by side ──
        var gameOverPopup = MakeWidePopup(canvas, "GameOverPopup");
        MakePopupTitle(gameOverPopup, "TitleText", "GAME OVER", 40);
        PlacedText(gameOverPopup, "ResultText",   "Player 1 Wins!",  44, FontStyles.Bold,   BrownText, 0,  150);
        PlacedText(gameOverPopup, "DurationText", "Duration: 00:00", 30, FontStyles.Normal, BrownText, 0,   30);
        var retryBtn = MakeButton(gameOverPopup, "RetryButton", "PLAY AGAIN", new Vector2(-150, -180), new Vector2(292, 109));
        var exitBtn2 = MakeButton(gameOverPopup, "ExitButton",  "MAIN MENU",  new Vector2( 150, -180), new Vector2(292, 109));
        gameOverPopup.SetActive(false);

        // ── Settings Popup ─────────────────────────────────────────────────────
        var settingsPopup = MakeWidePopup(canvas, "SettingsPopup");
        MakePopupTitle(settingsPopup, "SettingsTitle", "SETTINGS", 38);
        var musicToggle2 = MakeToggle(settingsPopup, "MusicToggle", "Background Music", new Vector2(0,  80));
        var sfxToggle2   = MakeToggle(settingsPopup, "SFXToggle",   "Sound Effects",    new Vector2(0, -10));
        var closeSettBtn    = MakeButton(settingsPopup, "CloseBtn",    "CLOSE",      new Vector2( 150, -180), new Vector2(266, 109));
        var mainMenuSettBtn = MakeButton(settingsPopup, "MainMenuBtn", "MAIN MENU",  new Vector2(-150, -180), new Vector2(266, 109));
        settingsPopup.SetActive(false);

        // Wire GameBoard
        var gb = canvas.AddComponent<GameBoard>();
        var so = new SerializedObject(gb);
        SP(so, "timerText",            timerText.GetComponent<TextMeshProUGUI>());
        SP(so, "turnXText",            turnXText.GetComponent<TextMeshProUGUI>());
        SP(so, "turnOText",            turnOText.GetComponent<TextMeshProUGUI>());
        SP(so, "underlineX",           uxRt);
        SP(so, "underlineO",           uoRt);
        SP(so, "settingsButton",       settingsHudBtn.GetComponent<Button>());
        SP(so, "gameOverPopup",        gameOverPopup);
        SP(so, "resultText",           gameOverPopup.transform.Find("ResultText").GetComponent<TextMeshProUGUI>());
        SP(so, "durationText",         gameOverPopup.transform.Find("DurationText").GetComponent<TextMeshProUGUI>());
        SP(so, "retryButton",          retryBtn.GetComponent<Button>());
        SP(so, "exitButton",           exitBtn2.GetComponent<Button>());
        SP(so, "settingsPopup",             settingsPopup);
        SP(so, "musicToggle",               musicToggle2);
        SP(so, "sfxToggle",                 sfxToggle2);
        SP(so, "closeSettingsButton",        closeSettBtn.GetComponent<Button>());
        SP(so, "mainMenuFromSettingsButton", mainMenuSettBtn.GetComponent<Button>());

        var xSprProp = so.FindProperty("xSprites");
        var oSprProp = so.FindProperty("oSprites");
        xSprProp.arraySize = 3; oSprProp.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            xSprProp.GetArrayElementAtIndex(i).objectReferenceValue = xSprites[i];
            oSprProp.GetArrayElementAtIndex(i).objectReferenceValue = oSprites[i];
        }

        var cellsProp = so.FindProperty("cells");
        cellsProp.arraySize = 9;
        for (int i = 0; i < 9; i++)
            cellsProp.GetArrayElementAtIndex(i).objectReferenceValue = cells[i].GetComponent<GridCell>();

        // ── StrikeAnimator ──────────────────────────────────────────────────
        var strikeGO = new GameObject("StrikeAnimator");
        strikeGO.transform.SetParent(canvas.transform, false);
        var strikeRt = strikeGO.AddComponent<RectTransform>();
        strikeRt.anchorMin = Vector2.zero; strikeRt.anchorMax = Vector2.one;
        strikeRt.offsetMin = strikeRt.offsetMax = Vector2.zero;
        var sa = strikeGO.AddComponent<StrikeAnimator>();
        var saSo = new SerializedObject(sa);
        saSo.FindProperty("flareSprite").objectReferenceValue = Load<Sprite>("Assets/Sprites/flare.png");
        var partProp = saSo.FindProperty("particleSprites");
        partProp.arraySize = 4;
        for (int i = 0; i < 4; i++)
            partProp.GetArrayElementAtIndex(i).objectReferenceValue = Load<Sprite>($"Assets/Sprites/particle{i+1}.png");
        saSo.ApplyModifiedProperties();
        SP(so, "strikeAnimator", sa);

        so.ApplyModifiedProperties();

        SetupAudio();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameScene.unity");
        Debug.Log("GameScene built!");
    }

    [MenuItem("Tools/TicTacToe/3 - Add To Build Settings")]
    public static void AddToBuild()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/PlayScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true)
        };
        Debug.Log("Build settings updated!");
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------

    static GameObject MakeCanvas()
    {
        var go = new GameObject("Canvas");
        var c  = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        var cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1080, 1920);
        cs.matchWidthOrHeight  = 0.5f;
        cs.screenMatchMode     = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        go.AddComponent<GraphicRaycaster>();
        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        return go;
    }

    static GameObject MakeImage(GameObject parent, string name, Color color, Sprite sprite)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<RectTransform>();
        var img = go.AddComponent<Image>();
        img.color = color;
        if (sprite) { img.sprite = sprite; img.type = Image.Type.Simple; }
        return go;
    }

    static GameObject MakeText(GameObject parent, string name, string text, int size,
                                FontStyles style = FontStyles.Normal, Color? col = null)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(900, 90);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = size;
        tmp.fontStyle = style;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color     = col ?? BrownText;
        if (gameFont) tmp.font = gameFont;
        return go;
    }

    static GameObject PlacedText(GameObject parent, string name, string text, int size,
                                  FontStyles style, Color col, float x, float y)
    {
        var go = MakeText(parent, name, text, size, style, col);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(x, y);
        return go;
    }

    // Full-width menu button — anchor-based height, fixed pixel width centered
    static GameObject MakeMenuButton(GameObject parent, string name, string label, float anchorY)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, anchorY);
        rt.anchorMax        = new Vector2(0.5f, anchorY);
        rt.sizeDelta        = new Vector2(700, 120);
        rt.anchoredPosition = Vector2.zero;

        var img = go.AddComponent<Image>();
        if (btnNormal) { img.sprite = btnNormal; img.type = Image.Type.Simple; img.color = Color.white; }
        else img.color = new Color(0.2f, 0.6f, 0.2f);

        var btn = go.AddComponent<Button>();
        if (btnOver)
        {
            btn.transition = Selectable.Transition.SpriteSwap;
            var ss = btn.spriteState;
            ss.highlightedSprite = btnOver;
            ss.pressedSprite     = btnOver;
            btn.spriteState = ss;
        }

        var txt = new GameObject("Label"); txt.transform.SetParent(go.transform, false);
        var trt = txt.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var tmp = txt.AddComponent<TextMeshProUGUI>();
        tmp.text = label; tmp.fontSize = 44; tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 1f, 1f, 1f); // white
        if (gameFont) tmp.font = gameFont;
        return go;
    }

    // Popup / general button
    static GameObject MakeButton(GameObject parent, string name, string label,
                                  Vector2 anchoredPos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta        = size;
        rt.anchoredPosition = anchoredPos;

        var img = go.AddComponent<Image>();
        if (btnNormal) { img.sprite = btnNormal; img.type = Image.Type.Simple; img.color = Color.white; }
        else img.color = new Color(0.2f, 0.5f, 0.2f);

        var btn = go.AddComponent<Button>();
        if (btnOver)
        {
            btn.transition = Selectable.Transition.SpriteSwap;
            var ss = btn.spriteState;
            ss.highlightedSprite = btnOver;
            ss.pressedSprite     = btnOver;
            btn.spriteState = ss;
        }

        var txt = new GameObject("Label"); txt.transform.SetParent(go.transform, false);
        var trt = txt.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var tmp = txt.AddComponent<TextMeshProUGUI>();
        tmp.text = label; tmp.fontSize = 34; tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 1f, 1f, 1f); // white
        if (gameFont) tmp.font = gameFont;
        return go;
    }

    static GameObject MakeSmallButton(GameObject parent, string name, string label)
    {
        var go = MakeButton(parent, name, label, Vector2.zero, new Vector2(80, 80));
        var le = go.AddComponent<LayoutElement>();
        le.preferredWidth = 80; le.preferredHeight = 80; le.flexibleWidth = 0;
        // small HUD button — white text
        go.transform.Find("Label").GetComponent<TextMeshProUGUI>().color = new Color(1f, 1f, 1f, 1f);
        return go;
    }

    // Grid decorative line: use extraSize.x>0 for vertical lines, .y>0 for horizontal
    static void GridLine(GameObject parent, string name, Vector2 aMin, Vector2 aMax, Vector2 extraSize, Color col)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        rt.sizeDelta = extraSize;
        go.AddComponent<Image>().color = col;
    }

    // Large italic label centred in a grid cell (col/row 0-based, top-left origin)
    static GameObject MakeCellLabel(GameObject parent, string name, string text, int col, int row)
    {
        float cw = 1f / 3f, ch = 1f / 3f;
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(col * cw + cw * 0.5f, 1f - (row * ch + ch * 0.5f));
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(340f, 280f);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = 120f;
        tmp.fontStyle = FontStyles.Bold | FontStyles.Italic;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color     = new Color(0.82f, 0.76f, 0.58f, 1f); // darker beige
        if (gameFont) tmp.font = gameFont;
        return go;
    }

    // Menu button centred in a grid cell
    static GameObject MakeCellMenuBtn(GameObject parent, string name, string label, int col, int row)
    {
        float cw = 1f / 3f, ch = 1f / 3f;
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(col * cw + cw * 0.5f, 1f - (row * ch + ch * 0.5f));
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(290f, 115f);

        var img = go.AddComponent<Image>();
        if (btnNormal) { img.sprite = btnNormal; img.type = Image.Type.Simple; img.color = Color.white; }
        else img.color = new Color(0.2f, 0.6f, 0.2f);

        var btn = go.AddComponent<Button>();
        if (btnOver)
        {
            btn.transition = Selectable.Transition.SpriteSwap;
            var ss = btn.spriteState;
            ss.highlightedSprite = btnOver; ss.pressedSprite = btnOver;
            btn.spriteState = ss;
        }

        var txt = new GameObject("Label"); txt.transform.SetParent(go.transform, false);
        var trt = txt.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var tmp = txt.AddComponent<TextMeshProUGUI>();
        tmp.text = label; tmp.fontSize = 42; tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.96f, 0.93f, 0.82f, 1f); // light beige
        if (gameFont) tmp.font = gameFont;
        return go;
    }

    // Theme card — just XO sprites, no text label
    static (Button btn, Image frame) MakeThemeCard(GameObject parent, string name,
                                                    Sprite xSpr, Sprite oSpr, int index, float y)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta        = new Vector2(850, 150);
        rt.anchoredPosition = new Vector2(0, y);

        var bgImg = go.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.08f, 0.05f, 0.85f);

        var btn = go.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;

        // Gold border = selected, dim = unselected
        var frameGO = new GameObject("SelectionFrame");
        frameGO.transform.SetParent(go.transform, false);
        var frt = frameGO.AddComponent<RectTransform>();
        frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
        frt.offsetMin = new Vector2(-5, -5); frt.offsetMax = new Vector2(5, 5);
        var frameImg = frameGO.AddComponent<Image>();
        frameImg.color = (index == 0)
            ? new Color(1f, 0.85f, 0.1f, 1f)
            : new Color(1f, 1f, 1f, 0.12f);

        // X icon — left side, big
        var xGO = new GameObject("XIcon"); xGO.transform.SetParent(go.transform, false);
        var xrt = xGO.AddComponent<RectTransform>();
        xrt.anchorMin = new Vector2(0.1f, 0.1f); xrt.anchorMax = new Vector2(0.42f, 0.9f);
        xrt.offsetMin = xrt.offsetMax = Vector2.zero;
        var xImg = xGO.AddComponent<Image>();
        if (xSpr) { xImg.sprite = xSpr; xImg.type = Image.Type.Simple; xImg.preserveAspect = true; }

        // O icon — right side, big
        var oGO = new GameObject("OIcon"); oGO.transform.SetParent(go.transform, false);
        var ort = oGO.AddComponent<RectTransform>();
        ort.anchorMin = new Vector2(0.58f, 0.1f); ort.anchorMax = new Vector2(0.9f, 0.9f);
        ort.offsetMin = ort.offsetMax = Vector2.zero;
        var oImg = oGO.AddComponent<Image>();
        if (oSpr) { oImg.sprite = oSpr; oImg.type = Image.Type.Simple; oImg.preserveAspect = true; }

        return (btn, frameImg);
    }

    // Single sprite option button for X or O theme selection
    static (Button btn, Image border) MakeThemeSpriteBtn(GameObject parent, string name,
                                                         Sprite spr, float x, float y)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta        = new Vector2(160f, 160f);
        rt.anchoredPosition = new Vector2(x, y);

        // Dark background (rounded sprite applied at runtime)
        var bgImg = go.AddComponent<Image>();
        bgImg.color = new Color(0.12f, 0.09f, 0.06f, 0.90f);

        var btn = go.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;

        // Icon
        var iconGO = new GameObject("Icon");
        iconGO.transform.SetParent(go.transform, false);
        var irt = iconGO.AddComponent<RectTransform>();
        irt.anchorMin = new Vector2(0.1f, 0.1f);
        irt.anchorMax = new Vector2(0.9f, 0.9f);
        irt.offsetMin = irt.offsetMax = Vector2.zero;
        var iconImg = iconGO.AddComponent<Image>();
        if (spr) { iconImg.sprite = spr; iconImg.type = Image.Type.Simple; iconImg.preserveAspect = true; }
        else iconImg.color = new Color(0f, 0f, 0f, 0f);

        // Border outline Image — beige, disabled by default; rounded sprite applied at runtime
        var borderGO = new GameObject("Border");
        borderGO.transform.SetParent(go.transform, false);
        var brt = borderGO.AddComponent<RectTransform>();
        brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
        brt.offsetMin = new Vector2(-4, -4); brt.offsetMax = new Vector2(4, 4);
        var borderImg = borderGO.AddComponent<Image>();
        borderImg.color   = new Color(0.95f, 0.91f, 0.78f, 1f); // light beige
        borderImg.enabled = false;

        return (btn, borderImg);
    }

    static GameObject MakeCellButton(GameObject parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<RectTransform>();

        var img = go.AddComponent<Image>();
        img.color = new Color(0.15f, 0.15f, 0.28f);
        go.AddComponent<Button>();

        // Sprite icon — center-pinned so it's always perfectly centered
        var icon = new GameObject("Icon"); icon.transform.SetParent(go.transform, false);
        var irt = icon.AddComponent<RectTransform>();
        irt.anchorMin = new Vector2(0.5f, 0.5f);
        irt.anchorMax = new Vector2(0.5f, 0.5f);
        irt.sizeDelta = new Vector2(260, 260);
        irt.anchoredPosition = Vector2.zero;
        var iconImg = icon.AddComponent<Image>();
        iconImg.type = Image.Type.Simple;
        iconImg.preserveAspect = true;
        iconImg.color = Color.white;
        iconImg.enabled = false;

        // Text fallback
        var iconTxtGO = new GameObject("IconText"); iconTxtGO.transform.SetParent(go.transform, false);
        var itrt = iconTxtGO.AddComponent<RectTransform>();
        itrt.anchorMin = new Vector2(0.5f, 0.5f);
        itrt.anchorMax = new Vector2(0.5f, 0.5f);
        itrt.sizeDelta = new Vector2(270, 270);
        itrt.anchoredPosition = Vector2.zero;
        var itmp = iconTxtGO.AddComponent<TextMeshProUGUI>();
        itmp.text = ""; itmp.fontSize = 0; itmp.fontStyle = FontStyles.Bold;
        itmp.enableAutoSizing = true;
        itmp.fontSizeMin = 60; itmp.fontSizeMax = 180;
        itmp.alignment = TextAlignmentOptions.Center;
        itmp.color = new Color(0.95f, 0.88f, 0.55f);
        if (gameFont) itmp.font = gameFont;
        itmp.enabled = false;

        var cell = go.AddComponent<GridCell>();
        var cso = new SerializedObject(cell);
        cso.FindProperty("button").objectReferenceValue    = go.GetComponent<Button>();
        cso.FindProperty("iconImage").objectReferenceValue = iconImg;
        cso.FindProperty("iconText").objectReferenceValue  = itmp;
        cso.ApplyModifiedProperties();

        return go;
    }

    // Standard popup — centered, 90% wide, 70% tall
    static GameObject MakePopup(GameObject parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.05f, 0.15f);
        rt.anchorMax = new Vector2(0.95f, 0.85f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var img = go.AddComponent<Image>();
        if (popupBg) { img.sprite = popupBg; img.type = Image.Type.Simple; img.color = Color.white; }
        else img.color = new Color(0.1f, 0.1f, 0.2f, 0.97f);
        return go;
    }

    // Popup — center-anchored + PopupSizer for responsive sizing
    static GameObject MakeWidePopup(GameObject parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot     = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1020f, 1750f);
        var img = go.AddComponent<Image>();
        if (popupBg) { img.sprite = popupBg; img.type = Image.Type.Simple; img.color = Color.white; }
        else img.color = new Color(0.1f, 0.1f, 0.2f, 0.97f);
        go.AddComponent<PopupSizer>();
        return go;
    }

    // Title anchored to popup's top edge + fixed pixel offset — always same distance from top
    static void MakePopupTitle(GameObject popup, string name, string text, int size)
    {
        var go = MakeText(popup, name, text, size, FontStyles.Bold, BrownText);
        var rt = go.GetComponent<RectTransform>();
        // Anchor to top-centre of parent
        rt.anchorMin = new Vector2(0.05f, 1f);
        rt.anchorMax = new Vector2(0.95f, 1f);
        rt.pivot     = new Vector2(0.5f, 1f);
        // offsetMax.y = 0  → flush with top edge; shift down by topPad pixels
        const float topPad    = 16f;   // px from top of popup to top of text
        const float textHeight = 80f;  // px tall
        rt.offsetMin = new Vector2(0f, -(topPad + textHeight));
        rt.offsetMax = new Vector2(0f, -topPad);
    }

    static Toggle MakeToggle(GameObject parent, string name, string label, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(520, 65); rt.anchoredPosition = pos;
        var toggle = go.AddComponent<Toggle>();

        var bg = new GameObject("Background"); bg.transform.SetParent(go.transform, false);
        var bgrt = bg.AddComponent<RectTransform>();
        bgrt.sizeDelta = new Vector2(65, 65); bgrt.anchoredPosition = new Vector2(-215, 0);
        var bgImg = bg.AddComponent<Image>(); bgImg.color = Color.gray;
        toggle.targetGraphic = bgImg;

        var check = new GameObject("Checkmark"); check.transform.SetParent(bg.transform, false);
        var crt = check.AddComponent<RectTransform>();
        crt.anchorMin = Vector2.zero; crt.anchorMax = Vector2.one;
        crt.offsetMin = crt.offsetMax = Vector2.zero;
        var checkImg = check.AddComponent<Image>(); checkImg.color = Color.green;
        toggle.graphic = checkImg;

        var txt = new GameObject("Label"); txt.transform.SetParent(go.transform, false);
        var trt = txt.AddComponent<RectTransform>();
        trt.sizeDelta = new Vector2(400, 65); trt.anchoredPosition = new Vector2(65, 0);
        var tmp = txt.AddComponent<TextMeshProUGUI>();
        tmp.text = label; tmp.fontSize = 34; tmp.alignment = TextAlignmentOptions.Left;
        tmp.color = BrownText;
        if (gameFont) tmp.font = gameFont;
        return toggle;
    }

    static void SetupAudio()
    {
        var amGO = new GameObject("AudioManager");
        var am = amGO.AddComponent<AudioManager>();
        var so = new SerializedObject(am);
        SP(so, "musicClip", Load<AudioClip>("Assets/Audio/music.wav"));
        SP(so, "clickClip", Load<AudioClip>("Assets/Audio/click1.wav"));
        SP(so, "placeClip", Load<AudioClip>("Assets/Audio/click2.wav"));
        SP(so, "winClip",   Load<AudioClip>("Assets/Audio/woosh.wav"));
        SP(so, "popupClip", Load<AudioClip>("Assets/Audio/pop.wav"));
        so.ApplyModifiedProperties();
        new GameObject("GameManager").AddComponent<GameManager>();
        new GameObject("StatisticsManager").AddComponent<StatisticsManager>();
    }

    static void Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static void Anchors(GameObject go, float x0, float y0, float x1, float y1)
    {
        var rt = go.GetComponent<RectTransform>();
        if (rt == null) rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(x0, y0); rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static void SP(SerializedObject so, string name, Object val)
    {
        var p = so.FindProperty(name);
        if (p != null) p.objectReferenceValue = val;
        else Debug.LogWarning($"[SceneSetup] '{name}' not found on {so.targetObject?.GetType().Name}");
    }
}
