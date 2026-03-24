using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameOverUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private CanvasGroup gameOverPanel;
    [SerializeField] private CanvasGroup pausePanel;
    [SerializeField] private CanvasGroup levelCompletePanel;

    [Header("Game Over")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    [Header("Level Complete")]
    [SerializeField] private TextMeshProUGUI completeScoreText;

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button resumeButton;

    private void Awake()
    {
        SetPanelActive(gameOverPanel,       false);
        SetPanelActive(pausePanel,          false);
        SetPanelActive(levelCompletePanel,  false);
    }

    private void OnEnable()
    {
        GameEvents.OnGameOver        += ShowGameOver;
        GameEvents.OnGamePaused      += ShowPause;
        GameEvents.OnGameResumed     += HidePause;
        GameEvents.OnLevelCompleted  += ShowLevelComplete;

        restartButton?.onClick.AddListener(OnRestart);
        mainMenuButton?.onClick.AddListener(OnMainMenu);
        resumeButton?.onClick.AddListener(OnResume);
    }

    private void OnDisable()
    {
        GameEvents.OnGameOver        -= ShowGameOver;
        GameEvents.OnGamePaused      -= ShowPause;
        GameEvents.OnGameResumed     -= HidePause;
        GameEvents.OnLevelCompleted  -= ShowLevelComplete;
    }

    private void ShowGameOver()
    {
        int score     = GameManager.Instance?.Score ?? 0;
        int highScore = SaveSystem.Instance?.Data.highScore ?? 0;

        if (finalScoreText)  finalScoreText.text  = $"Score: {score:D6}";
        if (highScoreText)   highScoreText.text   = $"Best:  {highScore:D6}";

        StartCoroutine(FadeIn(gameOverPanel));
    }

    private void ShowPause()    => StartCoroutine(FadeIn(pausePanel));
    private void HidePause()    => SetPanelActive(pausePanel, false);

    private void ShowLevelComplete()
    {
        if (completeScoreText)
            completeScoreText.text = $"Score: {GameManager.Instance?.Score ?? 0:D6}";
        StartCoroutine(FadeIn(levelCompletePanel));
    }

    private void OnRestart()    => GameManager.Instance?.RestartLevel();
    private void OnMainMenu()   => GameManager.Instance?.LoadMainMenu();
    private void OnResume()     => GameManager.Instance?.TogglePause();

    private IEnumerator FadeIn(CanvasGroup panel)
    {
        SetPanelActive(panel, true);
        panel.alpha = 0;
        float t = 0;
        while (t < 0.4f)
        {
            t += Time.unscaledDeltaTime;
            panel.alpha = t / 0.4f;
            yield return null;
        }
        panel.alpha = 1f;
    }

    private void SetPanelActive(CanvasGroup panel, bool active)
    {
        if (panel == null) return;
        panel.alpha          = active ? 1f : 0f;
        panel.interactable   = active;
        panel.blocksRaycasts = active;
    }
}
