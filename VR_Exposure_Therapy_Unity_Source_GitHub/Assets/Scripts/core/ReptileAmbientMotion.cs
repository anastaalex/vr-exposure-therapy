using UnityEngine;

public class ReptileAmbientMotion : MonoBehaviour
{
    [Header("Breathing")]
    [SerializeField] private bool enableBreathing = true;
    [SerializeField] private float breathingSpeed = 1.2f;
    [SerializeField] private float breathingAmount = 0.008f;

    [Header("Body Movement")]
    [SerializeField] private bool enableBodyMovement = true;
    [SerializeField] private float bodyMoveSpeed = 0.35f;
    [SerializeField] private float bodyRotationAmount = 1.0f;

    [Header("Variation")]
    [SerializeField] private bool randomizeStart = true;

    private Vector3 originalScale;
    private Quaternion originalRotation;
    private float timeOffset;

    private void Start()
    {
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;

        if (randomizeStart)
        {
            timeOffset = Random.Range(0f, 10f);
        }
    }

    private void Update()
    {
        float t = Time.time + timeOffset;

        // BREATHING
        if (enableBreathing)
        {
            float breath =
                Mathf.Sin(t * breathingSpeed) * breathingAmount;

            transform.localScale = new Vector3(
                originalScale.x * (1f + breath * 0.4f),
                originalScale.y * (1f + breath),
                originalScale.z * (1f + breath * 0.6f)
            );
        }
        else
        {
            transform.localScale = originalScale;
        }

        // SUBTLE BODY MOVEMENT
        if (enableBodyMovement)
        {
            float yaw =
                Mathf.Sin(t * bodyMoveSpeed) *
                bodyRotationAmount;

            float pitch =
                Mathf.Sin(t * bodyMoveSpeed * 0.63f) *
                bodyRotationAmount * 0.4f;

            transform.localRotation =
                originalRotation *
                Quaternion.Euler(pitch, yaw, 0f);
        }
        else
        {
            transform.localRotation = originalRotation;
        }
    }

    private void OnDisable()
    {
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
    }
}