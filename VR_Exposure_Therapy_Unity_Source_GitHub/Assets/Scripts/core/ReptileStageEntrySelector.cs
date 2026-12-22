using UnityEngine;
using UnityEngine.SceneManagement;

public class ReptileStageEntrySelector : MonoBehaviour
{
    public void LoadStage2()
    {
        SceneManager.LoadScene("Reptilephobia_Stage2");
    }

    public void LoadLobby()
    {
        SceneManager.LoadScene("Lobby");
    }
}