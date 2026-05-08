using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PhoneVisionSystem : MonoBehaviour
{
    // Public references (set in Inspector)
    public GameObject phoneUI; // The UI canvas containing phone screen and battery bar
    public Camera phoneCamera; // The secondary camera that renders the clear phone view
    public GameObject baseVisionCanvas; // The RawImage showing blur effect when phone is OFF
    public Slider batterySlider; // The battery bar UI element

    // Battery settings
    public float maxBattery = 100f; // Maximum battery value (100 = full)
    public float drainPerSecond = 10f; // How fast battery drains while phone is ON
    public float rechargePerSecond = 20f; // How fast battery refills in recharge zones

    // Zoom settings
    public float phoneFovNormal = 48f; // Normal phone camera field of view
    public float phoneFovZoom = 38f; // Zoomed-in field of view (hold Right Mouse Button)
    public float zoomLerpSpeed = 10f; // How smooth the zoom transition is (higher = faster)

    // Public state
    public bool isPhoneActive; // Is the phone currently turned on?

    // Private state (runtime variables)
    private float battery; // Current battery level (0 to maxBattery)
    private bool inRechargeZone; // Is player standing in a recharge station?
    private PlayerControls input; // Input system reference

    // Initialization
    private void Awake()
    {
        // Create the input system instance once
        input = new PlayerControls();
    }

    private void OnEnable()
    {
        // Enable input and subscribe to the F key event
        input.Enable();
        input.Player.PhoneToggle.performed += OnPhoneToggle; // F key listener
    }

    private void OnDisable()
    {
        // Unsubscribe from F key to avoid duplicate events if this enables/disables
        input.Player.PhoneToggle.performed -= OnPhoneToggle;
        input.Disable();
    }

    private void Start()
    {
        // Set initial state: full battery, phone OFF
        battery = maxBattery;

        // Initialize phone camera to normal FOV so it starts clean
        if (phoneCamera != null)
            phoneCamera.fieldOfView = phoneFovNormal;

        SetPhoneState(false); // Start with blurry vision (phone is OFF)
        UpdateUI(); // Update battery slider display
    }

    // Main game loop - called every frame
    private void Update()
    {
        // Battery drain when phone is on
        if (isPhoneActive)
        {
            // Subtract battery each frame
            battery -= drainPerSecond * Time.deltaTime;

            // If battery runs out, auto-turn off phone
            if (battery <= 0f)
            {
                battery = 0f; // Clamp to zero
                SetPhoneState(false); // Disable phone automatically
            }
        }
        // Battery recharge in safe zones
        else if (inRechargeZone)
        {
            // Add battery back when phone is OFF and in recharge zone
            // Mathf.Min ensures battery never exceeds maxBattery
            battery = Mathf.Min(maxBattery, battery + rechargePerSecond * Time.deltaTime);
        }

        // Update phone zoom each frame while phone is active
        UpdatePhoneZoom();

        // Update the battery bar display every frame
        UpdateUI();
    }

    // Called by RechargeZone script when player enters/exits trigger
    public void SetRechargeZone(bool state)
    {
        inRechargeZone = state; // true = in zone, false = left zone
    }

    // Called when F key is pressed
    private void OnPhoneToggle(InputAction.CallbackContext _)
    {
        // Only toggle if battery is not empty
        if (battery > 0f)
            SetPhoneState(!isPhoneActive); // Switch phone ON -> OFF or OFF -> ON
    }

    // Central place to turn phone on/off and sync all related visuals
    private void SetPhoneState(bool state)
    {
        isPhoneActive = state;

        // When phone turns off, reset zoom back to normal FOV
        if (!state && phoneCamera != null)
            phoneCamera.fieldOfView = phoneFovNormal;

        // Keep the base blurry vision visible all the time so it keeps updating behind the phone.
        // Only the phone UI and phone camera should change state.
        if (baseVisionCanvas != null)
            baseVisionCanvas.SetActive(true);

        // Show/hide phone UI
        if (phoneUI != null)
            phoneUI.SetActive(state); // Phone UI visible only when phone is ON

        // Enable/disable phone camera
        if (phoneCamera != null)
            phoneCamera.enabled = state; // Camera renders only when phone is ON
    }

    // Handle Right Mouse Button zoom when phone is active
    private void UpdatePhoneZoom()
    {
        // Bail early if phone camera is not assigned
        if (phoneCamera == null)
            return;

        // Check if Right Mouse Button is being held down
        bool zoomHeld = input.Player.PhoneZoom.IsPressed();

        // Choose target FOV: if phone is ON and zoom button held, use zoom FOV; otherwise normal FOV
        float targetFov = (isPhoneActive && zoomHeld) ? phoneFovZoom : phoneFovNormal;

        // Smoothly transition to target FOV using lerp (prevents jarring jumps)
        phoneCamera.fieldOfView = Mathf.Lerp(phoneCamera.fieldOfView, targetFov, zoomLerpSpeed * Time.deltaTime);
    }

    // Update the battery slider to show current battery percentage
    private void UpdateUI()
    {
        if (batterySlider != null)
            // Convert battery (0-100) to slider value (0-1)
            batterySlider.value = battery / maxBattery;
    }
}