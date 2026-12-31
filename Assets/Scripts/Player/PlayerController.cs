using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform cameraTransform;
    [SerializeField] CinemachineCamera cinemachineCam;
    [SerializeField] AudioSource audioSource;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintSpeed = 8f;
    [SerializeField] float gravity = -30f;
    [SerializeField] float jumpHeight = 1.5f;

    [Header("Air")]
    [SerializeField] float airControl = 4f;

    [Header("Dash")]
    [SerializeField] float dashSpeed = 28f;
    [SerializeField] float dashDuration = 0.2f;
    [SerializeField] float dashCooldown = 0.6f;
    [SerializeField] AudioClip dashSound;

    [Header("Ground Stick")]
    [SerializeField] float groundStickVelocity = 8f;
    [SerializeField] float minAirborneTimeForLandSound = 0.15f;

    [Header("Look")]
    [SerializeField] float mouseSensitivity = 0.15f;

    [Header("Head Bob")]
    [SerializeField] float bobFrequency = 10f;
    [SerializeField] float bobAmount = 0.05f;
    [SerializeField] float bobSideAmount = 0.03f;
    [SerializeField] float bobSmoothSpeed = 8f;

    [Header("Head Tilt")]
    [SerializeField] float maxTilt = 5f;
    [SerializeField] float tiltSmoothSpeed = 8f;

    [Header("Audio")]
    [SerializeField] AudioClip[] footstepSounds;
    [SerializeField] AudioClip[] sprintFootstepSounds;
    [SerializeField] AudioClip jumpSound;
    [SerializeField] AudioClip landSound;
    [SerializeField] float landSoundVelocityThreshold = -4f;
    [SerializeField] float footstepInterval = 0.45f;
    [SerializeField] float sprintFootstepInterval = 0.3f;

    [Header("Sprint FOV")]
    [SerializeField] float sprintFovIncrease = 10f;
    [SerializeField] float fovSmoothSpeed = 8f;

    [Header("Attack Impact")]
    [SerializeField] float impactRecoverySpeed = 2f;

    CharacterController controller;

    Vector2 moveInput;
    Vector2 lookInput;
    Vector3 horizontalVelocity;

    float verticalVelocity;
    float cameraPitch;

    float footstepTimer;
    float airborneTimer;

    bool wasGrounded;

    Vector3 cameraDefaultPosition;
    float bobTimer;
    float currentTilt;

    bool isDashing;
    bool isSprinting;

    float dashTimer;
    float dashCooldownTimer;
    Vector3 dashDirection;

    float defaultFov;

    float movementImpact;
    float sensitivityImpact;


    public bool SensitivityLocked { get; set; }
    public bool MovementLocked { get; set; }
    public bool IsSprinting => isSprinting;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        defaultFov = cinemachineCam.Lens.FieldOfView;
        cameraDefaultPosition = cameraTransform.localPosition;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float recovery = impactRecoverySpeed * Time.deltaTime;
        movementImpact = Mathf.MoveTowards(movementImpact, 0f, recovery);
        sensitivityImpact = Mathf.MoveTowards(sensitivityImpact, 0f, recovery);

        dashCooldownTimer -= Time.deltaTime;

        ReadInput();

        HandleHeadBob();
        HandleHeadTilt();
        HandleSprintFov();

        Look();
        Move();
    }

    void ReadInput()
    {
        moveInput = InputManager.Actions.Player.Move.ReadValue<Vector2>();
        lookInput = InputManager.Actions.Player.Look.ReadValue<Vector2>();

        if (MovementLocked) moveInput = Vector2.zero;
        if (SensitivityLocked) lookInput = Vector2.zero;

        isSprinting = InputManager.Actions.Player.Sprint.IsPressed() && moveInput.y > 0.1f && !isDashing;
        
        bool dashPressed = InputManager.Actions.Player.Dash.WasPressedThisFrame();
        bool canDash = dashPressed && !isDashing && !MovementLocked && dashCooldownTimer <= 0f;
        if (canDash)
            StartDash();
    }

    void StartDash()
    {
        Vector3 input = transform.right * moveInput.x + transform.forward * moveInput.y;
        dashDirection = input.sqrMagnitude > 0.01f ? input.normalized : transform.forward;

        isDashing = true;
        dashTimer = 0f;
        verticalVelocity = 0f;

        if (dashSound)
            audioSource.PlayOneShot(dashSound);
    }

    void HandleDash()
    {
        dashTimer += Time.deltaTime;

        // Stays fast for most of the dash, then eases out
        float progress = dashTimer / dashDuration;
        float speed = Mathf.Lerp(dashSpeed, moveSpeed, progress * progress);

        controller.Move(dashDirection * speed * Time.deltaTime);

        if (progress >= 1f)
            EndDash();
    }

    void EndDash()
    {
        isDashing = false;
        dashCooldownTimer = dashCooldown;

        // Carry a little momentum if the dash ends in the air
        horizontalVelocity = dashDirection * moveSpeed;
    }

    void HandleHeadBob()
    {
        bool moving = moveInput.magnitude > 0.1f && controller.isGrounded;

        Vector3 targetPosition = cameraDefaultPosition;

        if (moving)
        {
            bobTimer += Time.deltaTime * bobFrequency;

            float bobY = Mathf.Sin(bobTimer) * bobAmount;
            float bobX = Mathf.Cos(bobTimer * 0.5f) * bobSideAmount;

            targetPosition += new Vector3(bobX, bobY, 0f);
        }

        else
        {
            bobTimer = 0f;
        }

        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, targetPosition, Time.deltaTime * bobSmoothSpeed);
    }

    void HandleHeadTilt()
    {
        float targetTilt = -moveInput.x * maxTilt;

        currentTilt = Mathf.Lerp(currentTilt, targetTilt, Time.deltaTime * tiltSmoothSpeed);
        cinemachineCam.Lens.Dutch = currentTilt;
    }

    void Move()
    {
        if (isDashing)
        {
            HandleDash();
        }

        else
        {
            HandleWalk();
        }
    }

    void HandleWalk()
    {
        bool grounded = controller.isGrounded;
        float fallVelocity = verticalVelocity;

        if (grounded)
            verticalVelocity = -groundStickVelocity;

        float speed = (isSprinting ? sprintSpeed : moveSpeed) * (1f - movementImpact);
        Vector3 inputVelocity = (transform.right * moveInput.x + transform.forward * moveInput.y) * speed;
        
        // Grounded follows input directly, airborne keeps momentum and only drifts toward input
        horizontalVelocity = grounded
            ? inputVelocity
            : Vector3.MoveTowards(horizontalVelocity, inputVelocity, airControl * Time.deltaTime);

        HandleJump(grounded);

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 fullMove = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(fullMove * Time.deltaTime);

        HandleGroundSounds(grounded, fallVelocity);

        wasGrounded = grounded;
    }

    void HandleJump(bool grounded)
    {
        bool jumpPressed = InputManager.Actions.Player.Jump.WasPressedThisFrame();

        if (grounded && !MovementLocked && jumpPressed)
            Jump();
    }

    void Jump()
    {
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        if (jumpSound)
            audioSource.PlayOneShot(jumpSound);
    }

    void HandleSprintFov()
    {
        float targetFov = isSprinting ? defaultFov + sprintFovIncrease : defaultFov;
        cinemachineCam.Lens.FieldOfView = Mathf.Lerp(cinemachineCam.Lens.FieldOfView, targetFov, Time.deltaTime * fovSmoothSpeed);
    }

    void HandleGroundSounds(bool grounded, float fallVelocity)
    {
        if (!grounded)
            airborneTimer += Time.deltaTime;

        // Landing
        if (!wasGrounded && grounded)
        {
            if (landSound && fallVelocity < landSoundVelocityThreshold && airborneTimer >= minAirborneTimeForLandSound)
                audioSource.PlayOneShot(landSound);

            airborneTimer = 0f;
        }

        // Footsteps
        if (grounded && moveInput.magnitude > 0.1f)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0)
            {
                PlayFootstep();
                footstepTimer = isSprinting ? sprintFootstepInterval : footstepInterval;
            }
        }

        else
        {
            footstepTimer = 0;
        }
    }

    void PlayFootstep()
    {
        AudioClip[] sounds = isSprinting ? sprintFootstepSounds : footstepSounds;

        if (sounds.Length > 0)
            audioSource.PlayOneShot(sounds[Random.Range(0, sounds.Length)]);
    }

    void Look()
    {
        float sensitivity = mouseSensitivity * (1f - sensitivityImpact);
        float mouseX = lookInput.x * sensitivity;
        float mouseY = lookInput.y * sensitivity;

        cameraPitch = Mathf.Clamp(cameraPitch - mouseY, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    public void Teleport(Vector3 position, Quaternion rotation)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        controller.enabled = true;

        verticalVelocity = 0f;
    }

    public void ApplyImpact(float movement, float sensitivity)
    {
        movementImpact = Mathf.Max(movementImpact, movement);
        sensitivityImpact = Mathf.Max(sensitivityImpact, sensitivity);
    }
}