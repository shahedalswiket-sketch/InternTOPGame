using UnityEngine;

/// <summary>Ordered list of levels. A shorter list loops until level 20 (used by Phase 1).</summary>
[CreateAssetMenu(fileName = "LevelSet", menuName = "Game/Level Set")]
public class LevelSet : ScriptableObject
{
    public const int LevelCount = 20;

    public LevelData[] levels;

    public LevelData GetLevel(int levelNumber) => levels[(levelNumber - 1) % levels.Length];
}
