using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class VRRigGravity : MonoBehaviour
{
    public LayerMask groundLayers;
    public float standingHeight = 1.65f;
    public float capsuleRadius = 0.25f;
    public float gravity = -9.81f;
    public float groundCheckDistance = 1.0f;
    public float groundSnapOffset = 0.0f;
    public float groundedStickForce = -2f;

    private CharacterController characterController;
    private float verticalVelocity;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        ApplyFixedHeight();
    }

    void Update()
    {
        if (characterController == null)
            return;

        ApplyFixedHeight();
        ApplyGroundingAndGravity();
    }

    private void ApplyFixedHeight()
    {
        characterController.height = standingHeight;
        characterController.radius = capsuleRadius;
        characterController.center = new Vector3(0f, standingHeight / 2f, 0f);
    }

    private void ApplyGroundingAndGravity()
    {
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;

        bool isGrounded = Physics.Raycast(
            rayStart,
            Vector3.down,
            out RaycastHit hit,
            groundCheckDistance,
            groundLayers
        );

        if (isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = groundedStickForce;

            float desiredY = hit.point.y + groundSnapOffset;
            Vector3 pos = transform.position;

            if (pos.y < desiredY)
                pos.y = desiredY;

            transform.position = pos;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
            characterController.Move(Vector3.up * verticalVelocity * Time.deltaTime);
        }
    }

    public void ResetVerticalVelocity()
    {
        verticalVelocity = 0f;
    }
}