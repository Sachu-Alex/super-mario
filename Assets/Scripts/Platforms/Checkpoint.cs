using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Animator flagAnimator;
    private bool activated;

    private static readonly int AnimActivate = Animator.StringToHash("Activate");

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;
        if (!other.CompareTag("Player")) return;

        activated = true;
        flagAnimator?.SetTrigger(AnimActivate);
        LevelManager.Instance?.SetCheckpoint(transform.position);
    }
}
