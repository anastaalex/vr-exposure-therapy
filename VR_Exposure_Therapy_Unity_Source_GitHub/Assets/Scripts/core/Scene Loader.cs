using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Debug.Log("Loading scene: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    public void LoadLobby()
    {
        Debug.Log("Loading Lobby");
        SceneManager.LoadScene("Lobby");
    }

    public void QuitApplication()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
