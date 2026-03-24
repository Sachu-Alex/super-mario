using UnityEngine;
using Cinemachine;

/// <summary>
/// Drives the Cinemachine virtual camera's look-ahead based on player velocity.
/// Attach to a GameObject with a CinemachineVirtualCamera in the scene.
/// </summary>
[RequireComponent(typeof(CinemachineVirtualCamera))]
public class CameraController : MonoBehaviour
{
    [Header("Look-Ahead")]
    [SerializeField] private float lookAheadSmoothing = 5f;

    [Header("Bounds")]
    [SerializeField] private float minX = -100f;
    [SerializeField] private float maxX =  100f;
    [SerializeField] private float minY = -10f;
    [SerializeField] private float maxY =  20f;

    private CinemachineVirtualCamera vcam;
    private CinemachineFramingTransposer transposer;
    private PlayerController player;
    private Rigidbody2D playerRb;

    private void Awake()
    {
        vcam       = GetComponent<CinemachineVirtualCamera>();
        transposer = vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
    }

    private void Start()
    {
        player   = FindFirstObjectByType<PlayerController>();
        playerRb = player?.GetComponent<Rigidbody2D>();

        if (player) vcam.Follow = player.transform;

        // Load level bounds from LevelData if available
        var level = FindFirstObjectByType<LevelManager>();
    }

    private void LateUpdate()
    {
        if (transposer == null || playerRb == null) return;

        // Smooth look-ahead offset based on horizontal velocity
        float targetOffsetX = (player.IsFacingRight ? 1f : -1f) *
                              Mathf.Abs(playerRb.linearVelocity.x) / 8f *
                              (player.GetComponent<PlayerStats>() != null
                                ? 3f : 3f); // use stats.lookAheadDistance if accessible

        float currentOffsetX   = transposer.m_TrackedObjectOffset.x;
        float smoothedOffsetX  = Mathf.Lerp(currentOffsetX, targetOffsetX, lookAheadSmoothing * Time.deltaTime);
        transposer.m_TrackedObjectOffset = new Vector3(smoothedOffsetX,
                                                       transposer.m_TrackedObjectOffset.y,
                                                       transposer.m_TrackedObjectOffset.z);
    }
}
