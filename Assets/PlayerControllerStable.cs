using UnityEngine;

public class PlayerControllerStable : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float jumpForce = 5f;

    [Header("Camera Look")]
    public Transform cameraPivot;
    public float mouseSensitivity = 2f;
    float xRotation = 0f;

    [Header("Ground Check")]
    public float groundCheckDistance = 1.1f;
    public LayerMask groundMask;

    Rigidbody rb;

    float currentSpeed;
    bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        currentSpeed = walkSpeed;
    }

    void Update()
    {
        HandleCameraLook();
        HandleRunInput();
        HandleJumpInput();
    }

    void FixedUpdate()
    {
        CheckGround();
        HandleMovement();
    }

    // ---------------- CAMERA ----------------
    void HandleCameraLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Ruota il corpo a sinistra/destra
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, mouseX, 0));

        // Ruota la testa (camera) su/giù
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);
        cameraPivot.localEulerAngles = new Vector3(xRotation, 0f, 0f);
    }

    // ---------------- MOVIMENTO ----------------
    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // Movimento relativo alla camera
        Vector3 moveDir =
            cameraPivot.forward * v +
            cameraPivot.right * h;

        moveDir.y = 0; // non vuole volare 😄
        moveDir.Normalize();

        Vector3 movement = moveDir * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }

    // ---------------- CORSA ----------------
    void HandleRunInput()
    {
        currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
    }

    // ---------------- SALTO ----------------
    void HandleJumpInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // ---------------- CHECK TERRA ----------------
    void CheckGround()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);
    }
}
