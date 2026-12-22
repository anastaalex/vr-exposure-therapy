using UnityEngine;

public class ReptileStraightWalker : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 0.25f;
    public float travelDistance = 5f;

    [Header("Ground Following")]
    public LayerMask groundLayer;
    public float raycastHeight = 1f;
    public float raycastDistance = 3f;
    public float groundOffset = 0.02f;

    [Header("Slope Alignment")]
    public bool alignToSlope = true;
    public float rotationSmoothness = 8f;

    private Vector3 startPosition;
    private bool moving = true;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (!moving)
            return;

        // Move forward
        transform.position += transform.forward * moveSpeed * Time.deltaTime;

        // Follow the ground
        FollowGround();

        // Stop after travelling selected distance
        Vector3 horizontalStart = new Vector3(
            startPosition.x,
            0f,
            startPosition.z
        );

        Vector3 horizontalCurrent = new Vector3(
            transform.position.x,
            0f,
            transform.position.z
        );

        if (Vector3.Distance(horizontalStart, horizontalCurrent) >= travelDistance)
        {
            moving = false;
        }
    }

    void FollowGround()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * raycastHeight;

        if (Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out RaycastHit hit,
            raycastDistance,
            groundLayer))
        {
            // Keep lizard on the ground
            Vector3 newPosition = transform.position;
            newPosition.y = hit.point.y + groundOffset;
            transform.position = newPosition;

            // Rotate lizard to match slope
            if (alignToSlope)
            {
                Vector3 slopeForward =
                    Vector3.ProjectOnPlane(transform.forward, hit.normal).normalized;

                Quaternion targetRotation =
                    Quaternion.LookRotation(slopeForward, hit.normal);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSmoothness * Time.deltaTime
                );
            }
        }
    }
}