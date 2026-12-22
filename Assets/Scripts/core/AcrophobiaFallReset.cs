using UnityEngine;

public class AcrophobiaFallResetTrigger : MonoBehaviour
{
    [Header("References")]
    public StageTeleportController stageTeleportController;
    public Transform xrOrigin;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        // Ελέγχει αν το collider ανήκει στο XR Origin
        if (other.transform == xrOrigin ||
            other.transform.IsChildOf(xrOrigin))
        {
            triggered = true;

            stageTeleportController.GoToMainSpawn();

            // Επιτρέπει μελλοντικό fall reset
            Invoke(nameof(ResetTrigger), 1f);
        }
    }

    private void ResetTrigger()
    {
        triggered = false;
    }
}