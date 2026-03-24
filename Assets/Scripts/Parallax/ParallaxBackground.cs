using UnityEngine;

/// <summary>
/// Attach to each parallax layer. Layers farther from the camera move slower.
/// </summary>
public class ParallaxBackground : MonoBehaviour
{
    [Tooltip("0 = stationary, 1 = moves with camera")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactor = 0.5f;

    [SerializeField] private bool infiniteHorizontal = true;
    [SerializeField] private bool infiniteVertical   = false;

    private Transform cameraTransform;
    private Vector3   lastCameraPos;
    private float     spriteWidth;
    private float     spriteHeight;

    private void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPos   = cameraTransform.position;

        var sr = GetComponent<SpriteRenderer>();
        if (sr)
        {
            spriteWidth  = sr.bounds.size.x;
            spriteHeight = sr.bounds.size.y;
        }
    }

    private void LateUpdate()
    {
        Vector3 delta = cameraTransform.position - lastCameraPos;

        transform.position += new Vector3(delta.x * parallaxFactor,
                                          delta.y * parallaxFactor, 0);

        lastCameraPos = cameraTransform.position;

        // Tile the sprite infinitely
        if (infiniteHorizontal && spriteWidth > 0)
        {
            float distX = cameraTransform.position.x - transform.position.x;
            if (Mathf.Abs(distX) >= spriteWidth)
                transform.position += new Vector3(Mathf.Sign(distX) * spriteWidth, 0, 0);
        }

        if (infiniteVertical && spriteHeight > 0)
        {
            float distY = cameraTransform.position.y - transform.position.y;
            if (Mathf.Abs(distY) >= spriteHeight)
                transform.position += new Vector3(0, Mathf.Sign(distY) * spriteHeight, 0);
        }
    }
}
