using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController3D : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 5f;
    public float sprintMultiplier = 1.8f;
    public float crouchMultiplier = 0.5f;

    [Header("Salto")]
    public float jumpForce = 5f;

    [Header("Camera")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float minVerticalAngle = -80f;
    public float maxVerticalAngle = 80f;

    private Rigidbody rb;
    private bool isGrounded = true;
    private float verticalLook = 0f;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCameraRotation();
        HandleJump();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal"); // A/D
        float v = Input.GetAxis("Vertical");   // W/S

        // Movimento relativo alla camera
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = camForward * v + camRight * h;
        move.Normalize();

        // Applicare corsa o abbassamento
        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift)) speed *= sprintMultiplier;
        if (Input.GetKey(KeyCode.LeftControl)) speed *= crouchMultiplier;

        Vector3 targetPos = rb.position + move * speed * Time.fixedDeltaTime;
        rb.MovePosition(targetPos);

        // Ruotare il personaggio verso la direzione del movimento
        if (move.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(move);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, 10f * Time.fixedDeltaTime));
        }
    }

    void HandleJump()
    {
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void HandleCameraRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Ruota il player orizzontalmente
        transform.Rotate(Vector3.up * mouseX);

        // Ruota la camera verticalmente
        verticalLook -= mouseY;
        verticalLook = Mathf.Clamp(verticalLook, minVerticalAngle, maxVerticalAngle);
        cameraTransform.localEulerAngles = new Vector3(verticalLook, 0f, 0f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}

