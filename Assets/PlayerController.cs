using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public PlayerStamina2 playerStamina;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 2.5f;

    [Header("Jump")]
    public float baseJumpForce = 5f;
    public float sprintJumpMultiplier = 1.3f;

    [Header("Camera")]
    public Transform cameraTransform;
    public float lookSensitivity = 2f;
    public float minVerticalAngle = -70f;
    public float maxVerticalAngle = 90f;
    public float crouchHeight = 1f;
    public float standHeight = 1.6f;
    public float crouchTransitionSpeed = 5f;

    private Rigidbody rb;
    private float rotY = 0f;
    private float rotX = 20f;

    private bool isGrounded = true;
    private bool crouching = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCamera();
        HandleMovement();
        HandleJump();
        HandleCrouch();
    }

    private void HandleCamera()
    {
        if (!cameraTransform) return;

        rotY += Input.GetAxis("Mouse X") * lookSensitivity;
        rotX -= Input.GetAxis("Mouse Y") * lookSensitivity;
        rotX = Mathf.Clamp(rotX, minVerticalAngle, maxVerticalAngle);

        cameraTransform.localRotation = Quaternion.Euler(rotX, 0, 0);
        transform.rotation = Quaternion.Euler(0, rotY, 0);

        float targetHeight = crouching ? crouchHeight : standHeight;
        Vector3 camPos = cameraTransform.localPosition;
        camPos.y = Mathf.Lerp(camPos.y, targetHeight, Time.deltaTime * crouchTransitionSpeed);
        cameraTransform.localPosition = camPos;
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 move = transform.forward * vertical + transform.right * horizontal;
        move.Normalize();

        float speed = walkSpeed;
        if (Input.GetKey(KeyCode.LeftShift) && playerStamina.canSprint) speed = sprintSpeed;
        if (crouching) speed = crouchSpeed;

        if (vertical != 0 || horizontal != 0)
        {
            if (speed == sprintSpeed) playerStamina.DrainSprint();
            else if (speed == walkSpeed) playerStamina.DrainWalk();
            else if (crouching) playerStamina.DrainCrouch();
        }

        Vector3 vel = move * speed;
        vel.y = rb.linearVelocity.y;
        rb.linearVelocity = vel;
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && playerStamina.currentStamina >= playerStamina.minStaminaToJump)
        {
            float jumpForce = baseJumpForce;
            if (Input.GetKey(KeyCode.LeftShift)) jumpForce *= sprintJumpMultiplier;

            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;

            playerStamina.DrainJump();
        }
    }

    private void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.C)) crouching = true;
        if (Input.GetKeyUp(KeyCode.C)) crouching = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }
}
