using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Level Data")]
    [SerializeField] private LevelData levelData;
    [SerializeField] private Transform playerSpawn;

    [Header("Bounds")]
    [SerializeField] private float deathPlaneY = -10f;

    private PlayerController player;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();

        if (player && playerSpawn)
            player.transform.position = playerSpawn.position;

        GameEvents.RaiseLevelStarted();
        AudioManager.Instance?.PlayMusic(levelData ? levelData.bgmClipName : "LevelBGM");
    }

    private void Update()
    {
        if (player && player.transform.position.y < deathPlaneY)
            player.TakeDamage(player.Health); // instant kill
    }

    public void OnGoalReached()
    {
        GameManager.Instance?.LevelComplete();
    }

    public void SetCheckpoint(Vector3 pos)
    {
        player?.SetSpawnPoint(pos);
        GameEvents.RaiseCheckpointReached();
        AudioManager.Instance?.PlaySound("Checkpoint");
    }
}
