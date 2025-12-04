using UnityEngine;

public class LootSpawner : MonoBehaviour
{
    public GameObject[] lootPrefabs;
    public int lootAmount = 10;

    [HideInInspector]
    public Collider[] lootSpawnPoints;

    public void SpawnInitialLoot()
    {
        if (lootSpawnPoints == null || lootSpawnPoints.Length == 0)
        {
            Debug.LogError("[LootSpawner] No spawn points assigned!");
            return;
        }

        for (int i = 0; i < lootAmount; i++)
            SpawnSingleLoot();
    }

    public void SpawnSingleLoot()
    {
        if (lootSpawnPoints == null || lootSpawnPoints.Length == 0)
        {
            Debug.LogError("[LootSpawner] No spawn points assigned, fix ur spawnpoints mfer");
            return;
        }

        int randomSpawnPointIndex = Random.Range(0, lootSpawnPoints.Length);
        int randomLootPrefabIndex = Random.Range(0, lootPrefabs.Length);

        Collider spawnPoint = lootSpawnPoints[randomSpawnPointIndex];

        Vector3 spawnPosition = new Vector3(
            Random.Range(spawnPoint.bounds.min.x, spawnPoint.bounds.max.x),
            spawnPoint.bounds.center.y,
            Random.Range(spawnPoint.bounds.min.z, spawnPoint.bounds.max.z)
        );

        Instantiate(lootPrefabs[randomLootPrefabIndex], spawnPosition, Quaternion.identity);
        Debug.Log("[LootSpawner] LootSpawned");
    }
}