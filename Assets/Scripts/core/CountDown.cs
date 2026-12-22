using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Stage3Timer : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float duration = 30f;

    [Header("Completion UI")]
    [SerializeField] private GameObject completionCanvas;

    [Header("Audio")]
    [SerializeField] private AudioSource successAudio;

    [Header("Player")]
    [SerializeField] private Behaviour continuousMoveProvider;
    [SerializeField] private Behaviour underwaterMovement;

    [Header("Scene")]
    [SerializeField] private float returnDelay = 4f;
    [SerializeField] private string lobbyScene = "Lobby";

    private float timer;
    private bool finished;

    private void Start()
    {
        timer = duration;

        if (completionCanvas != null)
            completionCanvas.SetActive(false);
    }

    private void Update()
    {
        if (finished)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            finished = true;
            StartCoroutine(CompleteStage());
        }
    }

    private IEnumerator CompleteStage()
    {
        if (continuousMoveProvider != null)
            continuousMoveProvider.enabled = false;

        if (underwaterMovement != null)
            underwaterMovement.enabled = false;

        if (completionCanvas != null)
            completionCanvas.SetActive(true);

        if (successAudio != null)
            successAudio.Play();

        yield return new WaitForSeconds(returnDelay);

        SceneManager.LoadScene(lobbyScene);
    }
}