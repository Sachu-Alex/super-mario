using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class HUDController : MonoBehaviour
{
    [Header("Score & Coins")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Lives")]
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private Image[]         heartIcons;

    [Header("PowerUp")]
    [SerializeField] private Image           powerUpIcon;
    [SerializeField] private TextMeshProUGUI powerUpName;
    [SerializeField] private CanvasGroup     powerUpPanel;

    [Header("Checkpoint")]
    [SerializeField] private CanvasGroup     checkpointPanel;
    [SerializeField] private float           notifDuration = 2f;

    private float levelTimer;
    private bool  timerRunning;

    private void OnEnable()
    {
        GameEvents.OnScoreChanged       += UpdateScore;
        GameEvents.OnCoinCollected      += UpdateCoins;
        GameEvents.OnPlayerLivesChanged += UpdateLives;
        GameEvents.OnPlayerHealthChanged+= UpdateHealth;
        GameEvents.OnPowerUpCollected   += ShowPowerUp;
        GameEvents.OnCheckpointReached  += ShowCheckpointNotif;
        GameEvents.OnLevelStarted       += OnLevelStarted;
        GameEvents.OnGameOver           += OnGameOver;
    }

    private void OnDisable()
    {
        GameEvents.OnScoreChanged        -= UpdateScore;
        GameEvents.OnCoinCollected       -= UpdateCoins;
        GameEvents.OnPlayerLivesChanged  -= UpdateLives;
        GameEvents.OnPlayerHealthChanged -= UpdateHealth;
        GameEvents.OnPowerUpCollected    -= ShowPowerUp;
        GameEvents.OnCheckpointReached   -= ShowCheckpointNotif;
        GameEvents.OnLevelStarted        -= OnLevelStarted;
        GameEvents.OnGameOver            -= OnGameOver;
    }

    private void Update()
    {
        if (!timerRunning) return;

        levelTimer -= Time.deltaTime;
        if (levelTimer < 0) levelTimer = 0;

        int mins = Mathf.FloorToInt(levelTimer / 60);
        int secs = Mathf.FloorToInt(levelTimer % 60);

        if (timerText) timerText.text = $"{mins:00}:{secs:00}";

        // Flash timer when low
        if (timerText && levelTimer <= 30)
            timerText.color = Mathf.Sin(Time.time * 5f) > 0 ? Color.red : Color.white;
    }

    // ─── Event Handlers ───────────────────────────────────────────────────────

    private void UpdateScore(int score)
    {
        if (scoreText) scoreText.text = $"Score\n{score:D6}";
        StartCoroutine(ScorePunch(scoreText));
    }

    private void UpdateCoins(int coins)
    {
        if (coinText) coinText.text = $"x{coins:D2}";
        StartCoroutine(ScorePunch(coinText));
    }

    private void UpdateLives(int lives)
    {
        if (livesText) livesText.text = $"x{lives}";
        RefreshHearts(lives);
    }

    private void UpdateHealth(int health)
    {
        RefreshHearts(health);
    }

    private void RefreshHearts(int count)
    {
        if (heartIcons == null) return;
        for (int i = 0; i < heartIcons.Length; i++)
            heartIcons[i].enabled = i < count;
    }

    private void ShowPowerUp(string name)
    {
        if (powerUpName) powerUpName.text = name;
        StartCoroutine(FadePanel(powerUpPanel, notifDuration));
    }

    private void ShowCheckpointNotif()
    {
        StartCoroutine(FadePanel(checkpointPanel, notifDuration));
    }

    private void OnLevelStarted()
    {
        timerRunning = true;
        UpdateScore(GameManager.Instance?.Score ?? 0);
        UpdateCoins(GameManager.Instance?.Coins ?? 0);
    }

    private void OnGameOver() => timerRunning = false;

    // ─── Animations ───────────────────────────────────────────────────────────

    private IEnumerator ScorePunch(TextMeshProUGUI text)
    {
        if (text == null) yield break;
        float t = 0;
        Vector3 originalScale = Vector3.one;
        while (t < 0.2f)
        {
            t += Time.deltaTime;
            float scale = 1f + Mathf.Sin(t / 0.2f * Mathf.PI) * 0.25f;
            text.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        text.transform.localScale = originalScale;
    }

    private IEnumerator FadePanel(CanvasGroup panel, float duration)
    {
        if (panel == null) yield break;

        panel.alpha = 1f;
        yield return new WaitForSeconds(duration);

        float t = 0;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            panel.alpha = 1f - (t / 0.5f);
            yield return null;
        }
        panel.alpha = 0f;
    }
}
