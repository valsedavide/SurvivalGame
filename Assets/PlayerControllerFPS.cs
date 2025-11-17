using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerControllerFPS : MonoBehaviour
{
    [Header("Player Settings")]
    public float moveSpeed = 5f;
    public float sprintMultiplier = 1.5f;
    public float crouchMultiplier = 0.5f;
    public float rotationSpeed = 10f;

    [Header("Camera Settings")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float minVerticalAngle = -70f;
    public float maxVerticalAngle = 90f;
    public float cameraHeight = 1.6f;

    [Header("Jump Settings")]
    public float maxJumpForce = 5f;
    public float jumpChargeSpeed = 5f;

    private Rigidbody rb;
    private float rotY = 0f;
    private float rotX = 0f;
    private float currentJumpForce = 0f;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Rigidbody setup
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Hide capsule mesh if present
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null) mr.enabled = false;

        rotY = transform.eulerAngles.y;
        rotX = cameraTransform.localEulerAngles.x;
    }

    void Update()
    {
        HandleCameraRotation();
        HandleMovement();
        HandleJump();

        // Toggle cursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    void HandleCameraRotation()
    {
        if (cameraTransform == null) return;

        rotY += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotX -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotX = Mathf.Clamp(rotX, minVerticalAngle, maxVerticalAngle);

        Quaternion camRotation = Quaternion.Euler(rotX, rotY, 0f);
        cameraTransform.position = transform.position + Vector3.up * cameraHeight;
        cameraTransform.rotation = camRotation;
    }

    void HandleMovement()
    {
        float vertical = Input.GetAxis("Vertical");   // W/S
        float horizontal = Input.GetAxis("Horizontal"); // A/D

        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();
        Vector3 camRight = cameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 moveDir = camForward * vertical + camRight * horizontal;
        moveDir.Normalize();

        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift)) speed *= sprintMultiplier;
        if (Input.GetKey(KeyCode.C)) speed *= crouchMultiplier;

        Vector3 velocity = moveDir * speed;
        Vector3 newPos = rb.position + velocity * Time.deltaTime;
        rb.MovePosition(newPos);

        // Rotate player to match camera forward
        if (moveDir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(camForward);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    void HandleJump()
    {
        if (isGrounded)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                currentJumpForce += jumpChargeSpeed * Time.deltaTime;
                currentJumpForce = Mathf.Min(currentJumpForce, maxJumpForce);
            }

            if (Input.GetKeyUp(KeyCode.Space))
            {
                rb.AddForce(Vector3.up * currentJumpForce, ForceMode.Impulse);
                currentJumpForce = 0f;
                isGrounded = false;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
