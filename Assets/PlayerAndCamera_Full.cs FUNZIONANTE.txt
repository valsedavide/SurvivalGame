using UnityEngine;

public class PlayerAndCamera_MouseLook : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public Transform cameraTransform;
    public float distance = 5f;
    public float height = 2f;
    public float mouseSensitivity = 2f;
    public float minVerticalAngle = -30f;
    public float maxVerticalAngle = 60f;

    private float rotY = 0f;
    private float rotX = 20f;

    void Start()
    {
        // Blocca il cursore all'inizio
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

        HandleCameraRotation();
        HandlePlayerMovement();
    }

    void HandleCameraRotation()
    {
        if (cameraTransform == null) return;

        rotY += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotX -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotX = Mathf.Clamp(rotX, minVerticalAngle, maxVerticalAngle);

        Quaternion rotation = Quaternion.Euler(rotX, rotY, 0f);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);

        cameraTransform.position = transform.position + offset + Vector3.up * height;
        cameraTransform.LookAt(transform.position + Vector3.up * 1.5f);
    }

    void HandlePlayerMovement()
    {
        float vertical = Input.GetAxis("Vertical");   
        float horizontal = Input.GetAxis("Horizontal"); 

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDir.magnitude >= 0.1f)
        {
            Vector3 camForward = cameraTransform.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = cameraTransform.right;
            camRight.y = 0f;
            camRight.Normalize();

            Vector3 moveDir = camForward * vertical + camRight * horizontal;
            moveDir.Normalize();

            transform.position += moveDir * moveSpeed * Time.deltaTime;

            Vector3 lookDirection = cameraTransform.forward;
            lookDirection.y = 0f;
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}

