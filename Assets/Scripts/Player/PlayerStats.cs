using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "SuperMario/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float acceleration = 50f;
    public float deceleration = 40f;
    public float airAcceleration = 30f;
    public float airDeceleration = 20f;

    [Header("Jump")]
    public float jumpForce = 16f;
    public float jumpHoldMultiplier = 2.5f;   // extra gravity when not holding jump
    public float fallGravityMultiplier = 2.8f;
    public float maxFallSpeed = -22f;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.15f;
    public bool enableDoubleJump = true;
    public float doubleJumpForce = 14f;

    [Header("Wall")]
    public bool enableWallSlide = true;
    public float wallSlideSpeed = -3f;
    public float wallJumpForceX = 10f;
    public float wallJumpForceY = 14f;

    [Header("Health")]
    public int maxLives = 3;
    public int maxHealth = 2;
    public float invincibilityDuration = 2f;

    [Header("Camera Look-ahead")]
    public float lookAheadDistance = 3f;
}
