using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TempleCobraSequence : MonoBehaviour
{
    [Header("Cobra")]
    public Transform cobra;
    public Transform startPoint;
    public Transform endPoint;

    [Header("Movement")]
    public float approachDuration = 18f;

    [Header("Scale")]
    public float startScaleMultiplier = 5f;
    public float endScaleMultiplier = 0.08f;

    [Range(0f, 1f)]
    public float shrinkStart = 0.55f;

    [Header("Rotation")]
    public bool faceMovementDirection = true;

    public Vector3 modelRotationOffset =
        new Vector3(0f, 90f, 0f);

    [Header("End Pause")]
    public float endPauseDuration = 1.5f;

    [Header("Audio")]
    public AudioSource cobraAudioSource;
    public AudioClip cobraSound;

    public AudioSource completionAudioSource;
    public AudioClip completionSound;

    [Header("Events")]
    public UnityEvent onSequenceStarted;
    public UnityEvent onSequenceCompleted;

    [Header("Completion")]
    public GameObject exitToLobbyButton;

    private Vector3 originalScale;
    private bool sequenceStarted;

    private void Awake()
    {
        if (cobra != null)
        {
            originalScale = cobra.localScale;

            if (startPoint != null)
                cobra.position = startPoint.position;

            cobra.localScale =
                originalScale * startScaleMultiplier;

            cobra.gameObject.SetActive(false);
        }

        if (exitToLobbyButton != null)
            exitToLobbyButton.SetActive(false);
    }

    public void StartCobraSequence()
    {
        if (sequenceStarted)
            return;

        if (cobra == null ||
            startPoint == null ||
            endPoint == null)
        {
            Debug.LogWarning(
                "TempleCobraSequence: Missing Cobra, StartPoint or EndPoint."
            );

            return;
        }

        sequenceStarted = true;

        cobra.gameObject.SetActive(true);

        cobra.position = startPoint.position;

        cobra.localScale =
            originalScale * startScaleMultiplier;

        SetCobraDirection();

        if (cobraAudioSource != null && cobraSound != null)
            cobraAudioSource.PlayOneShot(cobraSound);

        onSequenceStarted?.Invoke();

        StartCoroutine(ApproachRoutine());
    }

    private void SetCobraDirection()
    {
        if (!faceMovementDirection)
            return;

        Vector3 direction =
            endPoint.position - startPoint.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion movementRotation =
            Quaternion.LookRotation(
                direction.normalized
            );

        Quaternion offsetRotation =
            Quaternion.Euler(
                modelRotationOffset
            );

        cobra.rotation =
            movementRotation * offsetRotation;
    }

    private IEnumerator ApproachRoutine()
    {
        Vector3 startPosition =
            startPoint.position;

        Vector3 endPosition =
            endPoint.position;

        float elapsed = 0f;

        while (elapsed < approachDuration)
        {
            elapsed += Time.deltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed / approachDuration
                );

            float movementT =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    t
                );

            cobra.position =
                Vector3.Lerp(
                    startPosition,
                    endPosition,
                    movementT
                );

            HandleScale(t);

            yield return null;
        }

        cobra.position = endPosition;

        cobra.localScale =
            originalScale * endScaleMultiplier;

        if (endPauseDuration > 0f)
        {
            yield return new WaitForSeconds(
                endPauseDuration
            );
        }

        if (completionAudioSource != null &&
            completionSound != null)
        {
            completionAudioSource.PlayOneShot(
                completionSound
            );
        }

        if (exitToLobbyButton != null)
        {
            exitToLobbyButton.SetActive(true);
        }

        onSequenceCompleted?.Invoke();
    }

    private void HandleScale(float t)
    {
        if (t < shrinkStart)
        {
            cobra.localScale =
                originalScale *
                startScaleMultiplier;

            return;
        }

        float shrinkT =
            Mathf.InverseLerp(
                shrinkStart,
                1f,
                t
            );

        shrinkT =
            shrinkT * shrinkT;

        float scaleMultiplier =
            Mathf.Lerp(
                startScaleMultiplier,
                endScaleMultiplier,
                shrinkT
            );

        cobra.localScale =
            originalScale *
            scaleMultiplier;
    }
}