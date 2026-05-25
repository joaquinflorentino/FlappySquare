using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject startUI;
    [SerializeField] private Spawner spawner;
    public bool IsGamePaused { get; private set; }
    public bool HasGameStarted { get; private set; }
    public bool HasGameEnded { get; private set; }
    public int Score { get; private set; }
    public int Highscore { get; private set; }

    void Awake() {
        if (Instance == null) {
            Instance = this;
        }
        else {
            Destroy(gameObject);
        }
    }

    void Start() {
        Highscore = PlayerPrefs.GetInt("Highscore", 0);
    }

    public void PauseGame() {
        Time.timeScale = 0f;
        IsGamePaused = true;
    }

    public void ResumeGame() {
        Time.timeScale = 1f;
        IsGamePaused = false;
    }

    public void StartGame() {
        startUI.SetActive(false);
        spawner.SetCanSpawn(true);
        HasGameStarted = true;
        Time.timeScale = 1f;
    }

    public void RestartGame() {
        SceneManager.LoadScene("Main");
    }

    public void GameOver() {
        HasGameEnded = true;
        Time.timeScale = 0f;
        startUI.SetActive(true);
    }

    public void AddPoint() {
        Score++;

        if (Score > Highscore) {
            Highscore = Score;
            PlayerPrefs.SetInt("Highscore", Highscore);
            PlayerPrefs.Save();
        }
    }
}
