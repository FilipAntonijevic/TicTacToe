using UnityEngine;

public class StatisticsManager : MonoBehaviour
{
    public static StatisticsManager Instance { get; private set; }

    public int TotalGames   => PlayerPrefs.GetInt("stat_total", 0);
    public int WinsX        => PlayerPrefs.GetInt("stat_winsX", 0);
    public int WinsO        => PlayerPrefs.GetInt("stat_winsO", 0);
    public int Draws        => PlayerPrefs.GetInt("stat_draws", 0);
    public float TotalTime  => PlayerPrefs.GetFloat("stat_time", 0f);
    public float AvgDuration => TotalGames > 0 ? TotalTime / TotalGames : 0f;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Record(GameManager.Player winner, float duration)
    {
        PlayerPrefs.SetInt("stat_total", TotalGames + 1);
        PlayerPrefs.SetFloat("stat_time", TotalTime + duration);

        if (winner == GameManager.Player.X)
            PlayerPrefs.SetInt("stat_winsX", WinsX + 1);
        else if (winner == GameManager.Player.O)
            PlayerPrefs.SetInt("stat_winsO", WinsO + 1);
        else
            PlayerPrefs.SetInt("stat_draws", Draws + 1);

        PlayerPrefs.Save();
    }

    public void ResetAll()
    {
        PlayerPrefs.DeleteKey("stat_total");
        PlayerPrefs.DeleteKey("stat_winsX");
        PlayerPrefs.DeleteKey("stat_winsO");
        PlayerPrefs.DeleteKey("stat_draws");
        PlayerPrefs.DeleteKey("stat_time");
        PlayerPrefs.Save();
    }
}
