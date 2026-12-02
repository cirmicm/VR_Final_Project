using UnityEngine;

public class DualInputMovement : MonoBehaviour
{
    [Header("First-Person Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 2.2f;
    public float controllerLookSpeed = 140f;
    public float minPitch = -80f;
    public float maxPitch = 80f;
    public bool lockCursor = true;

    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public bool use2DMovement = false;

    [Header("Optional Components")]
    public CharacterController characterController;
    public Rigidbody2D rb2d;

    [Header("Gravity (3D Only)")]
    public float gravity = -18f;
    public float groundedStickVelocity = -2f;
    private float verticalVelocity = 0f;

    private Vector2 moveInput;
    private float pitch = 0f;

    void Awake()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (rb2d == null)
            rb2d = GetComponent<Rigidbody2D>();

        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
    }

    void Start()
    {
        if (!use2DMovement && lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(x, y);
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        if (!use2DMovement)
        {
            HandleFirstPersonLook();

            if (characterController != null)
                MoveCharacterController3D();
            else
                MoveTransform3D();
        }
    }

    void FixedUpdate()
    {
        if (use2DMovement && rb2d != null)
        {
            MoveRigidbody2D();
        }
    }

    private void HandleFirstPersonLook()
    {
        float yawDelta = Input.GetAxis("Mouse X") * mouseSensitivity;
        float pitchDelta = Input.GetAxis("Mouse Y") * mouseSensitivity;

        yawDelta += SafeGetAxis("RightStickX") * controllerLookSpeed * Time.deltaTime;
        pitchDelta += SafeGetAxis("RightStickY") * controllerLookSpeed * Time.deltaTime;

        transform.Rotate(Vector3.up * yawDelta);

        pitch -= pitchDelta;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    private void MoveTransform3D()
    {
        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        transform.position += direction * moveSpeed * Time.deltaTime;
    }

    private void MoveCharacterController3D()
    {
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedStickVelocity;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // Strafe with moveInput.x (transform.right) and move forward/back with moveInput.y (transform.forward)
        Vector3 horizontalMove = (transform.right * moveInput.x + transform.forward * moveInput.y) * moveSpeed;
        Vector3 finalMove = horizontalMove + Vector3.up * verticalVelocity;

        characterController.Move(finalMove * Time.deltaTime);
    }

    private void MoveRigidbody2D()
    {
        Vector2 targetVelocity = moveInput * moveSpeed;
        rb2d.linearVelocity = targetVelocity;
    }

    private float SafeGetAxis(string axisName)
    {
        try
        {
            return Input.GetAxis(axisName);
        }
        catch
        {
            return 0f;
        }
    }
}