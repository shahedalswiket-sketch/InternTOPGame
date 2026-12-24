using UnityEngine;

// short lists loop until level 20 (Phase 1 uses 5)
[CreateAssetMenu(fileName = "LevelSet", menuName = "Game/Level Set")]
public class LevelSet : ScriptableObject
{
    public const int LevelCount = 20;

    public LevelData[] levels;

    public LevelData GetLevel(int levelNumber) => levels[(levelNumber - 1) % levels.Length];
}
