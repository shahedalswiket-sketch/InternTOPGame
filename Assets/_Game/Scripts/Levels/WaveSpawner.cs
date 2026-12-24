using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// spawns the waves and tells GameManager when they are all dead
public class WaveSpawner : MonoBehaviour
{
    public Player player;
    [Tooltip("Circle shown where an enemy is about to appear.")]
    public Telegraph spawnMarker;
    public float markerTime = 0.8f;
    public float timeBetweenWaves = 1f;
    [Tooltip("Enemies never appear closer to the player than this.")]
    public float safeDistance = 5f;

    public int WaveIndex { get; private set; }
    public int AliveCount => alive.Count;
    public event Action OnAllWavesCleared;
    public event Action<Boss> OnBossSpawned;

    private readonly List<Enemy> alive = new List<Enemy>();

    public void StartWaves(LevelData level, Arena arena)
    {
        StopWaves();
        StartCoroutine(RunWaves(level, arena));
    }

    public void StopWaves()
    {
        StopAllCoroutines();
        alive.Clear();
    }

    private IEnumerator RunWaves(LevelData level, Arena arena)
    {
        for (WaveIndex = 0; WaveIndex < level.waves.Count; WaveIndex++)
        {
            yield return SpawnWave(level.waves[WaveIndex], level.statMultiplier, arena);
            // uncomment to see in the Console: wave number
            // Debug.Log("Wave " + (WaveIndex + 1) + "/" + level.waves.Count + "  enemies: " + alive.Count);
            while (alive.Count > 0) yield return null;
            yield return new WaitForSeconds(timeBetweenWaves);
        }
        OnAllWavesCleared?.Invoke();
    }

    private IEnumerator SpawnWave(Wave wave, float multiplier, Arena arena)
    {
        List<Transform> points = ChoosePoints(arena);
        List<(Enemy prefab, Vector3 position)> plan = new List<(Enemy, Vector3)>();
        int pointIndex = 0;

        foreach (WaveEntry entry in wave.enemies)
        {
            int amount = entry.enemyPrefab.stats.ScaledAmount(entry.count, multiplier);
            int groupSize = Mathf.Max(1, entry.enemyPrefab.stats.enemiesPerUnit);
            for (int i = 0; i < amount; i++)
            {
                // swarmers spawn as a group
                if (i % groupSize == 0) pointIndex++;
                Vector3 point = points[(pointIndex - 1) % points.Count].position;
                int ring = (pointIndex - 1) / points.Count * groupSize + i % groupSize;
                plan.Add((entry.enemyPrefab, FreeSpotNear(point, ring)));
            }
        }

        foreach ((Enemy _, Vector3 position) in plan)
            Telegraph.Circle(spawnMarker, position, 0.7f, markerTime);
        yield return new WaitForSeconds(markerTime);

        foreach ((Enemy prefab, Vector3 position) in plan)
        {
            Quaternion facing = Quaternion.LookRotation(FlatDirection(position, player.transform.position));
            Enemy enemy = Instantiate(prefab, position, facing, arena.transform);
            enemy.Init(player, multiplier, arena.Paths);
            enemy.OnDied += e => alive.Remove(e);
            alive.Add(enemy);
            if (enemy is Boss boss) OnBossSpawned?.Invoke(boss);
        }
    }

    // far from the player, random order
    private List<Transform> ChoosePoints(Arena arena)
    {
        List<Transform> points = new List<Transform>();
        foreach (Transform point in arena.spawnPoints)
            if (Vector3.Distance(point.position, player.transform.position) >= safeDistance)
                points.Add(point);
        if (points.Count == 0) points.AddRange(arena.spawnPoints);

        for (int i = points.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (points[i], points[j]) = (points[j], points[i]);
        }
        return points;
    }

    private static Vector3 FreeSpotNear(Vector3 point, int index)
    {
        if (index == 0) return point;
        for (int attempt = 0; attempt < 8; attempt++)
        {
            Vector3 offset = Quaternion.Euler(0f, (index + attempt) * 45f, 0f) * Vector3.forward * 1.2f;
            Vector3 spot = point + offset;
            if (!Physics.CheckSphere(spot + Vector3.up, StandardBody.Radius, Layers.WallMask)) return spot;
        }
        return point;
    }

    private static Vector3 FlatDirection(Vector3 from, Vector3 to)
    {
        Vector3 direction = to - from;
        direction.y = 0f;
        return direction.sqrMagnitude > 0.01f ? direction : Vector3.back;
    }
}
