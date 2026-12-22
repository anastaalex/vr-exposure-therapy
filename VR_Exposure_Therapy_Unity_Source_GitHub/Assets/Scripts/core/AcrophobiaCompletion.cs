using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AcrophobiaCompletion : MonoBehaviour
{
    public string sceneToLoad = "Lobby";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CompleteLevel();
        }
    }

    void CompleteLevel()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}