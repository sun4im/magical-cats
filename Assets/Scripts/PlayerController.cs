using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Look Settings")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float pitchLimit = 85f;
    [Header("jump Settings")]
    [SerializeField] private float jumpHeight = 1.5f;
    private float JumpVelocity => Mathf.Sqrt(-2f * gravity * jumpHeight);

    [Header("Gravity Settings")]
    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float groundedVelocity = -2f;

    [Header("Ground Check Setting")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundRadiusOffset = 0.05f;
    [SerializeField] private float groundCastOffset = 0.1f;
    [SerializeField] private float groundCheckDistance = 0.08f;
    private float GroundCastRadius => controller.radius - groundRadiusOffset;
    private float GroundCastDistance => 
    groundCastOffset 
    + groundCheckDistance 
    + groundRadiusOffset;

    //reference
    private CharacterController controller;

    //runtime states
    private float pitch = 0f;
    private float verticalVelocity = 0;
    private bool isGrounded;
    private RaycastHit groundHit;
    private float slopeAngle;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        HandleLook();
        CheckGround();
        HandleJump();
        HandleGravity();
        HandleMove();
        
        Debug.Log(
        $"Grounded: {isGrounded}, " +
        $"Vertical Velocity: {verticalVelocity:F2}"
        );
    }

    private void CheckGround()
    {
        Vector3 origin = GetGroundCastOrigin();

        bool hasHit = Physics.SphereCast(
            origin,
            GroundCastRadius,
            Vector3.down,
            out groundHit,
            GroundCastDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );
        
        if (!hasHit)
        {
            isGrounded = false;
            slopeAngle = 0;
            return;
        }        

        slopeAngle = Vector3.Angle(
            groundHit.normal,
            Vector3.up
        );

        isGrounded = slopeAngle <= controller.slopeLimit;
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
        if (isGrounded && verticalVelocity <= 0f){
            verticalVelocity = groundedVelocity;
            return;
        }
        verticalVelocity += gravity * Time.deltaTime;
    }

    private void HandleJump()
    {
        if (!isGrounded || verticalVelocity > 0f) return;
        if (jumpAction.action.WasPressedThisFrame())
        {
            verticalVelocity = JumpVelocity;
        }
    }
    
    private Vector3 GetGroundCastOrigin() //SphereCast 중심점 얻기
    {
        Vector3 center = transform.TransformPoint(controller.center);
        Vector3 bottomCenter = center - Vector3.up * (controller.height * 0.5f - controller.radius);
        return bottomCenter + Vector3.up * groundCastOffset;
    }

    private void OnDrawGizmosSelected()
    {
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
        }

        if (controller == null)
            return;

        Vector3 origin = GetGroundCastOrigin();

        Vector3 end =
            origin + Vector3.down * GroundCastDistance;

        // 검사 시작 위치
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, GroundCastRadius);

        // 검사 종료 위치
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(end, GroundCastRadius);

        // 검사 방향
        Gizmos.color = Color.white;
        Gizmos.DrawLine(origin, end);

        // 충돌 지점 및 법선 벡터
        if (Application.isPlaying && groundHit.collider != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(groundHit.point, 0.025f);

            Gizmos.DrawRay(
                groundHit.point,
                groundHit.normal * 0.5f
            );
        }
    }
}
