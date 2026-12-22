using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class VRSwimmingController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform head;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference ascendAction;
    [SerializeField] private InputActionReference descendAction;
    [SerializeField] private VRRigGravity rigGravity;

    [Header("Swimming")]
    [SerializeField] private float swimSpeed = 1.4f;
    [SerializeField] private float verticalSwimSpeed = 1.0f;
    [SerializeField] private float sinkingSpeed = 0.18f;
    [SerializeField] private float waterDrag = 4f;
    [SerializeField] private float surfaceOffset = 0.15f;

    [Header("Comfort")]
    [SerializeField] private float acceleration = 3f;
    [SerializeField] private bool allowVerticalSwimming = true;

    private CharacterController controller;
    private Vector3 currentVelocity;
    private bool isInWater;
    private float waterSurfaceY;

    public bool IsInWater => isInWater;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (rigGravity == null)
            rigGravity = GetComponent<VRRigGravity>();
    }

    private void OnEnable()
    {
        moveAction?.action.Enable();
        ascendAction?.action.Enable();
        descendAction?.action.Enable();
    }

    private void OnDisable()
    {
        moveAction?.action.Disable();
        ascendAction?.action.Disable();
        descendAction?.action.Disable();
    }

    private void Update()
    {
        if (!isInWater || controller == null || head == null)
            return;

        Swim();
    }

    private void Swim()
    {
        Vector2 input = moveAction != null
            ? moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;

        Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(head.right, Vector3.up).normalized;

        Vector3 desiredVelocity =
            (forward * input.y + right * input.x) * swimSpeed;

        float verticalInput = 0f;

        if (allowVerticalSwimming)
        {
            if (ascendAction != null && ascendAction.action.IsPressed())
                verticalInput += 1f;

            if (descendAction != null && descendAction.action.IsPressed())
                verticalInput -= 1f;
        }

        if (Mathf.Approximately(verticalInput, 0f))
            desiredVelocity.y = -sinkingSpeed;
        else
            desiredVelocity.y = verticalInput * verticalSwimSpeed;

        currentVelocity = Vector3.Lerp(
            currentVelocity,
            desiredVelocity,
            acceleration * Time.deltaTime
        );

        currentVelocity = Vector3.ClampMagnitude(
            currentVelocity,
            swimSpeed + verticalSwimSpeed
        );

        controller.Move(currentVelocity * Time.deltaTime);

        // Αποτρέπει την κάμερα από το να βγαίνει πολύ πάνω από το νερό
        if (head.position.y > waterSurfaceY + surfaceOffset &&
            currentVelocity.y > 0f)
        {
            currentVelocity.y = 0f;
        }
    }

    public void EnterWater(float surfaceY)
    {
        isInWater = true;
        waterSurfaceY = surfaceY;
        currentVelocity = Vector3.zero;

        if (rigGravity != null)
            rigGravity.enabled = false;
    }

    public void ExitWater()
    {
        isInWater = false;
        currentVelocity = Vector3.zero;

        if (rigGravity != null)
        {
            rigGravity.ResetVerticalVelocity();
            rigGravity.enabled = true;
        }
    }
}