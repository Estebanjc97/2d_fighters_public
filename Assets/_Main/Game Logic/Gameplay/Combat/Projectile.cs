using QueChimbaGames.Core.Patterns.ObjectPooling;
using QueChimbaGames.PoliticalFighter.Interfaces;
using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Combat
{
    [RequireComponent(typeof(Collider2D), typeof(PooleableObject), typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour, IProjectile
    {
        [SerializeField] Vector2 Direction;
        [SerializeField] float Force;
        [SerializeField] float ImpactAmount;

        private Collider2D m_Collider;
        private Rigidbody2D m_Rigidbody;
        private PooleableObject m_PooleableObject;
        public UnityEvent OnHitEvent;

        public Collider2D Collider => m_Collider;

        public UnityEvent OnHit => OnHitEvent;

        public Rigidbody2D Rigidbody => m_Rigidbody;

        private void Awake()
        {
            GetComponents();
        }

        private void Start()
        {
            m_Collider.isTrigger = true;
        }

        private void OnEnable()
        {
            Launch();
        }

        private void OnDisable()
        {
            m_Rigidbody.linearVelocity = Vector2.zero;
        }

        private void Launch()
        {
            m_Rigidbody.AddForce(Direction * Force, ForceMode2D.Impulse);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<Hurtbox>(out Hurtbox hurtbox))
            {
                hurtbox.Hurt();
                Hit();
            }
        }

        private void GetComponents()
        {
            m_Collider = GetComponent<Collider2D>();
            m_Rigidbody = GetComponent<Rigidbody2D>();
            m_PooleableObject = GetComponent<PooleableObject>();
        }

        public void Hit()
        {
            OnHit.Invoke();
            m_PooleableObject.ReturnToPool();
        }
    }
}
