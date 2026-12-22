using UnityEngine;

public class ReptileStageController : MonoBehaviour
{
    [Header("References")]
    public Transform xrOrigin;

    public Transform stage1Spawn;
    public Transform stage2Spawn;
    public Transform stage3Spawn;

    private CharacterController characterController;

    private void Start()
    {
        if (xrOrigin != null)
            characterController = xrOrigin.GetComponent<CharacterController>();
    }

    public void GoToStage1()
    {
        MoveRig(stage1Spawn);
    }

    public void GoToStage2()
    {
        MoveRig(stage2Spawn);
    }

    public void GoToStage3()
    {
        MoveRig(stage3Spawn);
    }

    private void MoveRig(Transform target)
    {
        if (xrOrigin == null || target == null)
            return;

        if (characterController != null)
            characterController.enabled = false;

        xrOrigin.position = target.position;
        xrOrigin.rotation = target.rotation;

        if (characterController != null)
            characterController.enabled = true;
    }
}