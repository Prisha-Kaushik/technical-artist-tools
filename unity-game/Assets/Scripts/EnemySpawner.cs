using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 1.0f;
    public float spawnRadius = 12f;
    public int maxEnemies = 30;

    int currentCount = 0;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while(true)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (currentCount >= maxEnemies) continue;
            Vector3 pos = transform.position + new Vector3(Random.Range(-spawnRadius, spawnRadius), 0, Random.Range(-spawnRadius, spawnRadius));
            GameObject e = Instantiate(enemyPrefab, pos, Quaternion.identity);
            currentCount++;
            e.GetComponent<Enemy>().onDestroy += () => currentCount--;
        }
    }
}