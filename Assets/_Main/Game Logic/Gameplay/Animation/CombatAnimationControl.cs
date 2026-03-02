using QueChimbaGames.PoliticalFighter.Base;
using QueChimbaGames.PoliticalFighter.Enums;
using QueChimbaGames.PoliticalFighter.Interfaces;
using System;
using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Animation
{
    [RequireComponent(typeof(CombatBase))]
    public class CombatAnimationControl : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private Animator m_Animator;

        private CombatBase m_Combat;

        //Animation Hashes
        private int Punch = Animator.StringToHash("Punch");
        private int Kick = Animator.StringToHash("Kick");
        private int RangeAttack = Animator.StringToHash("RangeAttack");
        private int IsAttacking = Animator.StringToHash("IsAttacking");
        private int ComboLevel = Animator.StringToHash("Combo");
        private int ChestHit = Animator.StringToHash("ChestHit");
        private int HeadHit = Animator.StringToHash("HeadHit");
        private int LegsHit = Animator.StringToHash("LegsHit");

        private void Awake()
        {
            GetComponents();
        }

        private void OnEnable()
        {
            ListenEvents();
        }

        private void OnDisable()
        {
            RemoveEvents();
        }

        private void Update()
        {
            m_Animator.SetBool(IsAttacking, m_Combat.IsAttacking);
            m_Animator.SetInteger(ComboLevel, m_Combat.CurrentComboLevel);
        }

        private void RemoveEvents()
        {
            m_Combat.OnMeleeAttackStartEvent.RemoveListener(Combat_OnMeleeAttack);
            m_Combat.OnHurtEvent.RemoveListener(Combat_OnHurtEvent);
            m_Combat.OnRangeAttackStart.RemoveListener(Combat_OnRangeAttackStart);
        }

        private void ListenEvents()
        {
            m_Combat.OnMeleeAttackStartEvent.AddListener(Combat_OnMeleeAttack);
            m_Combat.OnHurtEvent.AddListener(Combat_OnHurtEvent);
            m_Combat.OnRangeAttackStart.AddListener(Combat_OnRangeAttackStart);
        }

        private void Combat_OnRangeAttackStart()
        {
            m_Animator.SetTrigger(RangeAttack);
        }

        private void Combat_OnHurtEvent(HurtboxType type)
        {
            switch (type)
            {
                case HurtboxType.Head:
                    m_Animator.SetTrigger(HeadHit);
                    break;
                case HurtboxType.Chest:
                    m_Animator.SetTrigger(ChestHit);
                    break;
                case HurtboxType.Legs:
                    m_Animator.SetTrigger(LegsHit);
                    break;
                default:
                    m_Animator.SetTrigger(ChestHit);
                    break;
            }
        }

        private void Combat_OnMeleeAttack(AttackType type)
        {
            if (type == AttackType.Punch)
            {
                PunchCombo();
            } else if (type == AttackType.Kick)
            {
                KickCombo();
            }
        }

        private void KickCombo()
        {
            m_Animator.SetTrigger(Kick);
        }

        private void PunchCombo()
        {
            m_Animator.SetTrigger(Punch);
        }

        private void GetComponents()
        {
            m_Animator = GetComponent<Animator>();
            m_Combat = GetComponent<CombatBase>();
        }

    }
}
