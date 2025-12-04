using System;
using UnityEngine;

public class DebugMenu : MonoBehaviour
{
    public static DebugMenu Instance;

    [Header("UI")]
    [SerializeField] private GameObject panel; 

    [Header("References (Auto-Detected)")]
    public GameManager gameManager;
    public UIHandler uiHandler;
    public LootSpawner lootSpawner;
    public PlayerMovement playerMovement;

    private bool isOpen = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    [Obsolete("Obsolete")]
    private void Start()
    {
        AutoDetectReferences();
    }

    
    [Obsolete("Obsolete")]
    private void AutoDetectReferences()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance;
        
        if (uiHandler == null)
            uiHandler = FindObjectOfType<UIHandler>();
        
        if (lootSpawner == null)
            lootSpawner = FindObjectOfType<LootSpawner>();
        
        if (playerMovement == null)
            playerMovement = FindObjectOfType<PlayerMovement>();
        
        if (panel == null)
        {
            Transform found = transform.Find("DebugPanel");
            if (found != null)
                panel = found.gameObject;
        }

        Debug.Log("[DebugMenu] References found.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleMenu();
        }
    }
    public void ToggleMenu()
    {
        isOpen = !isOpen;
        panel.SetActive(isOpen);

        if (isOpen)
        {
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Time.timeScale = 1f;   // <-- RESTORE TIME HERE TOO
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }


    // --------------------
    // Debug Buttons
    // --------------------

    public void AddScore()
    {
        gameManager?.ScoreSystem.AddScore(10);
    }

    public void SpawnRandomLoot()
    {
        lootSpawner?.SpawnSingleLoot();
    }

    public void ResetTimer()
    {
        gameManager?.ResetTimer();
    }

    public void EndGame()
    {
        gameManager?.ForceGameOver();
    }

    public void TogglePlayerMovement()
    {
        if (playerMovement != null)
            playerMovement.enabled = !playerMovement.enabled;
    }
}
