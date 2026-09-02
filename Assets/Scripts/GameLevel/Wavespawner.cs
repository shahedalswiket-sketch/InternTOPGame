using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    public GameObject enemyPrefab;
    public int count = 1;
}

[System.Serializable]
public class Wave
{
    public List<EnemySpawnEntry> enemies = new List<EnemySpawnEntry>();
}

public class WaveSpawner : MonoBehaviour
{
    [Header("Waves (in order) - design these per GDD section 6b's tier table")]
    public List<Wave> waves = new List<Wave>();

    [Header("Spawn Points")]
    public List<Transform> spawnPoints = new List<Transform>();

    public int waveCount => waves.Count;

    public System.Action OnAllWavesCleared;

    private int currentWaveIndex = -1;
    private readonly List<GameObject> aliveEnemies = new List<GameObject>();

    public void StartWaves()
    {
        currentWaveIndex = -1;
        SpawnNextWave();
    }

    private void SpawnNextWave()
    {
        currentWaveIndex++;

        if (currentWaveIndex >= waves.Count)
        {
            OnAllWavesCleared?.Invoke();
            return;
        }

        SpawnWave();
    }

    public void SpawnWave()
    {
        aliveEnemies.Clear();
        Wave wave = waves[currentWaveIndex];

        foreach (EnemySpawnEntry entry in wave.enemies)
        {
            for (int i = 0; i < entry.count; i++)
            {
                Transform point = spawnPoints.Count > 0
                    ? spawnPoints[Random.Range(0, spawnPoints.Count)]
                    : transform;

                GameObject enemyObj = Instantiate(entry.enemyPrefab, point.position, Quaternion.identity);
                aliveEnemies.Add(enemyObj);

                Enemy enemy = enemyObj.GetComponent<Enemy>();
                if (enemy != null)
                    StartCoroutine(WatchEnemy(enemy));
            }
        }
    }

    private IEnumerator WatchEnemy(Enemy enemy)
    {
        while (enemy != null && enemy.state != EnemyState.Dead)
            yield return null;

        if (enemy != null)
            aliveEnemies.Remove(enemy.gameObject);

        CheckWaveCleared();
    }

    private void CheckWaveCleared()
    {
        aliveEnemies.RemoveAll(e => e == null);
        if (aliveEnemies.Count == 0)
            OnWaveCleared();
    }

    public void OnWaveCleared()
    {
        SpawnNextWave();
    }
}