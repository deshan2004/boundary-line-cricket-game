using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MobileRacing.Input
{
    /// <summary>
    /// Professional Mobile Racing Input controller.
    /// Supports touch UI screen buttons, mobile device accelerometer/tilt steering,
    /// gamepad analog triggers/sticks, and keyboard/mouse fallback.
    /// </summary>
    public class MobileRacingInput : MonoBehaviour, IRacingInput
    {
        [Header("Steering Configuration")]
        [SerializeField] private bool useTiltSteering = false;
        [SerializeField] private float tiltSensitivity = 2.0f;
        [SerializeField] private float tiltDeadzone = 0.05f;

        [Header("Keyboard / Gamepad Sensitivity")]
        [SerializeField] private float steeringSensitivity = 1.0f;

        // Interface properties
        public float Steering { get; private set; }
        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public bool Handbrake { get; private set; }
        public bool Nitro { get; private set; }
        public bool Respawn { get; private set; }

        // Virtual Touch UI setters (called by UI buttons / sliders)
        private float virtualSteering;
        private float virtualThrottle;
        private float virtualBrake;
        private bool virtualHandbrake;
        private bool virtualNitro;

        private void Update()
        {
            ReadInput();
        }

        private void ReadInput()
        {
            float steer = 0f;
            float throttle = 0f;
            float brake = 0f;
            bool handbrake = false;
            bool nitro = false;
            bool respawn = false;

            // 1. Mobile Tilt / Accelerometer Steering
            if (useTiltSteering)
            {
                float accelX = UnityEngine.Input.acceleration.x;
                if (Mathf.Abs(accelX) > tiltDeadzone)
                {
                    steer = Mathf.Clamp(accelX * tiltSensitivity, -1f, 1f);
                }
            }

#if ENABLE_INPUT_SYSTEM
            // 2. Modern Input System (Gamepad & Keyboard)
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;

            if (keyboard != null)
            {
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) steer += steeringSensitivity;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) steer -= steeringSensitivity;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) throttle = 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) brake = 1f;
                if (keyboard.spaceKey.isPressed) handbrake = true;
                if (keyboard.leftShiftKey.isPressed) nitro = true;
                if (keyboard.rKey.wasPressedThisFrame) respawn = true;
            }

            if (gamepad != null)
            {
                float stickX = gamepad.leftStick.ReadValue().x;
                if (Mathf.Abs(stickX) > 0.05f) steer = stickX;

                float rightTrigger = gamepad.rightTrigger.ReadValue();
                if (rightTrigger > 0.05f) throttle = rightTrigger;

                float leftTrigger = gamepad.leftTrigger.ReadValue();
                if (leftTrigger > 0.05f) brake = leftTrigger;

                if (gamepad.buttonSouth.isPressed) handbrake = true;
                if (gamepad.buttonEast.isPressed) nitro = true;
                if (gamepad.buttonNorth.wasPressedThisFrame) respawn = true;
            }
#else
            // Legacy Input Fallback
            if (!useTiltSteering)
            {
                steer = UnityEngine.Input.GetAxis("Horizontal");
            }
            float vert = UnityEngine.Input.GetAxis("Vertical");
            if (vert > 0f) throttle = vert;
            if (vert < 0f) brake = -vert;
            handbrake = UnityEngine.Input.GetKey(KeyCode.Space);
            nitro = UnityEngine.Input.GetKey(KeyCode.LeftShift);
            respawn = UnityEngine.Input.GetKeyDown(KeyCode.R);
#endif

            // 3. Blend in Virtual Touch Controls (Takes priority if touched on mobile screen)
            if (Mathf.Abs(virtualSteering) > 0.01f) steer = virtualSteering;
            if (virtualThrottle > 0.01f) throttle = virtualThrottle;
            if (virtualBrake > 0.01f) brake = virtualBrake;
            if (virtualHandbrake) handbrake = true;
            if (virtualNitro) nitro = true;

            Steering = Mathf.Clamp(steer, -1.0f, 1.0f);
            Throttle = Mathf.Clamp01(throttle);
            Brake = Mathf.Clamp01(brake);
            Handbrake = handbrake;
            Nitro = nitro;
            Respawn = respawn;
        }

        // --- Touch UI Callbacks ---
        public void SetTouchSteering(float value) => virtualSteering = Mathf.Clamp(value, -1f, 1f);
        public void SetTouchThrottle(float value) => virtualThrottle = Mathf.Clamp01(value);
        public void SetTouchBrake(float value) => virtualBrake = Mathf.Clamp01(value);
        public void SetTouchHandbrake(bool value) => virtualHandbrake = value;
        public void SetTouchNitro(bool value) => virtualNitro = value;
        public void SetTiltSteeringEnabled(bool enabled) => useTiltSteering = enabled;
    }
}
