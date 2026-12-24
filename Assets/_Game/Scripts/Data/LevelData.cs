using System;
using System.Collections.Generic;
using UnityEngine;

public enum ArenaSize { Small, Medium, Large }

[Serializable]
public class WaveEntry
{
    public Enemy enemyPrefab;
    [Min(1)] public int count = 1;
}

[Serializable]
public class Wave
{
    public List<WaveEntry> enemies = new List<WaveEntry>();
}

[CreateAssetMenu(fileName = "Level", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    public ArenaSize arenaSize = ArenaSize.Small;
    [Tooltip("Optional: a special arena for this level. Empty = the normal one for its size.")]
    public Arena customArena;
    [Tooltip("Prefab holding this level's walls and traps. Open it to move them.")]
    public GameObject obstacleLayout;
    [Tooltip("Multiplies each enemy's own scaling stat (see its EnemyStats asset).")]
    [Range(1f, 2.5f)] public float statMultiplier = 1f;
    public List<Wave> waves = new List<Wave>();
}
