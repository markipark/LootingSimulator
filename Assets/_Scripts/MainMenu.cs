using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        Debug.Log("Clicking buttons should do stuff");
        Addressables.LoadSceneAsync("scene_MainScene", LoadSceneMode.Single);
    }

    public void QuitGame()
    {
        Debug.Log("Game not liked, i quit");
        Application.Quit();
    }
}