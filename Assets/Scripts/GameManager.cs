using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum Player { None, X, O }

    public Player CurrentPlayer { get; private set; }
    public int MovesX { get; private set; }
    public int MovesO { get; private set; }
    public float GameDuration { get; private set; }
    public bool GameActive { get; private set; }
    public int SelectedTheme  { get; set; }  // kept for compatibility
    public int SelectedThemeX { get; set; }
    public int SelectedThemeO { get; set; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (GameActive) GameDuration += Time.deltaTime;
    }

    public void StartGame()
    {
        CurrentPlayer = Player.X;
        MovesX = 0;
        MovesO = 0;
        GameDuration = 0f;
        GameActive = true;
        SceneManager.LoadScene("GameScene");
    }

    public void SwitchPlayer()
    {
        if (CurrentPlayer == Player.X) { MovesX++; CurrentPlayer = Player.O; }
        else { MovesO++; CurrentPlayer = Player.X; }
    }

    public void EndGame(Player winner)
    {
        GameActive = false;
        StatisticsManager.Instance?.Record(winner, GameDuration);
    }

    /// <summary>
    /// Abandons the active game without saving any statistics, then returns to the main menu.
    /// </summary>
    public void AbandonGame()
    {
        GameActive = false;
        // intentionally skip StatisticsManager.Record
        SceneManager.LoadScene("PlayScene");
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("PlayScene");
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
