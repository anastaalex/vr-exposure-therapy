using UnityEngine;

public class RattlesnakeAmbientMotion : MonoBehaviour
{
    [Header("References")]
    public Transform headBone;
    public Transform rattleBone;

    [Header("Head Motion")]
    public float headYawAmount = 5f;
    public float headPitchAmount = 2f;
    public float headMoveSpeed = 0.35f;

    [Header("Rattle Motion")]
    public bool enableRattle = true;
    public float rattleAmount = 8f;
    public float rattleSpeed = 14f;

    [Header("Rattle Timing")]
    public float minRattleInterval = 5f;
    public float maxRattleInterval = 12f;
    public float rattleDuration = 0.7f;

    private Quaternion originalHeadRotation;
    private Quaternion originalRattleRotation;

    private float nextRattleTime;
    private float rattleEndTime;
    private bool rattling;

    private void Start()
    {
        if (headBone != null)
            originalHeadRotation = headBone.localRotation;

        if (rattleBone != null)
            originalRattleRotation = rattleBone.localRotation;

        ScheduleNextRattle();
    }

    private void Update()
    {
        AnimateHead();
        AnimateRattle();
    }

    private void AnimateHead()
    {
        if (headBone == null)
            return;

        float yaw =
            Mathf.Sin(Time.time * headMoveSpeed) * headYawAmount;

        float pitch =
            Mathf.Sin(Time.time * headMoveSpeed * 0.63f) * headPitchAmount;

        headBone.localRotation =
            originalHeadRotation *
            Quaternion.Euler(pitch, yaw, 0f);
    }

    private void AnimateRattle()
    {
        if (!enableRattle || rattleBone == null)
            return;

        if (!rattling && Time.time >= nextRattleTime)
        {
            rattling = true;
            rattleEndTime = Time.time + rattleDuration;
        }

        if (rattling)
        {
            float shake =
                Mathf.Sin(Time.time * rattleSpeed) * rattleAmount;

            rattleBone.localRotation =
                originalRattleRotation *
                Quaternion.Euler(0f, 0f, shake);

            if (Time.time >= rattleEndTime)
            {
                rattling = false;
                rattleBone.localRotation = originalRattleRotation;
                ScheduleNextRattle();
            }
        }
    }

    private void ScheduleNextRattle()
    {
        nextRattleTime =
            Time.time + Random.Range(minRattleInterval, maxRattleInterval);
    }

    private void OnDisable()
    {
        if (headBone != null)
            headBone.localRotation = originalHeadRotation;

        if (rattleBone != null)
            rattleBone.localRotation = originalRattleRotation;
    }
}