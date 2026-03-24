using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private CanvasGroup mainPanel;
    [SerializeField] private CanvasGroup settingsPanel;

    [Header("Main")]
    [SerializeField] private Button    playButton;
    [SerializeField] private Button    settingsButton;
    [SerializeField] private Button    quitButton;
    [SerializeField] private TextMeshProUGUI highScoreText;

    [Header("Settings")]
    [SerializeField] private Slider    masterSlider;
    [SerializeField] private Slider    musicSlider;
    [SerializeField] private Slider    sfxSlider;
    [SerializeField] private Button    backButton;

    private void Start()
    {
        playButton?.onClick.AddListener(StartGame);
        settingsButton?.onClick.AddListener(OpenSettings);
        quitButton?.onClick.AddListener(QuitGame);
        backButton?.onClick.AddListener(CloseSettings);

        var saveData = SaveSystem.Instance?.Data;
        if (highScoreText && saveData != null)
            highScoreText.text = $"Best: {saveData.highScore:D6}";

        if (saveData != null)
        {
            if (masterSlider) masterSlider.value = saveData.masterVolume;
            if (musicSlider)  musicSlider.value  = saveData.musicVolume;
            if (sfxSlider)    sfxSlider.value     = saveData.sfxVolume;
        }

        masterSlider?.onValueChanged.AddListener(v => AudioManager.Instance?.SetMasterVolume(v));
        musicSlider?.onValueChanged.AddListener(v  => AudioManager.Instance?.SetMusicVolume(v));
        sfxSlider?.onValueChanged.AddListener(v    => AudioManager.Instance?.SetSFXVolume(v));

        SetPanelActive(settingsPanel, false);
        StartCoroutine(FadeIn(mainPanel));
    }

    private void StartGame()    => SceneManager.LoadScene("Level_01");
    private void OpenSettings() { SetPanelActive(mainPanel, false); SetPanelActive(settingsPanel, true); }
    private void CloseSettings()
    {
        SaveSystem.Instance?.SaveVolumes(masterSlider?.value ?? 1f,
                                         musicSlider?.value  ?? 0.7f,
                                         sfxSlider?.value    ?? 1f);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(mainPanel, true);
    }
    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator FadeIn(CanvasGroup panel)
    {
        SetPanelActive(panel, true);
        panel.alpha = 0;
        float t = 0;
        while (t < 0.6f) { t += Time.deltaTime; panel.alpha = t / 0.6f; yield return null; }
        panel.alpha = 1f;
    }

    private void SetPanelActive(CanvasGroup panel, bool active)
    {
        if (panel == null) return;
        panel.alpha = active ? 1f : 0f;
        panel.interactable = active;
        panel.blocksRaycasts = active;
    }
}
