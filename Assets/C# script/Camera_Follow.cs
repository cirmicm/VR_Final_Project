using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;

    [Header("Movement (Strafe & Walk)")]
    public float moveSpeed = 5.5f;
    public float gravity = -18f;
    public float groundedStickVelocity = -2f;

    [Header("Look (Mouse & Controller)")]
    public float mouseSensitivity = 2.2f;
    public float controllerLookSpeed = 140f;
    public float minPitch = -80f;
    public float maxPitch = 80f;
    public bool lockCursorInPlayMode = true;

    private CharacterController controller;
    private float pitch = 0f;
    private float verticalVelocity = 0f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }
    }

    void Start()
    {
        if (lockCursorInPlayMode)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        HandleLook();
        HandleMove();
    }

    private void HandleLook()
    {
        float yawInput = Input.GetAxis("Mouse X") * mouseSensitivity;
        float pitchInput = Input.GetAxis("Mouse Y") * mouseSensitivity;

        float stickLookX = SafeGetAxis("RightStickX");
        float stickLookY = SafeGetAxis("RightStickY");
        yawInput += stickLookX * controllerLookSpeed * Time.deltaTime;
        pitchInput += stickLookY * controllerLookSpeed * Time.deltaTime;

        // Turning left/right happens here, not inside movement
        transform.Rotate(Vector3.up * yawInput);

        pitch -= pitchInput;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    private void HandleMove()
    {
        // Horizontal = strafe left/right; Vertical = move forward/backward
        float strafe = Input.GetAxisRaw("Horizontal");
        float forward = Input.GetAxisRaw("Vertical");

        Vector2 moveInput = new Vector2(strafe, forward);
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        // Keeps facing direction steady while moving sideways along transform.right
        Vector3 moveVelocity = (transform.right * moveInput.x + transform.forward * moveInput.y) * moveSpeed;

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedStickVelocity;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        moveVelocity.y = verticalVelocity;
        controller.Move(moveVelocity * Time.deltaTime);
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