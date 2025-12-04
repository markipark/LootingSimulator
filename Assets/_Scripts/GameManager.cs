using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    public UIHandler uiHandler;
    public LootSpawner lootSpawner;
    public PlayerMovement player;

    public ScoreSystem ScoreSystem { get; private set; }
    public TimerSystem TimerSystem { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            ScoreSystem = new ScoreSystem();
            TimerSystem = new TimerSystem(90f);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        AutoWireReferences();
    }
    void AutoWireReferences()
    {
        uiHandler = Object.FindAnyObjectByType<UIHandler>();
        lootSpawner = Object.FindAnyObjectByType<LootSpawner>();
        //player = Object.FindAnyObjectByType<PlayerMovement>();
    }


    private void Update()
    {
        TimerSystem.Tick(Time.deltaTime);
    }

    // Debug menu functions
    public void ResetTimer()
    {
        TimerSystem.Reset();
    }

    public void ForceGameOver()
    {
        TimerSystem.ForceFinish();
    }
}