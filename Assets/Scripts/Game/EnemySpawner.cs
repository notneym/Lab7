using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyController fieldEnemyPrefab;
    [SerializeField] private EnemyController swampEnemyPrefab;

    [SerializeField] private Transform[] fieldSpawnPoints;
    [SerializeField] private Transform[] swampSpawnPoints;

    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxEnemies = 15;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnRandomEnemy();
        }
    }

    private void SpawnRandomEnemy()
    {
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);

        if (enemies.Length >= maxEnemies)
            return;

        bool spawnFieldEnemy = Random.value > 0.5f;

        if (spawnFieldEnemy)
            Spawn(fieldEnemyPrefab, fieldSpawnPoints);
        else
            Spawn(swampEnemyPrefab, swampSpawnPoints);
    }

    private void Spawn(EnemyController prefab, Transform[] points)
    {
        if (prefab == null || points == null || points.Length == 0)
            return;

        int index = Random.Range(0, points.Length);
        Instantiate(prefab, points[index].position, Quaternion.identity);
    }
}