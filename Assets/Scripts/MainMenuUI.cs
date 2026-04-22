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
    public Button themeBtn0, themeBtn1, themeBtn2;
    public Image themeFrame0, themeFrame1, themeFrame2;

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
        themeBtn0?.onClick.AddListener(() => SelectTheme(0));
        themeBtn1?.onClick.AddListener(() => SelectTheme(1));
        themeBtn2?.onClick.AddListener(() => SelectTheme(2));
        SelectTheme(0);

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
            if (winsXText)      winsXText.text      = $"Player 1 (X) Wins: {sm.WinsX}";
            if (winsOText)      winsOText.text      = $"Player 2 (O) Wins: {sm.WinsO}";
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

    public void SelectTheme(int index)
    {
        if (GameManager.Instance != null) GameManager.Instance.SelectedTheme = index;
        UpdateThemeFrames();
    }

    private void UpdateThemeFrames()
    {
        int t = GameManager.Instance?.SelectedTheme ?? 0;
        Color sel   = new Color(1f, 0.85f, 0.1f, 1f);
        Color unsel = new Color(1f, 1f, 1f, 0.15f);
        if (themeFrame0) themeFrame0.color = (t == 0) ? sel : unsel;
        if (themeFrame1) themeFrame1.color = (t == 1) ? sel : unsel;
        if (themeFrame2) themeFrame2.color = (t == 2) ? sel : unsel;
    }

    public void ResetStats()
    {
        StatisticsManager.Instance?.ResetAll();
        AudioManager.Instance?.PlayClick();
        if (totalGamesText)  totalGamesText.text  = "Total Games: 0";
        if (winsXText)       winsXText.text       = "P1 (X) Wins: 0";
        if (winsOText)       winsOText.text       = "P2 (O) Wins: 0";
        if (drawsText)       drawsText.text       = "Draws: 0";
        if (avgDurationText) avgDurationText.text = "Avg Duration: 00:00";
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
