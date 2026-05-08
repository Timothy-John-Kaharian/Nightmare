using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //? Public references (set in Inspector)
    public CharacterController controller;      //!? The physics component that moves the player
    public Transform cameraRoot;                //!? The pivot point for vertical camera rotation


    //? Movement speeds (in units per second)
    public float walkSpeed = 3.5f;      //!? Normal walking speed
    public float sprintSpeed = 5.8f;    //!? Speed when holding Shift
    public float crouchSpeed = 2.0f;    //!? Speed when holding Ctrl

    //? Crouching settings
    public float standingHeight = 1.8f;
    public float crouchHeight = 1.2f;
    public float standingCameraY = 1.6f;
    public float crouchCameraY = 1.0f;
    public float crouchLerpSpeed = 10f;


    //? Camera look settings
    public float gravity = -9.81f;          //!? Downward acceleration (realistic physics)
    public float mouseSensitivity = 50f;    //!? Mouse look speed (higher = faster rotation)
    public float minLookX = -80f;           //!? Prevent looking too far down (in degrees)
    public float maxLookX = 80f;            //!? Prevent looking too far up (in degrees)


    //? Private state (runtime variables)
    private Vector3 velocity;   //!? Current falling/gravity velocity
    private float xRotation;    //!? Current vertical camera rotation (pitch)


    //? Input system
    private PlayerControls input;   //!? Generated input actions class
    private Vector2 moveInput;      //!? WASD input (X = strafe, Y = forward)
    private Vector2 lookInput;      //!? Mouse delta movement


    public bool IsCrouching { get; private set; }
    public bool IsSprinting { get; private set; }


    //! Initialization
    private void Awake()
    {
        // Create the input system instance once (called before Start)
        input = new PlayerControls();
    }

    
    private void OnEnable()
    {
        // Enable input when this script is active
        input.Enable();
    }


    private void OnDisable()
    {
        // Disable input when this script is inactive (prevents ghost input)
        input.Disable();
    }


    private void Start()
    {
        // Lock and hide the cursor so mouse movement rotates camera
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Set initial player height and camera position
        if (controller != null)
        {
            controller.height = standingHeight;
            controller.center = new Vector3(0f, standingHeight / 2f, 0f);
        }

        // Position camera at the correct height for standing
        if (cameraRoot != null)
            cameraRoot.localPosition = new Vector3(0f, standingCameraY, 0f);
    }


    //! Main game loop - called every frame
    private void Update()
    {
        // Read input from keyboard and mouse
        moveInput = input.Player.Move.ReadValue<Vector2>();     // WASD input
        lookInput = input.Player.Look.ReadValue<Vector2>();     // Mouse movement

        // Handle camera rotation
        // Calculate mouse movement scaled by sensitivity and frame time
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;     // Horizontal rotation
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;     // Vertical rotation

        // Update vertical camera rotation (up/down look)
        xRotation -= mouseY; // Subtract because moving mouse up should look up

        // Clamp prevents camera from flipping over backwards/forwards
        xRotation = Mathf.Clamp(xRotation, minLookX, maxLookX);

        // Apply vertical rotation to camera root
        cameraRoot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotate player body left/right (horizontal rotation)
        transform.Rotate(Vector3.up * mouseX);

        // Determine current movement speed
        bool sprintHeld = input.Player.Sprint.IsPressed();  // Shift key
        bool crouchHeld = input.Player.Crouch.IsPressed();  // Ctrl key
        IsCrouching = crouchHeld;
        IsSprinting = sprintHeld && !crouchHeld;

        // Pick speed: crouch speed, then sprint speed, then normal walk
        float speed = crouchHeld ? crouchSpeed : (sprintHeld ? sprintSpeed : walkSpeed);

        // Handle crouching by smoothly adjusting CharacterController height and camera position
        if (controller != null)
        {
            float targetHeight = crouchHeld ? crouchHeight : standingHeight;
            controller.height = Mathf.Lerp(controller.height, targetHeight, crouchLerpSpeed * Time.deltaTime);
            controller.center = new Vector3(0f, controller.height / 2f, 0f);
        }

        if (cameraRoot != null)
        {
            float targetCameraY = crouchHeld ? crouchCameraY : standingCameraY;
            Vector3 cameraPosition = cameraRoot.localPosition;
            cameraPosition.y = Mathf.Lerp(cameraPosition.y, targetCameraY, crouchLerpSpeed * Time.deltaTime);
            cameraRoot.localPosition = cameraPosition;
        }

        // Move the player
        // Calculate movement direction based on camera facing
        // transform.right = left/right axis, transform.forward = forward/backward axis
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        // Apply movement to CharacterController
        controller.Move(move * speed * Time.deltaTime);

        // Apply gravity
        // Stop falling velocity when grounded (prevents stacking negative velocity)
        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;       // Small negative value keeps player "grounded"

        // Add gravity each frame (makes player fall)
        velocity.y += gravity * Time.deltaTime;

        // Apply vertical velocity (falling)
        controller.Move(velocity * Time.deltaTime);
    }
}