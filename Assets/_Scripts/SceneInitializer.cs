using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class SceneInitializer : MonoBehaviour
{
    [Header("Addressables Keys")]
    [SerializeField] private string levelKey = "level_prefab";
    [SerializeField] private string playerKey = "player_prefab";

    private void Start()
    {
        Debug.Log("[SceneInitializer] Starting scene setup...");
        LoadLevel();
    }
    
    // Loading the Level
    private void LoadLevel()
    {
        Addressables.InstantiateAsync(levelKey).Completed += OnLevelLoaded;
    }

    private void OnLevelLoaded(AsyncOperationHandle<GameObject> op)
    {
        if (op.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("[SceneInitializer] Failed to load level prefab.");
            return;
        }

        GameObject level = op.Result;
        Debug.Log("[SceneInitializer] Level loaded.");
        
        SetupLootSpawner(level);
        
        LoadPlayer();
    }

    private void SetupLootSpawner(GameObject level)
    {
        LootSpawner spawner = FindAnyObjectByType<LootSpawner>();
        if (spawner == null)
        {
            Debug.LogWarning("[SceneInitializer] No LootSpawner found in scene.");
            return;
        }

        // LootZones colliders need tag as "LootSpawn"
        var spawnZones = level.GetComponentsInChildren<Collider>();

        var validZones = new System.Collections.Generic.List<Collider>();
        foreach (var col in spawnZones)
        {
            if (col.CompareTag("LootSpawn"))
                validZones.Add(col);
        }

        if (validZones.Count == 0)
        {
            Debug.LogWarning("[SceneInitializer] No spawn zones in level.");
        }

        spawner.lootSpawnPoints = validZones.ToArray();
        spawner.SpawnInitialLoot();

        Debug.Log("[SceneInitializer] SpawnPoints set for LootSpawner.");
    }
    //load the player

    private void LoadPlayer()
    {
        Addressables.InstantiateAsync(playerKey).Completed += OnPlayerLoaded;
    }

    private void OnPlayerLoaded(AsyncOperationHandle<GameObject> op)
    {
        if (op.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("[SceneInitializer] Failed to load player prefab.");
            return;
        }

        GameObject player = op.Result;

        Transform spawnPoint = GameObject.FindWithTag("PlayerSpawn")?.transform;
        if (spawnPoint != null)
            player.transform.position = spawnPoint.position;

        var movement = player.GetComponent<PlayerMovement>();
        GameManager.Instance.player = movement;

        movement.enabled = true;
        
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("[SceneInitializer] Player loaded");
    }


}
