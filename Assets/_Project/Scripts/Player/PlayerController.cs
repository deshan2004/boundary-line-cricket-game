using UnityEngine;

namespace AdventureGame.Player
{
    /// <summary>
    /// Robust, modular Third-Person Player Controller using Unity's CharacterController.
    /// Handles camera-relative movement, smooth rotation, jumping with coyote time & buffer,
    /// sprinting, and realistic gravity.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Transform of the main camera used to orient movement direction.")]
        [SerializeField] private Transform cameraTransform;
        [Tooltip("Visual mesh to rotate towards movement direction.")]
        [SerializeField] private Transform visualModel;

        [Header("Movement Speeds")]
        [SerializeField] private float walkSpeed = 5.0f;
        [SerializeField] private float sprintSpeed = 9.0f;
        [SerializeField] private float acceleration = 12.0f;
        [SerializeField] private float rotationSmoothTime = 0.12f;

        [Header("Jumping & Gravity")]
        [SerializeField] private float jumpHeight = 1.8f;
        [SerializeField] private float gravity = 22.0f;
        [SerializeField] private float terminalVelocity = 40.0f;
        [SerializeField] private float coyoteTime = 0.15f;
        [SerializeField] private float jumpBufferTime = 0.15f;

        [Header("Ground Check")]
        [SerializeField] private float groundCheckOffset = 0.1f;
        [SerializeField] private float groundCheckRadius = 0.28f;
        [SerializeField] private LayerMask groundLayer = ~0; // Default: all layers

        // Component references
        private CharacterController characterController;
        private IPlayerInput playerInput;

        // Runtime state variables
        private float currentHorizontalSpeed;
        private float verticalVelocity;
        private float rotationVelocity;
        private float coyoteTimeCounter;
        private float jumpBufferCounter;
        private bool isGrounded;

        public bool IsGrounded => isGrounded;
        public float CurrentSpeed => currentHorizontalSpeed;
        public Vector3 Velocity => characterController.velocity;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            playerInput = GetComponent<IPlayerInput>();

            if (playerInput == null)
            {
                playerInput = gameObject.AddComponent<PlayerInputHandler>();
            }

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            if (visualModel == null)
            {
                visualModel = transform;
            }
        }

        private void Update()
        {
            CheckGrounded();
            HandleJumpTimers();
            HandleMovement();
            HandleVerticalMotion();
        }

        /// <summary>
        /// Sphere-checks underneath the player to confirm solid ground contact.
        /// </summary>
        private void CheckGrounded()
        {
            Vector3 spherePosition = new Vector3(
                transform.position.x,
                transform.position.y - (characterController.height * 0.5f) + characterController.radius - groundCheckOffset,
                transform.position.z
            );

            // True if CharacterController flags isGrounded or spherecast detects ground layer
            bool sphereHit = Physics.CheckSphere(spherePosition, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
            isGrounded = characterController.isGrounded || sphereHit;

            if (isGrounded)
            {
                coyoteTimeCounter = coyoteTime;
                if (verticalVelocity < 0f)
                {
                    // Small negative stick force keeps CharacterController reliably grounded on slopes
                    verticalVelocity = -2.5f;
                }
            }
            else
            {
                coyoteTimeCounter -= Time.deltaTime;
            }
        }

        private void HandleJumpTimers()
        {
            if (playerInput.JumpTriggered)
            {
                jumpBufferCounter = jumpBufferTime;
            }
            else
            {
                jumpBufferCounter -= Time.deltaTime;
            }

            // Jump executed when buffered input exists and player is within coyote time
            if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
            {
                ExecuteJump();
            }
        }

        private void ExecuteJump()
        {
            // Physics formula: v = sqrt(2 * g * h)
            verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }

        private void HandleMovement()
        {
            Vector2 input = playerInput.MoveInput;
            float targetSpeed = playerInput.SprintHeld ? sprintSpeed : walkSpeed;

            if (input.sqrMagnitude < 0.01f)
            {
                targetSpeed = 0f;
            }

            // Smooth speed transition
            currentHorizontalSpeed = Mathf.MoveTowards(currentHorizontalSpeed, targetSpeed, acceleration * Time.deltaTime);

            Vector3 moveDirection = Vector3.zero;

            if (input.sqrMagnitude > 0.01f)
            {
                // Calculate camera-relative movement direction
                Vector3 cameraForward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
                Vector3 cameraRight = cameraTransform != null ? cameraTransform.right : Vector3.right;

                cameraForward.y = 0f;
                cameraRight.y = 0f;
                cameraForward.Normalize();
                cameraRight.Normalize();

                moveDirection = (cameraForward * input.y + cameraRight * input.x).normalized;

                // Smoothly rotate character visual mesh towards movement direction
                float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
                float smoothAngle = Mathf.SmoothDampAngle(
                    visualModel.eulerAngles.y,
                    targetAngle,
                    ref rotationVelocity,
                    rotationSmoothTime
                );

                visualModel.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
            }

            // Apply horizontal displacement
            Vector3 horizontalVelocity = moveDirection * currentHorizontalSpeed;
            characterController.Move(horizontalVelocity * Time.deltaTime);
        }

        private void HandleVerticalMotion()
        {
            // Apply gravity
            verticalVelocity -= gravity * Time.deltaTime;
            verticalVelocity = Mathf.Max(verticalVelocity, -terminalVelocity);

            // Apply vertical displacement
            Vector3 verticalDisplacement = new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime;
            characterController.Move(verticalDisplacement);
        }

        public void Teleport(Vector3 destination)
        {
            characterController.enabled = false;
            transform.position = destination;
            verticalVelocity = 0f;
            currentHorizontalSpeed = 0f;
            characterController.enabled = true;
        }

        private void OnDrawGizmosSelected()
        {
            if (characterController == null) characterController = GetComponent<CharacterController>();
            if (characterController == null) return;

            Gizmos.color = isGrounded ? Color.green : Color.red;
            Vector3 spherePosition = new Vector3(
                transform.position.x,
                transform.position.y - (characterController.height * 0.5f) + characterController.radius - groundCheckOffset,
                transform.position.z
            );
            Gizmos.DrawWireSphere(spherePosition, groundCheckRadius);
        }
    }
}
