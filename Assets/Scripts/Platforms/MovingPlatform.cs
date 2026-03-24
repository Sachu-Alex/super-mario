using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public enum MoveMode { Linear, Loop, PingPong }

    [Header("Settings")]
    [SerializeField] private MoveMode    mode      = MoveMode.PingPong;
    [SerializeField] private Vector3[]   waypoints;
    [SerializeField] private float       speed     = 2f;
    [SerializeField] private float       waitTime  = 0.5f;

    private int     currentIndex;
    private int     direction = 1;
    private float   waitTimer;
    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
        // Convert local waypoints to world
        for (int i = 0; i < waypoints.Length; i++)
            waypoints[i] += startPos;
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        if (waitTimer > 0) { waitTimer -= Time.deltaTime; return; }

        MoveTowardsWaypoint();
    }

    private void MoveTowardsWaypoint()
    {
        Vector3 target = waypoints[currentIndex];
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            waitTimer = waitTime;
            AdvanceWaypoint();
        }
    }

    private void AdvanceWaypoint()
    {
        switch (mode)
        {
            case MoveMode.Linear:
                currentIndex = (currentIndex + 1) % waypoints.Length;
                break;

            case MoveMode.PingPong:
                currentIndex += direction;
                if (currentIndex >= waypoints.Length - 1 || currentIndex <= 0)
                    direction *= -1;
                break;

            case MoveMode.Loop:
                currentIndex = (currentIndex + 1) % waypoints.Length;
                break;
        }
    }

    // Carry the player by reparenting while standing on platform
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            col.transform.SetParent(transform);
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            col.transform.SetParent(null);
    }

    private void OnDrawGizmosSelected()
    {
        if (waypoints == null) return;
        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            Vector3 p = Application.isPlaying ? waypoints[i] : transform.position + waypoints[i];
            Gizmos.DrawSphere(p, 0.15f);
            if (i > 0)
            {
                Vector3 prev = Application.isPlaying ? waypoints[i - 1] : transform.position + waypoints[i - 1];
                Gizmos.DrawLine(prev, p);
            }
        }
    }
}
