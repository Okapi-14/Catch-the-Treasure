using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CatchTheTreasure
{
    /// <summary>
    /// Lecture des entrées, compatible avec le nouvel Input System (par défaut dans Unity 6)
    /// et l'ancien Input Manager. Tactile + souris pour le joystick, clavier pour tester dans l'éditeur.
    /// </summary>
    public static class TouchInput
    {
        public static bool GetPointer(out Vector2 position)
        {
#if ENABLE_INPUT_SYSTEM
            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.isPressed)
            {
                position = touch.primaryTouch.position.ReadValue();
                return true;
            }
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
            {
                position = mouse.position.ReadValue();
                return true;
            }
#else
            if (Input.touchCount > 0)
            {
                position = Input.GetTouch(0).position;
                return true;
            }
            if (Input.GetMouseButton(0))
            {
                position = Input.mousePosition;
                return true;
            }
#endif
            position = default;
            return false;
        }

        /// <summary>ZQSD (AZERTY) / WASD (QWERTY) / flèches.</summary>
        public static Vector2 GetKeyboard()
        {
            Vector2 v = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k != null)
            {
                // Le nouvel Input System lit la position physique : wKey = la touche Z sur un clavier AZERTY.
                if (k.wKey.isPressed || k.upArrowKey.isPressed) v.y += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) v.y -= 1f;
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) v.x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) v.x += 1f;
            }
#else
            if (Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v.y += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v.y -= 1f;
            if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) v.x -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) v.x += 1f;
#endif
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        public static bool ConfirmKeyDown()
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
#endif
        }
    }

    /// <summary>
    /// Joystick « flottant » façon hyper-casual : il apparaît là où le doigt touche l'écran
    /// et suit le doigt s'il va trop loin.
    /// </summary>
    public class Joystick
    {
        const float DeadZone = 0.15f;

        public bool Active { get; private set; }
        public bool JustPressed { get; private set; }
        public Vector2 Origin { get; private set; }
        public Vector2 Knob { get; private set; }
        public Vector2 Value { get; private set; }
        public float RadiusPx { get; private set; }

        public void Update()
        {
            RadiusPx = Mathf.Max(Screen.height * 0.06f, Screen.dpi * 0.35f);
            bool down = TouchInput.GetPointer(out Vector2 p);
            JustPressed = down && !Active;

            if (!down)
            {
                Active = false;
                Value = Vector2.zero;
                return;
            }

            if (!Active)
            {
                Active = true;
                Origin = p;
            }

            Vector2 d = p - Origin;
            if (d.magnitude > RadiusPx)
            {
                Origin += d - d.normalized * RadiusPx;
                d = p - Origin;
            }
            Knob = Origin + d;

            Vector2 v = d / RadiusPx;
            float m = v.magnitude;
            Value = m < DeadZone ? Vector2.zero : v / m * Mathf.InverseLerp(DeadZone, 0.85f, m);
        }
    }
}
