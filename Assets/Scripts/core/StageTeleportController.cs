using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageTeleportController : MonoBehaviour
{
    [Header("References")]
    public Transform xrOrigin;
    public Transform mainSpawn;
    public Transform stage1Spawn;
    public Transform stage2Spawn;
    public Transform stage3Spawn;

    [Header("Settings")]
    public float standingHeight = 1.7f;

    private CharacterController characterController;
    private VRRigGravity rigGravity;

    void Start()
    {
        if (xrOrigin != null)
        {
            characterController = xrOrigin.GetComponent<CharacterController>();
            rigGravity = xrOrigin.GetComponent<VRRigGravity>();
        }
    }

    public void GoToMainSpawn()
    {
        MoveRig(mainSpawn);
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

    public void ReturnToLobby()
    {
        SceneManager.LoadScene("Lobby");
    }

    private void MoveRig(Transform target)
    {
        if (xrOrigin == null || target == null)
            return;

        if (characterController != null)
            characterController.enabled = false;

        Vector3 targetPosition = target.position;
        targetPosition.y += 0.05f;

        xrOrigin.position = targetPosition;
        xrOrigin.rotation = target.rotation;

        if (characterController != null)
            characterController.enabled = true;

        if (rigGravity != null)
            rigGravity.ResetVerticalVelocity();
    }
}