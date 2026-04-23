using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    public Button playButton;
    public Button statsButton;
    public Button settingsButton;
    public Button exitButton;

    [Header("Popups")]
    public GameObject themePopup;
    public GameObject statsPopup;
    public GameObject settingsPopup;
    public GameObject exitPopup;

    [Header("Stats Popup Fields")]
    public TextMeshProUGUI totalGamesText;
    public TextMeshProUGUI winsXText;
    public TextMeshProUGUI winsOText;
    public TextMeshProUGUI drawsText;
    public TextMeshProUGUI avgDurationText;

    [Header("Settings Popup Fields")]
    public Toggle musicToggle;
    public Toggle sfxToggle;

    [Header("Theme Popup Fields")]
    public Button startButton;

    [Header("Theme Selection")]
    public Button[]     xThemeBtns    = new Button[3];
    public Button[]     oThemeBtns    = new Button[3];
    public Image[]       xThemeBorders = new Image[3];
    public Image[]       oThemeBorders = new Image[3];

    [Header("Close/Cancel Buttons")]
    public Button exitConfirmButton;
    public Button exitCancelButton;
    public Button themeCloseButton;
    public Button statsCloseButton;
    public Button settingsCloseButton;

    [Header("Stats Extra")]
    public Button resetStatsButton;

    [Header("Reveal Sequence")]
    public GameObject[] revealSequence;  // order: PLAY, TIC, SETTINGS, TAC, STATS, TOE, EXIT

    private void Start()
    {
        // Setup manager singletons
        EnsureManager<GameManager>("GameManager");
        EnsureManager<AudioManager>("AudioManager");
        EnsureManager<StatisticsManager>("StatisticsManager");

        playButton?.onClick.AddListener(() => { OpenPopup(themePopup); UpdateThemeFrames(); });
        statsButton?.onClick.AddListener(OpenStats);
        settingsButton?.onClick.AddListener(OpenSettings);
        exitButton?.onClick.AddListener(() => OpenPopup(exitPopup));
        startButton?.onClick.AddListener(StartGame);
        exitConfirmButton?.onClick.AddListener(ConfirmExit);
        exitCancelButton?.onClick.AddListener(() => { AudioManager.Instance?.PlayClick(); CloseAll(); });
        themeCloseButton?.onClick.AddListener(() => { AudioManager.Instance?.PlayClick(); CloseAll(); });
        statsCloseButton?.onClick.AddListener(() => { AudioManager.Instance?.PlayClick(); CloseAll(); });
        settingsCloseButton?.onClick.AddListener(() => { AudioManager.Instance?.PlayClick(); CloseAll(); });
        resetStatsButton?.onClick.AddListener(ResetStats);
        for (int i = 0; i < 3; i++)
        {
            int xi = i;
            xThemeBtns[xi]?.onClick.AddListener(() => SelectXTheme(xi));
            oThemeBtns[xi]?.onClick.AddListener(() => SelectOTheme(xi));
        }
        SelectXTheme(0);
        SelectOTheme(0);
        // Apply rounded corner sprites
        var outlineSpr = MakeRoundedOutlineSprite(64, 10f, 5f);
        var bgSpr      = MakeRoundedFilledSprite(64, 10f);
        for (int i = 0; i < 3; i++)
        {
            if (xThemeBtns[i]) { var img = xThemeBtns[i].GetComponent<Image>(); if (img) { img.sprite = bgSpr; img.type = Image.Type.Simple; } }
            if (oThemeBtns[i]) { var img = oThemeBtns[i].GetComponent<Image>(); if (img) { img.sprite = bgSpr; img.type = Image.Type.Simple; } }
            if (xThemeBorders[i]) { xThemeBorders[i].sprite = outlineSpr; xThemeBorders[i].type = Image.Type.Simple; }
            if (oThemeBorders[i]) { oThemeBorders[i].sprite = outlineSpr; oThemeBorders[i].type = Image.Type.Simple; }
        }
        CloseAll();
        StartCoroutine(RevealMenu());
    }

    private void EnsureManager<T>(string goName) where T : MonoBehaviour
    {
        if (FindFirstObjectByType<T>() == null)
            new GameObject(goName).AddComponent<T>();
    }

    private void OpenPopup(GameObject popup)
    {
        if (popup == null) return;
        AudioManager.Instance?.PlayClick();
        CloseAll();
        popup.SetActive(true);
        AudioManager.Instance?.PlayPopup();
        StartCoroutine(PopupIn(popup));
    }

    private void OpenStats()
    {
        if (statsPopup == null) return;
        var sm = StatisticsManager.Instance;
        if (sm != null)
        {
            if (totalGamesText) totalGamesText.text = $"Total Games: {sm.TotalGames}";
            if (winsXText)      winsXText.text      = $"X wins: {sm.WinsX}";
            if (winsOText)      winsOText.text      = $"O wins: {sm.WinsO}";
            if (drawsText)      drawsText.text      = $"Draws: {sm.Draws}";
            float avg = sm.AvgDuration;
            if (avgDurationText) avgDurationText.text = $"Avg Duration: {(int)(avg/60):00}:{(int)(avg%60):00}";
        }
        OpenPopup(statsPopup);
    }

    private void OpenSettings()
    {
        if (AudioManager.Instance != null)
        {
            if (musicToggle) { musicToggle.isOn = AudioManager.Instance.MusicEnabled; musicToggle.onValueChanged.RemoveAllListeners(); musicToggle.onValueChanged.AddListener(v => AudioManager.Instance.MusicEnabled = v); }
            if (sfxToggle)   { sfxToggle.isOn   = AudioManager.Instance.SfxEnabled;   sfxToggle.onValueChanged.RemoveAllListeners();   sfxToggle.onValueChanged.AddListener(v => AudioManager.Instance.SfxEnabled = v); }
        }
        OpenPopup(settingsPopup);
    }

    private void StartGame()
    {
        AudioManager.Instance?.PlayClick();
        GameManager.Instance?.StartGame();
    }

    public void SelectXTheme(int index)
    {
        if (GameManager.Instance != null) { GameManager.Instance.SelectedThemeX = index; GameManager.Instance.SelectedTheme = index; }
        UpdateThemeFrames();
    }

    public void SelectOTheme(int index)
    {
        if (GameManager.Instance != null) GameManager.Instance.SelectedThemeO = index;
        UpdateThemeFrames();
    }

    // kept for backward compat
    public void SelectTheme(int index) => SelectXTheme(index);

    private void UpdateThemeFrames()
    {
        int tx = GameManager.Instance?.SelectedThemeX ?? 0;
        int to = GameManager.Instance?.SelectedThemeO ?? 0;
        for (int i = 0; i < 3; i++)
        {
            if (xThemeBorders[i]) xThemeBorders[i].enabled = (i == tx);
            if (oThemeBorders[i]) oThemeBorders[i].enabled = (i == to);
        }
    }

    public void ResetStats()
    {
        StatisticsManager.Instance?.ResetAll();
        AudioManager.Instance?.PlayClick();
        if (totalGamesText)  totalGamesText.text  = "Total Games: 0";
        if (winsXText)       winsXText.text       = "X wins: 0";
        if (winsOText)       winsOText.text       = "O wins: 0";
        if (drawsText)       drawsText.text       = "Draws: 0";
        if (avgDurationText) avgDurationText.text = "Avg Duration: 00:00";
    }

    // ── rounded sprite helpers ────────────────────────────────────────────────
    static float RoundedRectSDF(float px, float py, float size, float r)
    {
        float dx = Mathf.Abs(px - size * 0.5f) - (size * 0.5f - r);
        float dy = Mathf.Abs(py - size * 0.5f) - (size * 0.5f - r);
        return Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f))
               + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
    }
    static Sprite MakeRoundedFilledSprite(int size, float radius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pix = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float sdf = RoundedRectSDF(x + 0.5f, y + 0.5f, size, radius);
                pix[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - sdf));
            }
        tex.SetPixels(pix); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    static Sprite MakeRoundedOutlineSprite(int size, float radius, float thickness)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pix = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float sdf   = RoundedRectSDF(x + 0.5f, y + 0.5f, size, radius);
                float outer = Mathf.Clamp01(0.5f - sdf);
                float inner = Mathf.Clamp01(sdf + thickness + 0.5f);
                pix[y * size + x] = new Color(1f, 1f, 1f, outer * inner);
            }
        tex.SetPixels(pix); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private System.Collections.IEnumerator RevealMenu()
    {
        if (revealSequence == null) yield break;
        yield return new WaitForSeconds(0.2f);
        foreach (var go in revealSequence)
        {
            if (go != null) StartCoroutine(FadeInElement(go));
            yield return new WaitForSeconds(0.2f);
        }
    }

    private System.Collections.IEnumerator FadeInElement(GameObject go)
    {
        if (!go.TryGetComponent<CanvasGroup>(out var cg)) yield break;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.18f;
            cg.alpha = Mathf.Clamp01(t);
            yield return null;
        }
        cg.alpha = 1f;
        cg.interactable = true;
        cg.blocksRaycasts = true;
    }

    public void CloseAll()
    {
        themePopup?.SetActive(false);
        statsPopup?.SetActive(false);
        settingsPopup?.SetActive(false);
        exitPopup?.SetActive(false);
    }

    public void ConfirmExit()
    {
        AudioManager.Instance?.PlayClick();
        GameManager.Instance?.Quit();
    }

    private System.Collections.IEnumerator PopupIn(GameObject popup)
    {
        popup.transform.localScale = Vector3.zero;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.25f;
            popup.transform.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, t);
            yield return null;
        }
        popup.transform.localScale = Vector3.one;
    }
}
