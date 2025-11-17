using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerAndCameraController : MonoBehaviour
{
    [Header("Player Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float rotationSpeed = 10f;

    [Header("Camera Settings")]
    public Transform cameraTransform;      // Trascina qui la Main Camera
    public float cameraDistance = 0f;      // Distanza dalla capsule, 0 se è figlia
    public float cameraHeight = 1.6f;      // Altezza della camera dal suolo
    public float mouseSensitivity = 2f;
    public float minVerticalAngle = -70f;
    public float maxVerticalAngle = 90f;

    [Header("Jump Settings")]
    public float maxJumpForce = 5f;
    public float jumpChargeSpeed = 5f;

    private Rigidbody rb;
    private float rotY = 0f;
    private float rotX = 0f;
    private bool isGrounded = true;
    private float currentJumpForce = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Evita che il Rigidbody ruoti da solo

        if (cameraTransform == null)
        {
            Debug.LogError("Assegna la camera nello slot cameraTransform!");
        }

        // Blocca cursore
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Toggle cursore con ESC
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

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            HandleCameraRotation();
            HandlePlayerMovement();
            HandleJump();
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

    void HandlePlayerMovement()
    {
        float vertical = Input.GetAxis("Vertical");     // W/S
        float horizontal = Input.GetAxis("Horizontal"); // A/D

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDir.magnitude >= 0.01f)
        {
            // Movimento relativo alla camera
            Vector3 camForward = cameraTransform.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = cameraTransform.right;
            camRight.y = 0f;
            camRight.Normalize();

            Vector3 moveDir = camForward * vertical + camRight * horizontal;
            moveDir.Normalize();

            // Velocità base o corsa
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

            // Muovi il Rigidbody
            Vector3 velocity = moveDir * speed;
            velocity.y = rb.linearVelocity.y; // Mantieni gravità
            rb.linearVelocity = velocity;

            // Rotazione graduale verso direzione della camera
            if (moveDir != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        else
        {
            // Mantieni solo gravità se non muovi
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }

    void HandleJump()
    {
        if (isGrounded && Input.GetKey(KeyCode.Space))
        {
            currentJumpForce += jumpChargeSpeed * Time.deltaTime;
            currentJumpForce = Mathf.Min(currentJumpForce, maxJumpForce);
        }

        if (isGrounded && Input.GetKeyUp(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * currentJumpForce, ForceMode.Impulse);
            currentJumpForce = 0f;
            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Assicurati di avere il tag "Ground" sui terreni
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
