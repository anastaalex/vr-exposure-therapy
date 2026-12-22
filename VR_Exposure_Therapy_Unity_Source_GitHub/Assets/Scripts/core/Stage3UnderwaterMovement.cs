using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Stage3UnderwaterMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform head;
    [SerializeField] private InputActionReference moveAction;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.2f;
    [SerializeField] private float verticalSpeed = 0.8f;

    [Header("Vertical Controls")]
    [SerializeField] private Key keyboardUp = Key.E;
    [SerializeField] private Key keyboardDown = Key.Q;

    private CharacterController characterController;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.action.Enable();
    }

    private void Update()
    {
        if (head == null || characterController == null)
            return;

        Vector2 input = Vector2.zero;

        if (moveAction != null)
            input = moveAction.action.ReadValue<Vector2>();

        Vector3 forward = head.forward.normalized;
        Vector3 right = head.right.normalized;

        Vector3 movement =
            forward * input.y +
            right * input.x;

        movement *= moveSpeed;

        // Emulator controls
        if (Keyboard.current != null)
        {
            if (Keyboard.current[keyboardUp].isPressed)
                movement += Vector3.up * verticalSpeed;

            if (Keyboard.current[keyboardDown].isPressed)
                movement += Vector3.down * verticalSpeed;
        }

        characterController.Move(movement * Time.deltaTime);
    }
}