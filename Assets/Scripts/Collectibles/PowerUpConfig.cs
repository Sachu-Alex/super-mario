using UnityEngine;

public enum PowerUpType { Speed, Jump, Shield }

[CreateAssetMenu(fileName = "PowerUpConfig", menuName = "SuperMario/PowerUp Config")]
public class PowerUpConfig : ScriptableObject
{
    public string      displayName = "Speed Boost";
    public PowerUpType type        = PowerUpType.Speed;
    public float       duration    = 10f;
    public float       speedBonus  = 3f;
    public float       jumpBonus   = 2f;
    public Sprite      icon;
}
