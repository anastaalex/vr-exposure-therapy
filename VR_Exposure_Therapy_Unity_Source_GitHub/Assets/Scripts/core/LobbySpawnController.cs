using UnityEngine;

public class LobbySpawnController : MonoBehaviour
{
    [SerializeField] private Transform xrOrigin;
    [SerializeField] private Transform lobbySpawn;

    private CharacterController characterController;
    private VRRigGravity rigGravity;

    private void Start()
    {
        if (xrOrigin == null || lobbySpawn == null)
        {
            Debug.LogError("Lobby Spawn references are missing.");
            return;
        }

        characterController = xrOrigin.GetComponent<CharacterController>();
        rigGravity = xrOrigin.GetComponent<VRRigGravity>();

        if (characterController != null)
            characterController.enabled = false;

        xrOrigin.position = lobbySpawn.position;
        xrOrigin.rotation = lobbySpawn.rotation;

        if (characterController != null)
            characterController.enabled = true;

        if (rigGravity != null)
            rigGravity.ResetVerticalVelocity();
    }
}