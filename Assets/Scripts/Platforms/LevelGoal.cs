using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    private bool reached;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (reached) return;
        if (!other.CompareTag("Player")) return;

        reached = true;
        LevelManager.Instance?.OnGoalReached();
    }
}
