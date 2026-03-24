using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Shows onboarding prompts when the player enters trigger zones.
/// </summary>
public class TutorialPrompt : MonoBehaviour
{
    [SerializeField] private string          promptText = "Press [A / Space] to Jump";
    [SerializeField] private float           displayDuration = 3f;
    [SerializeField] private CanvasGroup     promptPanel;
    [SerializeField] private TextMeshProUGUI promptLabel;

    private bool shown;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (shown) return;
        if (!other.CompareTag("Player")) return;

        shown = true;
        if (promptLabel) promptLabel.text = promptText;
        StartCoroutine(ShowPrompt());
    }

    private IEnumerator ShowPrompt()
    {
        if (promptPanel == null) yield break;

        promptPanel.alpha = 0f;
        float t = 0f;
        while (t < 0.3f) { t += Time.deltaTime; promptPanel.alpha = t / 0.3f; yield return null; }

        yield return new WaitForSeconds(displayDuration);

        t = 0f;
        while (t < 0.3f) { t += Time.deltaTime; promptPanel.alpha = 1f - (t / 0.3f); yield return null; }
        promptPanel.alpha = 0f;
    }
}
