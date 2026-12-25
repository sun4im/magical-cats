using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Look Settings")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float pitchLimit = 85f;

    [Header("Gravity Settings")]
    [SerializeField] private float gravity = -9.8f;

    //reference
    private CharacterController controller;

    //runtime states
    private float pitch = 0f;
    private float verticalVelocity = 0;


    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        HandleLook();
        HandleGravity();
        HandleMove();
    }

    private void HandleMove()
    {
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
        Vector3 moveDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 velocity = moveDirection * moveSpeed + Vector3.up * verticalVelocity;
        Vector3 displacement = velocity * Time.deltaTime;
        controller.Move(displacement);
    }

    private void HandleLook()
    {
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        //수평방향
        transform.Rotate(Vector3.up * mouseX);

        //수직방향
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);
        playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
    
    private void HandleGravity()
    {
        verticalVelocity += gravity * Time.deltaTime;
    }
}
