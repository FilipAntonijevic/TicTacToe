using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameBoard : MonoBehaviour
{
    [Header("Grid")]
    public GridCell[] cells = new GridCell[9];

    [Header("HUD")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI turnXText;
    public TextMeshProUGUI turnOText;
    public Button settingsButton;

    // highlight colors
    static readonly Color ActiveColor   = new Color(0.25f, 0.10f, 0.02f, 1f);  // dark brown — active
    static readonly Color InactiveColor = new Color(0.70f, 0.50f, 0.35f, 0.55f); // light washed — inactive

    [Header("Game Over Popup")]
    public GameObject gameOverPopup;
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI durationText;
    public Button retryButton;
    public Button exitButton;

    [Header("Settings Popup")]
    public GameObject settingsPopup;
    public Toggle musicToggle;
    public Toggle sfxToggle;
    public Button closeSettingsButton;
    public Button mainMenuFromSettingsButton;

    [Header("Theme Sprites")]
    public Sprite[] xSprites = new Sprite[3];
    public Sprite[] oSprites = new Sprite[3];

    [Header("Strike FX")]
    public StrikeAnimator strikeAnimator;

    [Header("Turn Underlines")]
    public RectTransform underlineX;
    public RectTransform underlineO;

    private GameManager.Player[,] board = new GameManager.Player[3, 3];
    private GridCell lastWinA, lastWinB, lastWinC;
    private System.Collections.IEnumerator ulCorX, ulCorO;

    private void Start()
    {
        for (int i = 0; i < 9; i++)
            cells[i].Init(i / 3, i % 3, this);

        ApplyThemeSprites();

        retryButton?.onClick.AddListener(Retry);
        exitButton?.onClick.AddListener(() => { AudioManager.Instance?.PlayClick(); GameManager.Instance?.ReturnToMenu(); });
        settingsButton?.onClick.AddListener(OpenSettings);
        closeSettingsButton?.onClick.AddListener(CloseSettings);
        mainMenuFromSettingsButton?.onClick.AddListener(AbandonAndReturnToMenu);

        if (musicToggle && AudioManager.Instance != null)
        {
            musicToggle.isOn = AudioManager.Instance.MusicEnabled;
            musicToggle.onValueChanged.AddListener(v => AudioManager.Instance.MusicEnabled = v);
        }
        if (sfxToggle && AudioManager.Instance != null)
        {
            sfxToggle.isOn = AudioManager.Instance.SfxEnabled;
            sfxToggle.onValueChanged.AddListener(v => AudioManager.Instance.SfxEnabled = v);
        }

        ResetBoard();
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;
        float t = GameManager.Instance.GameDuration;
        int m = (int)(t / 60);
        int s = (int)(t % 60);
        if (timerText) timerText.text = $"{m:00}:{s:00}";

        if (GameManager.Instance.GameActive)
        {
            if (turnXText) turnXText.text = $"X: {GameManager.Instance.MovesX}";
            if (turnOText) turnOText.text = $"O: {GameManager.Instance.MovesO}";
        }
    }

    public void OnCellClicked(GridCell cell)
    {
        if (!GameManager.Instance.GameActive) return;

        GameManager.Player player = GameManager.Instance.CurrentPlayer;
        cell.SetValue(player);
        board[cell.Row, cell.Col] = player;
        AudioManager.Instance?.PlayPlace();
        GameManager.Instance.SwitchPlayer();
        SetTurnUnderline(GameManager.Instance.CurrentPlayer == GameManager.Player.X);

        GameManager.Player winner = CheckWin();
        if (winner != GameManager.Player.None)
        {
            GameManager.Instance.EndGame(winner);
            AudioManager.Instance?.PlayWin();
            if (strikeAnimator != null) strikeAnimator.Play(lastWinA, lastWinB, lastWinC);
            StartCoroutine(ShowResultDelayed(winner, 1.3f));
        }
        else if (IsBoardFull())
        {
            GameManager.Instance.EndGame(GameManager.Player.None);
            ShowResult(GameManager.Player.None);
        }
    }

    private GameManager.Player CheckWin()
    {
        int[,] lines = {
            {0,1,2},{3,4,5},{6,7,8}, // rows
            {0,3,6},{1,4,7},{2,5,8}, // cols
            {0,4,8},{2,4,6}          // diagonals
        };

        for (int i = 0; i < lines.GetLength(0); i++)
        {
            var a = cells[lines[i,0]];
            var b = cells[lines[i,1]];
            var c = cells[lines[i,2]];
            if (a.Value != GameManager.Player.None && a.Value == b.Value && b.Value == c.Value)
            {
                a.Highlight(); b.Highlight(); c.Highlight();
                lastWinA = a; lastWinB = b; lastWinC = c;
                return a.Value;
            }
        }
        return GameManager.Player.None;
    }

    private bool IsBoardFull()
    {
        foreach (var cell in cells)
            if (cell.Value == GameManager.Player.None) return false;
        return true;
    }

    private System.Collections.IEnumerator ShowResultDelayed(GameManager.Player winner, float delay)
    {
        yield return new WaitForSeconds(delay);
        ShowResult(winner);
    }

    private void ShowResult(GameManager.Player winner)
    {
        if (gameOverPopup == null) return;

        if (winner == GameManager.Player.X) resultText.text = "Player X Won!";
        else if (winner == GameManager.Player.O) resultText.text = "Player O Won!";
        else resultText.text = "Draw!";

        float t = GameManager.Instance.GameDuration;
        if (durationText) durationText.text = $"Duration: {(int)(t/60):00}:{(int)(t%60):00}";

        gameOverPopup.SetActive(true);
        AudioManager.Instance?.PlayPopup();
        StartCoroutine(PopupIn(gameOverPopup));
    }

    private void Retry()
    {
        AudioManager.Instance?.PlayClick();
        gameOverPopup.SetActive(false);
        GameManager.Instance.StartGame();
    }

    private void OpenSettings()
    {
        AudioManager.Instance?.PlayClick();
        if (settingsPopup == null) return;
        settingsPopup.SetActive(true);
        AudioManager.Instance?.PlayPopup();
        StartCoroutine(PopupIn(settingsPopup));
    }

    public void CloseSettings()
    {
        AudioManager.Instance?.PlayClick();
        settingsPopup?.SetActive(false);
    }

    /// <summary>
    /// Called from the Main Menu button inside the Settings popup.
    /// Abandons the current game without recording any statistics.
    /// </summary>
    private void AbandonAndReturnToMenu()
    {
        AudioManager.Instance?.PlayClick();
        settingsPopup?.SetActive(false);
        // Force-stop the game without going through EndGame (which saves stats)
        if (GameManager.Instance != null)
            GameManager.Instance.AbandonGame();
    }

    private void ApplyThemeSprites()
    {
        int tx = Mathf.Clamp(GameManager.Instance?.SelectedThemeX ?? 0, 0, 2);
        int to = Mathf.Clamp(GameManager.Instance?.SelectedThemeO ?? 0, 0, 2);
        Sprite xSpr = (xSprites != null && xSprites.Length > tx) ? xSprites[tx] : null;
        Sprite oSpr = (oSprites != null && oSprites.Length > to) ? oSprites[to] : null;
        foreach (var cell in cells)
            if (cell) { cell.xSprite = xSpr; cell.oSprite = oSpr; }
    }

    private void ResetBoard()
    {
        board = new GameManager.Player[3, 3];
        foreach (var cell in cells) cell.Clear();
        if (gameOverPopup) gameOverPopup.SetActive(false);
        if (settingsPopup) settingsPopup.SetActive(false);
        SetTurnUnderline(true); // X always starts
    }

    private void SetTurnUnderline(bool xTurn)
    {
        // Hide inactive underline instantly
        if (xTurn)
        {
            if (underlineO) underlineO.localScale = new Vector3(0f, 1f, 1f);
            if (underlineX) { if (ulCorX != null) StopCoroutine(ulCorX); ulCorX = GrowUnderline(underlineX); StartCoroutine(ulCorX); }
        }
        else
        {
            if (underlineX) underlineX.localScale = new Vector3(0f, 1f, 1f);
            if (underlineO) { if (ulCorO != null) StopCoroutine(ulCorO); ulCorO = GrowUnderline(underlineO); StartCoroutine(ulCorO); }
        }
    }

    private System.Collections.IEnumerator GrowUnderline(RectTransform ul)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.25f;
            float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            ul.localScale = new Vector3(s, 1f, 1f);
            yield return null;
        }
        ul.localScale = Vector3.one;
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
