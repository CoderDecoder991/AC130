using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Optimized input handling for Mi Pad 8 with USB connection.
/// Supports touch controls, gamepad, and USB input devices.
/// </summary>
public class MiPadInput : MonoBehaviour
{
    [Header("Mi Pad 8 Configuration")]
    [Tooltip("Whether USB is connected")]
    public bool usbConnected = true;

    [Tooltip("Touch control enabled")]
    public bool touchEnabled = true;

    [Tooltip("Gamepad/joystick enabled")]
    public bool gamepadEnabled = true;

    [Tooltip("Sensitivity multiplier for Mi Pad controls")]
    public float sensitivity = 1.0f;

    [Tooltip("Deadzone for analog input (0-1)")]
    public float deadzone = 0.1f;

    // Input actions
    private InputAction moveAction;
    private InputAction fireChainAction;
    private InputAction fireHowitzerAction;
    private InputAction fireMissileAction;
    private InputAction altitudeAction;

    // Reference to AC-130 controller
    private AC130Controller ac130Controller;

    void Awake()
    {
        // Initialize input actions
        InitializeInputActions();

        // Check for Mi Pad 8 connection
        CheckMiPadConnection();

        // Find AC-130 controller reference
        ac130Controller = FindObjectOfType<AC130Controller>();
    }

    void Update()
    {
        // Handle Mi Pad 8 specific inputs
        HandleMovementInput();
        HandleFiringInput();
        HandleAltitudeInput();

        // Update USB connection status
        UpdateConnectionStatus();
    }

    void InitializeInputActions()
    {
        // Create input actions for Mi Pad 8
        // These would be defined in the Input Actions asset
        // For now, we'll use the new Input System

        // Move action (left stick or WASD)
        moveAction = new InputAction(
            type: InputActionType.Button,
            mask: 0x1);

        // Fire chain gun (right trigger or screen button)
        fireChainAction = new InputAction(
            type: InputActionType.Button,
            mask: 0x2);

        // Fire howitzer (left trigger or screen button)
        fireHowitzerAction = new InputAction(
            type: InputActionType.Button,
            mask: 0x4);

        // Fire missile (face button or screen button)
        fireMissileAction = new InputAction(
            type: InputActionType.Button,
            mask: 0x8);

        // Altitude adjustment (D-pad or screen slider)
        altitudeAction = new InputAction(
            type: InputActionType.Value,
            mask: 0x10);
    }

    void CheckMiPadConnection()
    {
        // Check if Mi Pad 8 is connected via USB
        // In a full implementation, would use Android JavaClass references
        usbConnected = Application.platform == RuntimePlatform.Android &&
                       SystemInfo.deviceModel.Contains("Mi Pad");

        Debug.Log($"Mi Pad 8 connected: {usbConnected}");
    }

    void UpdateConnectionStatus()
    {
        // Update UI or logic based on connection status
        // Could re-enable touch controls if USB disconnects
    }

    void HandleMovementInput()
    {
        if (moveAction == null) return;

        float inputValue = moveAction.ReadValue<float>();

        // Apply deadzone
        if (Mathf.Abs(inputValue) < deadzone)
        {
            inputValue = 0f;
        }

        // Scale by sensitivity
        inputValue *= sensitivity;

        // Pass to AC-130 controller if available
        if (ac130Controller != null)
        {
            // Map to forward/backward movement
            // Negative value = backward, positive = forward (but gunship usually only goes forward)
            ac130Controller.SetForwardInput(inputValue);
        }
    }

    void HandleFiringInput()
    {
        if (fireChainAction == null) return;

        // Check if fire button was pressed
        if (fireChainAction.WasPressedThisFrame())
        {
            // Toggle chain gun fire
            if (ac130Controller != null)
            {
                ac130Controller.ToggleChainGun();
            }
        }

        // Check howitzer fire
        if (fireHowitzerAction.WasPressedThisFrame())
        {
            if (ac130Controller != null)
            {
                ac130Controller.FireHowitzer();
            }
        }

        // Check missile fire
        if (fireMissileAction.WasPressedThisFrame())
        {
            if (ac130Controller != null)
            {
                ac130Controller.FireMissile();
            }
        }
    }

    void HandleAltitudeInput()
    {
        if (altitudeAction == null) return;

        float inputValue = altitudeAction.ReadValue<float>();

        // Apply deadzone
        if (Mathf.Abs(inputValue) < deadzone)
        {
            inputValue = 0f;
        }

        // Scale by sensitivity
        inputValue *= sensitivity;

        // Adjust altitude
        if (ac130Controller != null)
        {
            // Positive = go higher, negative = go lower
            if (inputValue > 0f)
            {
                ac130Controller.SetTargetAltitude(ac130Controller.GetCurrentAltitude() + 100f * Time.deltaTime);
            }
            else if (inputValue < 0f)
            {
                ac130Controller.SetTargetAltitude(ac130Controller.GetCurrentAltitude() - 100f * Time.deltaTime);
            }
        }
    }

    /// <summary>
    /// Set forward input on the AC-130 controller
    /// </summary>
    public void SetForwardInput(float value)
    {
        // Could directly call controller methods or use events
    }

    /// <summary>
    /// Toggle chain gun fire state
    /// </summary>
    public void ToggleChainGun()
    {
        // Implementation
    }

    /// <summary>
    /// Update USB connection status display
    /// </summary>
    private void UpdateConnectionStatus()
    {
        // Could update UI text or visual indicator
    }
}