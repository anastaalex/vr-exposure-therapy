using System.Collections;
using UnityEngine;

public class LobbyAudioSequence : MonoBehaviour
{
    [Header("Intro Monologue")]
    public AudioSource monologueSource;
    public AudioClip monologueClip;

    [Header("Lobby Music")]
    public AudioSource musicSource;
    public AudioClip lobbyMusicClip;

    [Header("Settings")]
    public float musicFadeInDuration = 2f;
    public float targetMusicVolume = 0.25f;
    public float delayAfterMonologue = 0.5f;

    // Παραμένει true όσο τρέχει η εφαρμογή,
    // ακόμη κι αν αλλάζουμε scenes.
    private static bool introHasPlayed = false;

    private void Start()
    {
        if (introHasPlayed)
        {
            StartCoroutine(StartLobbyMusic());
        }
        else
        {
            introHasPlayed = true;
            StartCoroutine(PlayIntroSequence());
        }
    }

    private IEnumerator PlayIntroSequence()
    {
        // Σιγουρευόμαστε ότι η μουσική δεν παίζει
        if (musicSource != null)
        {
            musicSource.Stop();
            musicSource.volume = 0f;
        }

        // Παίζει ο μονόλογος
        if (monologueSource != null && monologueClip != null)
        {
            monologueSource.clip = monologueClip;
            monologueSource.loop = false;
            monologueSource.Play();

            yield return new WaitWhile(
                () => monologueSource.isPlaying
            );
        }

        if (delayAfterMonologue > 0f)
        {
            yield return new WaitForSeconds(
                delayAfterMonologue
            );
        }

        yield return StartCoroutine(
            StartLobbyMusic()
        );
    }

    private IEnumerator StartLobbyMusic()
    {
        if (musicSource == null || lobbyMusicClip == null)
            yield break;

        musicSource.clip = lobbyMusicClip;
        musicSource.loop = true;
        musicSource.volume = 0f;
        musicSource.Play();

        if (musicFadeInDuration <= 0f)
        {
            musicSource.volume =
                targetMusicVolume;

            yield break;
        }

        float elapsed = 0f;

        while (elapsed < musicFadeInDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / musicFadeInDuration
            );

            musicSource.volume =
                Mathf.Lerp(
                    0f,
                    targetMusicVolume,
                    t
                );

            yield return null;
        }

        musicSource.volume =
            targetMusicVolume;
    }
}