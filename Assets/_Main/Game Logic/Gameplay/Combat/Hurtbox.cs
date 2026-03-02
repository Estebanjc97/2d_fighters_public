using QueChimbaGames.PoliticalFighter.Interfaces;
using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Combat
{
    [RequireComponent(typeof(Collider2D))]
    public class Hurtbox : MonoBehaviour, IHurtbox
    {
        [Header("Hurtbox Settings")]
        [SerializeField] private HurtboxType m_Type;

        private Collider2D m_Collider2D;

        public HurtEvent OnHurtEvent;

        public HurtboxType HurtboxType => m_Type;

        public Collider2D Collider2D => m_Collider2D;

        public HurtEvent OnHurt => OnHurtEvent;


        private void Awake()
        {
            GetComponents();
        }

        private void Start()
        {
            m_Collider2D.isTrigger = true;
        }

        private void GetComponents()
        {
            m_Collider2D = GetComponent<Collider2D>();
        }

        public void Hurt()
        {
            OnHurt?.Invoke(m_Type);
        }

    }

}