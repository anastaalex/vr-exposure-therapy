using UnityEngine;
using UnityEngine.SceneManagement;

public class ThalassophobiaStageController : MonoBehaviour
{
    [Header("Stage 1 - Same Scene")]
    [SerializeField] private Transform xrOrigin;
    [SerializeField] private Transform stage1Spawn;

    [Header("Scene Names")]
    [SerializeField] private string stage2SceneName = "Thalassophobia_Stage2";
    [SerializeField] private string stage3SceneName = "Thalassophobia_Stage3";
    [SerializeField] private string lobbySceneName = "Lobby";

    private CharacterController characterController;
    private VRRigGravity rigGravity;

    private void Awake()
    {
        if (xrOrigin != null)
        {
            characterController = xrOrigin.GetComponent<CharacterController>();
            rigGravity = xrOrigin.GetComponent<VRRigGravity>();
        }
    }

    public void GoToStage1()
    {
        MoveRig(stage1Spawn);
    }

    public void GoToStage2()
    {
        LoadScene(stage2SceneName);
    }

    public void GoToStage3()
    {
        LoadScene(stage3SceneName);
    }

    public void ReturnToLobby()
    {
        LoadScene(lobbySceneName);
    }

    private void MoveRig(Transform target)
    {
        if (xrOrigin == null || target == null)
        {
            Debug.LogWarning("XR Origin ή Stage 1 Spawn δεν έχει οριστεί.");
            return;
        }

        if (characterController != null)
            characterController.enabled = false;

        xrOrigin.SetPositionAndRotation(target.position, target.rotation);

        if (characterController != null)
            characterController.enabled = true;

        if (rigGravity != null)
            rigGravity.ResetVerticalVelocity();
    }

    private void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Το όνομα της scene είναι κενό.");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}