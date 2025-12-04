using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class EntryPoint : MonoBehaviour
{
    
    public static EntryPoint Instance;
    public AudioSystem AudioSystem { get; private set; }
    

    private void Start()
    {
        Debug.Log("[EntryPoint]bootstrap");

        InitializeSystems();
    }

    private void InitializeSystems()
    {
        Debug.Log("[EntryPoint] Addressables Loading");

        Addressables.InitializeAsync().Completed += op =>
        {
            Debug.Log("[EntryPoint] Addressables Cooked");

            LoadPlatformConfig();
            LoadGlobalServices();

            Debug.Log("[EntryPoint] Boot done go to Main Menu");
            LoadMainMenu();
        };
    }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            //SaveSystem = new SaveSystem();
            //InputConfig = new InputConfig();
            AudioSystem = new AudioSystem();   

            Debug.Log("[EntryPoint] systems should be ready.");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadPlatformConfig()
    {
        RuntimePlatform platform = Application.platform;

        if (platform == RuntimePlatform.Android)
            Debug.Log("[EntryPoint] Android.");
        else if (platform == RuntimePlatform.IPhonePlayer)
            Debug.Log("[EntryPoint] iOS.");
        else
            Debug.Log("[EntryPoint] PC/Web");
    }

    private void LoadGlobalServices()
    {
        // register global systems all scenes should be able to use them.
        ServiceLocator.Register<AudioSystem>(new AudioSystem());
        ServiceLocator.Register<SaveSystem>(new SaveSystem());
        ServiceLocator.Register<InputConfig>(new InputConfig());

        Debug.Log("[EntryPoint] Global done.");
    }

    private void LoadMainMenu()
    {
        Addressables.LoadSceneAsync("scene_MainMenu");
    }
}