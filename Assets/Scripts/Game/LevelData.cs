using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "SuperMario/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Identity")]
    public string levelName    = "World 1-1";
    public int    levelIndex   = 0;
    public string bgmClipName  = "LevelBGM";

    [Header("Time")]
    public float  timeLimit    = 300f;

    [Header("Bounds (for Cinemachine confiner)")]
    public Vector2 levelMin;
    public Vector2 levelMax;
}
