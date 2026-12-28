using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class HorrorPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3f;
    public float sprintSpeed = 5.5f;
    public float crouchSpeed = 1.5f;
    public float acceleration = 10f;
    public float gravity = -20f;
    [Header("Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 100f;
    public float minLookAngle = -85f;
    public float maxLookAngle = 85f;
    [Header("Crouching")]
    public float crouchHeight = 1f;
    public float standingHeight = 2f;
    public float crouchCameraHeight = 0.6f;
    public float cameraSmoothSpeed = 10f;
    [Header("Head Bob")]
    public bool enableHeadBob = true;
    public float walkBobSpeed = 8f;
    public float sprintBobSpeed = 13f;
    public float walkBobAmount = 0.04f;
    public float sprintBobAmount = 0.09f;
    [Header("Walking Audio")]
    public AudioSource walkingAudioSource;
    public AudioClip[] walkingSounds;
    public float walkStepInterval = 0.5f;
    [Header("Sprinting Audio")]
    public AudioSource sprintAudioSource;
    public AudioClip[] sprintSounds;
    public float sprintStepInterval = 0.32f;
    [Header("Crouch Audio")]
    public AudioSource crouchAudioSource;
    public AudioClip[] crouchSounds;
    public float crouchStepInterval = 0.7f;
    private CharacterController controller;
    private Vector3 movement;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private float cameraRotationX;
    private float footstepTimer;
    private float headBobTimer;
    private Vector3 originalCameraPosition;
    private bool isCrouching;
    private bool isSprinting;
    private bool cursorLocked = true;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        controller.height = standingHeight;
        controller.center = new Vector3(0, standingHeight / 2f, 0);
        if (playerCamera != null)
        {
            originalCameraPosition = playerCamera.localPosition;
        }
        LockCursor();
    }
    void Update()
    {
        HandleCursor();
        HandleMouseLook();
        if (!cursorLocked)
            return;
        HandleMovement();
        HandleCrouching();
        HandleHeadBob();
        HandleFootsteps();
    }
    void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = transform.right * horizontal +
                            transform.forward * vertical;
        direction = Vector3.ClampMagnitude(direction, 1f);
        isSprinting = Input.GetKey(KeyCode.LeftShift) &&
                      !isCrouching &&
                      direction.magnitude > 0.1f;
        float currentSpeed = walkSpeed;
        if (isCrouching)
            currentSpeed = crouchSpeed;
        else if (isSprinting)
            currentSpeed = sprintSpeed;
        Vector3 targetVelocity = direction * currentSpeed;
        horizontalVelocity = Vector3.Lerp(
            horizontalVelocity,
            targetVelocity,
            acceleration * Time.deltaTime
        );
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;
        movement = horizontalVelocity;
        movement.y = verticalVelocity;
        controller.Move(movement * Time.deltaTime);
    }
    void HandleMouseLook()
    {
        if (!cursorLocked || playerCamera == null)
            return;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        cameraRotationX -= mouseY;
        cameraRotationX = Mathf.Clamp(
            cameraRotationX,
            minLookAngle,
            maxLookAngle
        );
        playerCamera.localRotation = Quaternion.Euler(
            cameraRotationX, 0f, 0f
        );
        transform.Rotate(Vector3.up * mouseX);
    }
    void HandleCrouching()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;
        }
        float targetHeight = isCrouching
            ? crouchHeight
            : standingHeight;
        controller.height = Mathf.Lerp(
            controller.height,
            targetHeight,
            cameraSmoothSpeed * Time.deltaTime
        );
        controller.center = new Vector3(
            0,
            controller.height / 2f,
            0
        );
        if (playerCamera != null)
        {
            float targetCameraY = isCrouching
                ? crouchCameraHeight
                : originalCameraPosition.y;
            Vector3 targetPosition = new Vector3(
                originalCameraPosition.x,
                targetCameraY,
                originalCameraPosition.z
            );
            playerCamera.localPosition = Vector3.Lerp(
                playerCamera.localPosition,
                targetPosition,
                cameraSmoothSpeed * Time.deltaTime
            );
        }
    }
    void HandleHeadBob()
    {
        if (!enableHeadBob || playerCamera == null)
            return;
        bool moving = controller.isGrounded &&
                      new Vector3(
                          horizontalVelocity.x,
                          0,
                          horizontalVelocity.z
                      ).magnitude > 0.2f;
        if (!moving)
        {
            headBobTimer = 0f;
            Vector3 restingPosition = originalCameraPosition;
            if (isCrouching)
                restingPosition.y = crouchCameraHeight;
            playerCamera.localPosition = Vector3.Lerp(
                playerCamera.localPosition,
                restingPosition,
                5f * Time.deltaTime
            );
            return;
        }
        float bobSpeed = isSprinting ? sprintBobSpeed : walkBobSpeed;
        float bobAmount = isSprinting ? sprintBobAmount : walkBobAmount;
        headBobTimer += Time.deltaTime * bobSpeed;
        float bobY = Mathf.Sin(headBobTimer) * bobAmount;
        float baseY = isCrouching
            ? crouchCameraHeight
            : originalCameraPosition.y;
        Vector3 bobPosition = new Vector3(
            originalCameraPosition.x,
            baseY + bobY,
            originalCameraPosition.z
        );
        playerCamera.localPosition = Vector3.Lerp(
            playerCamera.localPosition,
            bobPosition,
            10f * Time.deltaTime
        );
    }
    void HandleFootsteps()
    {
        bool moving = controller.isGrounded &&
                      new Vector3(
                          horizontalVelocity.x,
                          0,
                          horizontalVelocity.z
                      ).magnitude > 0.5f;
        if (!moving)
        {
            footstepTimer = 0f;
            return;
        }
        footstepTimer += Time.deltaTime;
        float interval = walkStepInterval;
        AudioSource source = walkingAudioSource;
        AudioClip[] sounds = walkingSounds;
        if (isCrouching)
        {
            interval = crouchStepInterval;
            source = crouchAudioSource;
            sounds = crouchSounds;
        }
        else if (isSprinting)
        {
            interval = sprintStepInterval;
            source = sprintAudioSource;
            sounds = sprintSounds;
        }
        if (footstepTimer >= interval)
        {
            PlayFootstep(source, sounds);
            footstepTimer = 0f;
        }
    }
    void PlayFootstep(AudioSource source, AudioClip[] sounds)
    {
        if (source == null || sounds == null || sounds.Length == 0)
            return;
        AudioClip clip = sounds[Random.Range(0, sounds.Length)];
        if (clip == null)
            return;
        source.pitch = Random.Range(0.9f, 1.1f);
        source.PlayOneShot(clip);
    }
    void HandleCursor()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            cursorLocked = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Input.GetMouseButtonDown(0) && !cursorLocked)
        {
            LockCursor();
        }
    }
    void LockCursor()
    {
        cursorLocked = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}