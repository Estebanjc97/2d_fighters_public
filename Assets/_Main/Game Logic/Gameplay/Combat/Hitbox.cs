using QueChimbaGames.PoliticalFighter.Enums;
using QueChimbaGames.PoliticalFighter.Interfaces;
using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Combat
{
    public class Hitbox : MonoBehaviour, IHitbox
    {
        [Header("Hitbox Settings")]
        [SerializeField] private AttackType m_AttackType;
        [SerializeField] private Vector2 AttackSize;
        [Tooltip("Hitbox Offset")]
        [SerializeField] private Vector2 HitboxOffset;
        [SerializeField] private LayerMask HurtboxLayer;

        [Header("Optimization Settings")]
        [SerializeField] private int MaxHits = 5;

        private Collider2D[] m_HitBuffer;
        private ContactFilter2D m_ContactFilter;

        public AttackEvent OnHitEvent;

        public AttackType AttackType => m_AttackType;
        public AttackEvent OnHit => OnHitEvent;

        private void Awake()
        {
            m_HitBuffer = new Collider2D[MaxHits];

            m_ContactFilter = new ContactFilter2D();
            m_ContactFilter.useLayerMask = true;
            m_ContactFilter.layerMask = HurtboxLayer;
            m_ContactFilter.useTriggers = true;
        }

        public void CheckHit()
        {
            Vector2 origin = (Vector2)transform.position + HitboxOffset;

            int hitsCount = Physics2D.OverlapBox(origin, AttackSize, 0f, m_ContactFilter, m_HitBuffer);

            for (int i = 0; i < hitsCount; i++)
            {
                Collider2D hit = m_HitBuffer[i];

                if (hit.TryGetComponent<IHurtbox>(out IHurtbox hurbox))
                {
                    hurbox.Hurt();
                }

                PerformHit();
            }
        }

        private void PerformHit()
        {
            OnHit?.Invoke(m_AttackType);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;

            Vector2 origin = (Vector2)transform.position + HitboxOffset;
            Gizmos.DrawWireCube(origin, AttackSize);
        }
    }
}