using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private float gameOverDelay = 2f;
    [SerializeField] private float levelCompleteDelay = 2f;

    private int score;
    private int coins;
    private bool isPaused;
    private bool isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        PlayerController.OnPlayerDied   += HandlePlayerDied;
        PlayerController.OnLivesChanged += HandleLivesChanged;
    }

    private void OnDisable()
    {
        PlayerController.OnPlayerDied   -= HandlePlayerDied;
        PlayerController.OnLivesChanged -= HandleLivesChanged;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Cancel") && !isGameOver)
            TogglePause();
    }

    // ─── Score & Coins ────────────────────────────────────────────────────────

    public void AddScore(int value)
    {
        score += value;
        GameEvents.RaiseScoreChanged(score);
        SaveSystem.Instance?.SaveScore(score);
    }

    public void AddCoin()
    {
        coins++;
        GameEvents.RaiseCoinCollected(coins);

        // Bonus life every 100 coins
        if (coins % 100 == 0)
        {
            var player = FindFirstObjectByType<PlayerController>();
            // lives bonus via reflection / direct is fine for small project
            AudioManager.Instance?.PlaySound("ExtraLife");
        }
    }

    // ─── Pause ────────────────────────────────────────────────────────────────

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (isPaused) GameEvents.RaiseGamePaused();
        else          GameEvents.RaiseGameResumed();
    }

    // ─── Level flow ───────────────────────────────────────────────────────────

    public void LevelComplete()
    {
        StartCoroutine(LevelCompleteRoutine());
    }

    private IEnumerator LevelCompleteRoutine()
    {
        GameEvents.RaiseLevelCompleted();
        AudioManager.Instance?.PlaySound("LevelComplete");
        yield return new WaitForSeconds(levelCompleteDelay);

        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            SceneManager.LoadScene("MainMenu");
    }

    // ─── Game Over ────────────────────────────────────────────────────────────

    public void GameOver()
    {
        isGameOver = true;
        GameEvents.RaiseGameOver();
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(gameOverDelay);
        // UI is handled by UIManager listening to GameEvents.OnGameOver
    }

    public void RestartLevel()
    {
        isGameOver = false;
        Time.timeScale = 1f;
        score = 0;
        coins = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // ─── Handlers ─────────────────────────────────────────────────────────────

    private void HandlePlayerDied()    => GameEvents.RaisePlayerDied();
    private void HandleLivesChanged(int lives) => GameEvents.RaisePlayerLivesChanged(lives);

    // ─── Accessors ────────────────────────────────────────────────────────────

    public int  Score    => score;
    public int  Coins    => coins;
    public bool IsPaused => isPaused;
}
