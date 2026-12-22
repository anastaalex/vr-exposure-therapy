using UnityEngine;

public class TempleVRLeverTrigger : MonoBehaviour
{
    [Header("Lever Animation")]
    public Animator leverAnimator;
    public string triggerName = "PullLever";

    [Header("Cobra Sequence")]
    public TempleCobraSequence cobraSequence;

    [Header("Timing")]
    public float cobraStartDelay = 0.9f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip leverSound;

    private bool activated = false;

    public void ActivateLever()
    {
        if (activated)
            return;

        if (leverAnimator == null)
        {
            Debug.LogError(
                "TempleVRLeverTrigger: Lever Animator is NOT assigned!"
            );

            return;
        }

        if (leverAnimator.runtimeAnimatorController == null)
        {
            Debug.LogError(
                "TempleVRLeverTrigger: Animator has NO Runtime Animator Controller!"
            );

            return;
        }

        activated = true;

        leverAnimator.SetTrigger(triggerName);

        if (audioSource != null && leverSound != null)
            audioSource.PlayOneShot(leverSound);

        Invoke(nameof(StartCobra), cobraStartDelay);
    }

    private void StartCobra()
    {
        if (cobraSequence != null)
        {
            cobraSequence.StartCobraSequence();
        }
        else
        {
            Debug.LogError(
                "TempleVRLeverTrigger: Cobra Sequence is NOT assigned!"
            );
        }
    }
}