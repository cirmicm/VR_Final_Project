using UnityEngine;
using UnityEngine.InputSystem;

public class DualInputMovement : MonoBehaviour
{
    [Header("手電筒系統 (Spot Light)")]
    public Light flashlight;
    public FlashlightController flashlightController;
    public KeyCode flashlightKey = KeyCode.F;

    public void ToggleFlashlight()
    {
        if (flashlightController != null)
        {
            flashlightController.ToggleFlashlight();
            return;
        }

        if (flashlight != null)
        {
            flashlight.enabled = !flashlight.enabled;
        }
    }

    [Header("First-Person Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 2.2f;
    public float controllerLookSpeed = 140f;
    public float minPitch = -80f;
    public float maxPitch = 80f;
    public bool lockCursor = true;

    [Header("Joy-Con Look Settings")]
    public bool enableJoyConStickLook = true;
    public bool enableJoyConTiltLook = false;
    public float joyConTiltSensitivity = 90f;
    public float joyConTiltDeadzone = 0.08f;
    public bool invertJoyConX = false;
    public bool invertJoyConY = false;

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
        moveInput = ReadMoveInput();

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

    private Vector2 ReadMoveInput()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 input = new Vector2(x, y);

        if (input.sqrMagnitude < 0.01f && Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            Vector2 dpad = Gamepad.current.dpad.ReadValue();
            input = stick.sqrMagnitude > 0.04f ? stick : dpad;
        }

        if (input.sqrMagnitude > 1f)
        {
            input.Normalize();
        }

        return input;
    }

    private void HandleFirstPersonLook()
    {
        // 1. Mouse look (unchanged behavior)
        float yawDelta = Input.GetAxis("Mouse X") * mouseSensitivity;
        float pitchDelta = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 2. Legacy right-stick axes if configured in Input Manager
        float legacyRightX = SafeGetAxis("RightStickX");
        float legacyRightY = SafeGetAxis("RightStickY");

        // 3. Input System Gamepad / Joy-Con stick look
        Vector2 joyConStick = ReadJoyConStickLook();
        float stickX = Mathf.Abs(joyConStick.x) > 0.01f ? joyConStick.x : legacyRightX;
        float stickY = Mathf.Abs(joyConStick.y) > 0.01f ? joyConStick.y : legacyRightY;

        if (invertJoyConX) stickX = -stickX;
        if (invertJoyConY) stickY = -stickY;

        yawDelta += stickX * controllerLookSpeed * Time.deltaTime;
        pitchDelta += stickY * controllerLookSpeed * Time.deltaTime;

        // 4. Optional Joy-Con tilt/gravity look
        if (enableJoyConTiltLook)
        {
            Vector2 tiltLook = ReadJoyConTiltLook();
            if (invertJoyConX) tiltLook.x = -tiltLook.x;
            if (invertJoyConY) tiltLook.y = -tiltLook.y;

            yawDelta += tiltLook.x * joyConTiltSensitivity * Time.deltaTime;
            pitchDelta += tiltLook.y * joyConTiltSensitivity * Time.deltaTime;
        }

        transform.Rotate(Vector3.up * yawDelta);

        pitch -= pitchDelta;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    private Vector2 ReadJoyConStickLook()
    {
        if (!enableJoyConStickLook)
            return Vector2.zero;

        if (Gamepad.current != null)
        {
            Vector2 rightStick = Gamepad.current.rightStick.ReadValue();
            if (rightStick.sqrMagnitude > 0.01f)
                return rightStick;
        }

        // Fallback if a single Joy-Con is detected as a generic Joystick rather than a Gamepad
        if (Joystick.current != null && Joystick.current.stick != null)
        {
            Vector2 rawStick = Joystick.current.stick.ReadValue();
            if (rawStick.sqrMagnitude > 0.01f)
                return rawStick;
        }

        return Vector2.zero;
    }

    private Vector2 ReadJoyConTiltLook()
    {
        if (Gamepad.current == null)
            return Vector2.zero;

        // GravityVector works on supported motion controllers / Joy-Cons when available
        var gravityControl = Gamepad.current.TryGetChildControl<UnityEngine.InputSystem.Controls.Vector3Control>("gravity");
        if (gravityControl == null)
            return Vector2.zero;

        Vector3 g = gravityControl.ReadValue();
        float x = Mathf.Abs(g.x) > joyConTiltDeadzone ? g.x : 0f;
        float y = Mathf.Abs(g.y) > joyConTiltDeadzone ? g.y : 0f;
        return new Vector2(x, y);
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