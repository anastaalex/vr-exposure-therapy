using UnityEngine;
using UnityEngine.SceneManagement;

public class ReptileSceneLoader : MonoBehaviour
{
    public void LoadStage2()
    {
        SceneManager.LoadScene("Reptilephobia_Stage2");
    }

    public void LoadStage3()
    {
        SceneManager.LoadScene("Reptilephobia_Stage3");
    }

    public void LoadLobby()
    {
        SceneManager.LoadScene("Lobby");
    }
}