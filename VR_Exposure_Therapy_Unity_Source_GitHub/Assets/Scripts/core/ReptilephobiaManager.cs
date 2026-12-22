using UnityEngine;

public class ReptilephobiaManager : MonoBehaviour
{
    public Transform xrOrigin;

    public Transform stage1Spawn;
    public Transform stage2Spawn;
    public Transform stage3Spawn;

    public void GoToStage1()
    {
        xrOrigin.position = stage1Spawn.position;
        xrOrigin.rotation = stage1Spawn.rotation;
    }

    public void GoToStage2()
    {
        xrOrigin.position = stage2Spawn.position;
        xrOrigin.rotation = stage2Spawn.rotation;
    }

    public void GoToStage3()
    {
        xrOrigin.position = stage3Spawn.position;
        xrOrigin.rotation = stage3Spawn.rotation;
    }
}