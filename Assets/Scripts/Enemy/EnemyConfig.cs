using UnityEngine;

[CreateAssetMenu(fileName = "EnemyConfig", menuName = "SuperMario/Enemy Config")]
public class EnemyConfig : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed      = 2f;
    public float patrolDistance = 4f;

    [Header("Detection")]
    public float detectionRange = 5f;
    public bool  chasePlayer    = false;

    [Header("Health")]
    public int maxHealth = 1;

    [Header("Rewards")]
    public int  scoreValue = 100;
    public bool dropCoin   = false;

    [Header("Visuals")]
    public float squishDuration = 0.2f;
    public float deathDelay     = 0.5f;
}
