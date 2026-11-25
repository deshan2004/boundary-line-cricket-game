using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace AdventureGame.Player
{
    /// <summary>
    /// Handles player input seamlessly with support for both the modern Input System and legacy fallback.
    /// </summary>
    public class PlayerInputHandler : MonoBehaviour, IPlayerInput
    {
        [Header("Sensitivity Settings")]
        [SerializeField] private float mouseSensitivityX = 1.0f;
        [SerializeField] private float mouseSensitivityY = 1.0f;
        [SerializeField] private bool invertY = false;

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool JumpTriggered { get; private set; }
        public bool SprintHeld { get; private set; }

        private void Update()
        {
            ReadInput();
        }

        private void LateUpdate()
        {
            // Reset single-frame triggers after game loop consumption
            JumpTriggered = false;
        }

        private void ReadInput()
        {
#if ENABLE_INPUT_SYSTEM
            // New Input System handling (Keyboard & Mouse / Gamepad)
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            var gamepad = Gamepad.current;

            Vector2 move = Vector2.zero;
            Vector2 look = Vector2.zero;
            bool jump = false;
            bool sprint = false;

            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) move.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) move.y -= 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) move.x -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) move.x += 1f;

                if (keyboard.spaceKey.wasPressedThisFrame) jump = true;
                if (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed) sprint = true;
            }

            if (mouse != null)
            {
                Vector2 mouseDelta = mouse.delta.ReadValue();
                look.x = mouseDelta.x * mouseSensitivityX * 0.1f;
                look.y = mouseDelta.y * mouseSensitivityY * 0.1f * (invertY ? 1f : -1f);
            }

            if (gamepad != null)
            {
                Vector2 stickMove = gamepad.leftStick.ReadValue();
                if (stickMove.sqrMagnitude > 0.01f) move = stickMove;

                Vector2 stickLook = gamepad.rightStick.ReadValue();
                if (stickLook.sqrMagnitude > 0.01f)
                {
                    look.x += stickLook.x * mouseSensitivityX * 2.0f;
                    look.y += stickLook.y * mouseSensitivityY * 2.0f * (invertY ? 1f : -1f);
                }

                if (gamepad.buttonSouth.wasPressedThisFrame) jump = true;
                if (gamepad.leftStickButton.isPressed) sprint = true;
            }

            MoveInput = Vector2.ClampMagnitude(move, 1.0f);
            LookInput = look;
            if (jump) JumpTriggered = true;
            SprintHeld = sprint;
#else
            // Legacy Input fallback
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");
            MoveInput = Vector2.ClampMagnitude(new Vector2(moveX, moveY), 1.0f);

            float lookX = Input.GetAxis("Mouse X") * mouseSensitivityX;
            float lookY = Input.GetAxis("Mouse Y") * mouseSensitivityY * (invertY ? 1f : -1f);
            LookInput = new Vector2(lookX, lookY);

            if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space))
            {
                JumpTriggered = true;
            }

            SprintHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif
        }
    }
}
