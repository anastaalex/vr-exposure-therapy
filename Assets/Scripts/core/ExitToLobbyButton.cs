using UnityEngine;
using UnityEngine.SceneManagement;

public class ReptileExitToLobby : MonoBehaviour
{
    public string lobbySceneName = "Lobby";

    public void GoToLobby()
    {
        SceneManager.LoadScene(lobbySceneName);
    }
}