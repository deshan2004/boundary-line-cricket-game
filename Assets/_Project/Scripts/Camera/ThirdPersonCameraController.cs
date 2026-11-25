using UnityEngine;
using AdventureGame.Player;

namespace AdventureGame.CameraControl
{
    /// <summary>
    /// Professional third-person orbit camera controller.
    /// Features smooth target following, pitch/yaw rotation control, zoom, and
    /// dynamic sphere-cast occlusion clipping to prevent the camera clipping inside geometry.
    /// </summary>
    public class ThirdPersonCameraController : MonoBehaviour
    {
        [Header("Target & Positioning")]
        [Tooltip("The player target Transform to follow.")]
        [SerializeField] private Transform target;
        [Tooltip("Height offset above the target to pivot around (e.g. chest/head height).")]
        [SerializeField] private Vector3 targetPivotOffset = new Vector3(0f, 1.6f, 0f);
        [Tooltip("Desired resting distance behind the target.")]
        [SerializeField] private float defaultDistance = 4.5f;
        [SerializeField] private float minDistance = 1.0f;
        [SerializeField] private float maxDistance = 7.0f;

        [Header("Orbit Speeds & Damping")]
        [SerializeField] private float yawSensitivity = 120.0f;
        [SerializeField] private float pitchSensitivity = 100.0f;
        [SerializeField] private float minPitchAngle = -30.0f;
        [SerializeField] private float maxPitchAngle = 65.0f;
        [SerializeField] private float positionFollowSmoothTime = 0.05f;
        [SerializeField] private float rotationSmoothTime = 0.03f;

        [Header("Collision & Occlusion")]
        [Tooltip("Radius of sphere cast for environment occlusion detection.")]
        [SerializeField] private float collisionRadius = 0.25f;
        [Tooltip("Layers that block camera line-of-sight.")]
        [SerializeField] private LayerMask collisionLayers = ~0;
        [SerializeField] private float collisionSmoothSpeed = 15.0f;

        // Input
        private IPlayerInput playerInput;

        // Angles and distances
        private float currentYaw;
        private float currentPitch = 15.0f;
        private float targetYaw;
        private float targetPitch = 15.0f;
        private float yawVelocity;
        private float pitchVelocity;

        private float currentDistance;
        private float targetDistance;
        private Vector3 currentFollowPosition;
        private Vector3 followVelocity;

        private void Start()
        {
            if (target != null)
            {
                playerInput = target.GetComponent<IPlayerInput>();
                currentFollowPosition = target.position + targetPivotOffset;
            }

            currentDistance = defaultDistance;
            targetDistance = defaultDistance;

            targetYaw = transform.eulerAngles.y;
            targetPitch = currentPitch;

            // Lock and hide cursor for third-person exploration
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            // Toggle cursor lock with Escape
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = !Cursor.visible;
            }

            ReadLookInput();
        }

        private void LateUpdate()
        {
            if (target == null) return;

            UpdateCameraTransform();
        }

        private void ReadLookInput()
        {
            if (Cursor.lockState != CursorLockMode.Locked) return;

            Vector2 look = Vector2.zero;

            if (playerInput != null)
            {
                look = playerInput.LookInput;
            }
            else
            {
                look.x = Input.GetAxis("Mouse X") * 0.1f;
                look.y = Input.GetAxis("Mouse Y") * 0.1f;
            }

            targetYaw += look.x * yawSensitivity * Time.deltaTime;
            targetPitch += look.y * pitchSensitivity * Time.deltaTime;
            targetPitch = Mathf.Clamp(targetPitch, minPitchAngle, maxPitchAngle);
        }

        private void UpdateCameraTransform()
        {
            // Smoothly interpolate rotation angles
            currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVelocity, rotationSmoothTime);
            currentPitch = Mathf.SmoothDampAngle(currentPitch, targetPitch, ref pitchVelocity, rotationSmoothTime);

            Quaternion targetRotation = Quaternion.Euler(currentPitch, currentYaw, 0f);

            // Smoothly interpolate pivot follow position
            Vector3 desiredPivot = target.position + targetPivotOffset;
            currentFollowPosition = Vector3.SmoothDamp(currentFollowPosition, desiredPivot, ref followVelocity, positionFollowSmoothTime);

            // Calculate desired camera position based on rotation and default distance
            Vector3 cameraDirection = targetRotation * -Vector3.forward;
            float desiredDistance = defaultDistance;

            // Perform spherecast to detect environmental geometry blocking camera view
            RaycastHit hit;
            if (Physics.SphereCast(currentFollowPosition, collisionRadius, cameraDirection, out hit, defaultDistance, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                // If obstructed, pull camera in front of the obstacle with safe padding
                desiredDistance = Mathf.Clamp(hit.distance - collisionRadius, minDistance, maxDistance);
            }

            // Smooth distance transitions (pulling in happens faster than pushing out for good responsiveness)
            float speed = (desiredDistance < currentDistance) ? collisionSmoothSpeed * 1.5f : collisionSmoothSpeed;
            currentDistance = Mathf.Lerp(currentDistance, desiredDistance, speed * Time.deltaTime);

            Vector3 finalPosition = currentFollowPosition + (cameraDirection * currentDistance);

            transform.position = finalPosition;
            transform.rotation = targetRotation;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                playerInput = target.GetComponent<IPlayerInput>();
                currentFollowPosition = target.position + targetPivotOffset;
            }
        }
    }
}
