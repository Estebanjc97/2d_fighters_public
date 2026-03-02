using QueChimbaGames.PoliticalFighter.Data;
using QueChimbaGames.PoliticalFighter.Interfaces;
using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Base
{
    [RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
    public abstract class FighterBase : MonoBehaviour, IMove, IJump, ICrouch, IDashDown
    {
        [Header("Fighter Data")]
        [SerializeField] private Fighter FighterData;

        [Header("Ground Check")]
        [SerializeField] private LayerMask GroundLayer;
        [SerializeField] private float GroundCheckDistance = 0.05f;

        private Collider2D m_Collider2D;
        private Rigidbody2D m_Rigidbody2D;

        private readonly RaycastHit2D[] m_GroundHits = new RaycastHit2D[1];

        [Header("Events")]
        [SerializeField] private UnityEvent m_OnJump;
        [SerializeField] private UnityEvent m_OnLand;
        [SerializeField] private UnityEvent m_OnCruchStart;
        [SerializeField] private UnityEvent m_OnCruchEnd;
        [SerializeField] private UnityEvent m_DashDown;

        private bool m_IsGrounded;
        public bool IsGrounded => m_IsGrounded;

        public UnityEvent OnJump => m_OnJump;
        public UnityEvent OnLand => m_OnLand;
        public UnityEvent OnCrouchStart => m_OnCruchStart;
        public UnityEvent OnCrouchEnd => m_OnCruchEnd;

        public UnityEvent OnDashDown => m_DashDown;

        private bool m_IsCrouching;
        public bool IsCrouching => m_IsCrouching;


        protected virtual void Awake()
        {
            GetComponents();
        }
        
        protected virtual void GetComponents() {
            m_Collider2D = GetComponent<Collider2D>();
            m_Rigidbody2D = GetComponent<Rigidbody2D>();
        }

        protected virtual void FixedUpdate()
        {
            CheckGround();
            if (!IsGrounded)
            {
                Vector3 extraGravityForce = Physics.gravity * (FighterData.GravityMultiplier - 1);
                m_Rigidbody2D.AddForce(extraGravityForce, ForceMode2D.Impulse);
            }
        }

        public Vector2 GetVelocity()
        {
            return m_Rigidbody2D.linearVelocity;
        }

        public void Move(float moveAmount)
        {
            if (IsGrounded && !IsCrouching)
            {
                float speed = FighterData != null ? FighterData.MovementSpeed : 1f;
                m_Rigidbody2D.linearVelocity = new Vector2(moveAmount * speed, m_Rigidbody2D.linearVelocity.y);
            }
        }

        public void Jump()
        {
            if (!m_IsGrounded) return;

            float force = FighterData != null ? FighterData.JumpForce : 5f;
            m_Rigidbody2D.linearVelocity = new Vector2(m_Rigidbody2D.linearVelocity.x, force);
            OnJump?.Invoke();
        }

        public void CheckGround()
        {
            Bounds bounds = m_Collider2D.bounds;
            Vector2 origin = new Vector2(bounds.center.x, bounds.min.y);

            int hits = Physics2D.RaycastNonAlloc(origin, Vector2.down, m_GroundHits, GroundCheckDistance, GroundLayer);

            bool wasGrounded = m_IsGrounded;
            m_IsGrounded = hits > 0;

            if (m_IsGrounded && !wasGrounded)
                OnLand?.Invoke();
        }

        public void StartCrouch()
        {
            if (m_IsGrounded) 
            { 
                m_IsCrouching = true;
                OnCrouchStart?.Invoke();
            }
        }

        public void EndCrouch()
        {
            if (m_IsCrouching)
            {
                m_IsCrouching = false;
                OnCrouchEnd?.Invoke();
            }
        }

        public void DashDown()
        {
            if (!m_IsGrounded)
            {
                float force = FighterData != null ? FighterData.DownDashForce : 5f;
                m_Rigidbody2D.linearVelocity = new Vector2(m_Rigidbody2D.linearVelocity.x, - force);
                OnDashDown?.Invoke();
            }
        }
    }
}
