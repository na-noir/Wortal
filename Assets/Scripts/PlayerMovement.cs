using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    [Header("Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 150f;

    [Header("Movement")]
    public float moveSpeed = 12f;
    public float jumpHeight = 2f;

    [Header("Gravity")]
    public float gravity = -1f;
    public float groundCheckDistance = 0.2f;
    public LayerMask groundMask;

    CharacterController characterController;
    float yaw, pitch;
    float verticalVelocity;
    bool isGrounded;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (playerCamera == null && Camera.main)
            playerCamera = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;
        pitch = 0f;
    }

    void Update()
    {
        HandleMouseLook();
        HandleGroundCheck();
        HandleMovement();
        HandleCursorToggle();
    }

    void HandleMouseLook()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        if (playerCamera)
            playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void HandleGroundCheck()
    {
        // Brug characterControllerens bounds til at finde fødderne
        Vector3 feetPos = characterController.bounds.center + Vector3.down * (characterController.height / 2f - 0.1f);

        // LILLE kugle ved fødderne der tjekker "rammer jeg Ground-layer?"
        isGrounded = Physics.CheckSphere(feetPos, groundCheckDistance, groundMask);

        if (isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f; // lille push ned, så man står stabilt
    }

    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = (transform.right * h + transform.forward * v).normalized * moveSpeed;

        // Hop
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        characterController.Move(move * Time.deltaTime);
    }

    void HandleCursorToggle()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // Bonus: tegn ground-check kuglen i editoren så du kan se den
    void OnDrawGizmosSelected()
    {
        if (characterController == null) return;

        Gizmos.color = Color.yellow;
        Vector3 feetPos = characterController.bounds.center + Vector3.down * (characterController.height / 2f - 0.1f);
        Gizmos.DrawWireSphere(feetPos, groundCheckDistance);
    }
}
