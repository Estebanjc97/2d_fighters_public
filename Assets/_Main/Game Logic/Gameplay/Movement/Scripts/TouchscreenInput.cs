using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace QueChimbaGames.PoliticalFighter.Movement
{
    // This is an adaptation from Starter Assets TouchscreenInput.
    public class TouchscreenInput : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Move joystick magnitude is in [-1;1] range, this multiply it before sending it to move event")]
        public float MoveMagnitudeMultiplier = 1.0f;

        [Header("Events")]
        public UnityEvent<Vector2> MoveEvent;
        public UnityEvent<bool> PuchEvent;
        public UnityEvent<bool> KickEvent;
        public UnityEvent<bool> RangeAttackEvent;

        private UIDocument m_Document;

        private VirtualJoystick m_MoveJoystick;

        private void Awake()
        {
            m_Document = GetComponent<UIDocument>();

            var safeArea = Screen.safeArea;

            var root = m_Document.rootVisualElement;

            root.style.position = Position.Absolute;
            root.style.left = safeArea.xMin;
            root.style.right = Screen.width - safeArea.xMax;
            root.style.top = Screen.height - safeArea.yMax;
            root.style.bottom = safeArea.yMin;
        }

        private void Start()
        {
            var joystickMove = m_Document.rootVisualElement.Q<VisualElement>("JoystickMove");
            var joystickLook = m_Document.rootVisualElement.Q<VisualElement>("JoystickLook");

            m_MoveJoystick = new VirtualJoystick(joystickMove);
            m_MoveJoystick.JoystickEvent.AddListener(mov =>
            {
                MoveEvent.Invoke(mov * MoveMagnitudeMultiplier);
            }); ;

            var puchButton = m_Document.rootVisualElement.Q<VisualElement>("ButtonPunch");
            puchButton.RegisterCallback<PointerEnterEvent>(evt => { PuchEvent.Invoke(true); });
            puchButton.RegisterCallback<PointerLeaveEvent>(evt => { PuchEvent.Invoke(false); });

            var kickButton = m_Document.rootVisualElement.Q<VisualElement>("ButtonKick");
            kickButton.RegisterCallback<PointerEnterEvent>(evt => { KickEvent.Invoke(true); });
            kickButton.RegisterCallback<PointerLeaveEvent>(evt => { KickEvent.Invoke(false); });

            var rangeAttackButton = m_Document.rootVisualElement.Q<VisualElement>("ButtonRangeAttack");
            rangeAttackButton.RegisterCallback<PointerEnterEvent>(evt => { RangeAttackEvent.Invoke(true); });
            rangeAttackButton.RegisterCallback<PointerLeaveEvent>(evt => { RangeAttackEvent.Invoke(false); });
        }
    }

    public class VirtualJoystick
    {
        public VisualElement BaseElement;
        public VisualElement Thumbstick;

        public UnityEvent<Vector2> JoystickEvent = new();

        public VirtualJoystick(VisualElement root)
        {
            BaseElement = root;
            Thumbstick = root.Q<VisualElement>("JoystickHandle");

            BaseElement.RegisterCallback<PointerDownEvent>(HandlePress);
            BaseElement.RegisterCallback<PointerMoveEvent>(HandleDrag);
            BaseElement.RegisterCallback<PointerUpEvent>(HandleRelease);
        }

        void HandlePress(PointerDownEvent evt)
        {
            BaseElement.CapturePointer(evt.pointerId);
        }

        void HandleRelease(PointerUpEvent evt)
        {
            BaseElement.ReleasePointer(evt.pointerId);

            Thumbstick.style.left = Length.Percent(50);
            Thumbstick.style.top = Length.Percent(50);

            JoystickEvent.Invoke(Vector2.zero);
        }

        void HandleDrag(PointerMoveEvent evt)
        {
            if (!BaseElement.HasPointerCapture(evt.pointerId)) return;

            var width = BaseElement.contentRect.width;
            var center = new Vector3(width / 2, width / 2);
            var centerToPosition = evt.localPosition - center;

            if (centerToPosition.magnitude > width / 2)
            {
                centerToPosition = centerToPosition.normalized * width / 2;
            }

            var newPos = center + centerToPosition;

            Thumbstick.style.left = newPos.x;
            Thumbstick.style.top = newPos.y;

            centerToPosition /= (width / 2);
            //we invert y as the y of UI goes down, but pushing the joystick up is expected to give a positive y value
            centerToPosition.y *= -1;

            JoystickEvent.Invoke(centerToPosition);
        }
    }
}
