
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float runSpeed = 6f;
    public float rotationSpeed = 120f;
    public float mouseSensitivity = 0.15f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Find Animator on Remy
        animator = GetComponentInChildren<Animator>(true);

        // Correct Character Controller through code
        controller.center = new Vector3(0f, 1f, 0f);
        controller.height = 2f;
        controller.radius = 0.5f;

        // Disable root motion
        if (animator != null)
        {
            animator.applyRootMotion = false;
            Debug.Log("Animator connected: " + animator.name);
        }
        else
        {
            Debug.LogError("Animator not found!");
        }
    }

    void Update()
    {
        if (controller == null) return;

        // GROUND CHECK
        bool isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        // A / D = ROTATE
        float turn = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed)
                turn = -1f;

            if (Keyboard.current.dKey.isPressed)
                turn = 1f;
        }

        transform.Rotate(
            Vector3.up * turn * rotationSpeed * Time.deltaTime
        );

        // MOUSE = ROTATE
        if (Mouse.current != null)
        {
            float mouseX = Mouse.current.delta.ReadValue().x;

            transform.Rotate(
                Vector3.up * mouseX * mouseSensitivity
            );
        }

        // W / S = MOVE
        float forwardInput = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                forwardInput = 1f;
            else if (Keyboard.current.sKey.isPressed)
                forwardInput = -1f;
        }

        // RUNNING
        bool isRunning =
            Keyboard.current != null &&
            Keyboard.current.leftShiftKey.isPressed;

        float currentSpeed = isRunning ? runSpeed : moveSpeed;

        // MOVEMENT
        Vector3 move = transform.forward * forwardInput;

        controller.Move(
            move * currentSpeed * Time.deltaTime
        );

        // JUMP
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame &&
            isGrounded)
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            if (animator != null)
                animator.SetTrigger("Jump");
        }

        // GRAVITY
        velocity.y += gravity * Time.deltaTime;

        controller.Move(
            velocity * Time.deltaTime
        );

        // ANIMATIONS
        if (animator != null)
        {
            float animationSpeed = Mathf.Abs(forwardInput);

            if (isRunning && forwardInput != 0f)
                animationSpeed = 2f;

            animator.SetFloat(
                "Speed",
                animationSpeed,
                0.1f,
                Time.deltaTime
            );
        }
    }
}
