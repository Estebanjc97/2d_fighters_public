using QueChimbaGames.PoliticalFighter.Combat;
using QueChimbaGames.PoliticalFighter.Enums;
using QueChimbaGames.PoliticalFighter.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Base
{
    public abstract class CombatBase : MonoBehaviour, IMeleeAttack, ICombo, IRangeAttack
    {
        [Header("Hitboxes")]
        [SerializeField] List<Hitbox> m_Hitboxes;
        
        [Header("Hurtboxes")]
        [SerializeField] List<Hurtbox> m_Hurtboxes;

        [Header("Combo Settings")]
        [Range(0,2)]
        [SerializeField] int MaxComboLevel = 2;
        [SerializeField] float ComboWindowTime = 2f;

        [Header("Range Attack Settings")]
        [SerializeField] float RangeAttackCooldown = 5f;
        [SerializeField] ProjectileLauncher m_RangeAttackLauncher;

        [Header("Combat Events")]
        public AttackEvent OnMeleeAttackStartEvent;
        public AttackEvent OnMeleeAttackHitEvent;
        public HurtEvent OnHurtEvent;
        public UnityEvent OnRangeAttackStartEvent;
        public UnityEvent OnRangeAttackEndEvent;

        [Header("Combo Envents")]
        public UnityEvent OnComboWindowOpenEvent;
        public UnityEvent OnComboWindowCloseEvent;

        public int CurrentComboLevel { get; private set; } = 0;

        public bool IsAttacking { get; private set; } = false;
        public bool IsBeingAttack { get; private set; } = false;

        private bool IsCheckingHit = false;

        private bool CanPerformCombo = false;

        private Coroutine InternalMeleeCombatCoroutine;
        private Coroutine ComboWindowCoroutine;

        #region IMeleeAttack

        public List<Hitbox> Hitboxes => m_Hitboxes;

        public Coroutine MeleeCombatCoroutine => InternalMeleeCombatCoroutine;

        public AttackEvent OnMeleeAttackStart => OnMeleeAttackStartEvent;

        public AttackEvent OnMeleeAttackHit => OnMeleeAttackHitEvent;

        #endregion

        #region ICombo
        public UnityEvent OnComboWindowOpen => OnComboWindowOpenEvent;

        public UnityEvent OnComboWindowClosed => OnComboWindowCloseEvent;

        #endregion

        #region IRangeAttack

        public float RangeAttackCooldownTime => RangeAttackCooldown;

        public UnityEvent OnRangeAttackStart => OnRangeAttackStartEvent;

        public UnityEvent OnRangeAttackEnd => OnRangeAttackEndEvent;

        public IProjectileLauncher RangeAttackLauncher => m_RangeAttackLauncher;

        #endregion

        private void OnEnable()
        {
            ListenEvents();
        }

        private void OnDisable()
        {
            RemoveListeners();
        }

        private void Update()
        {
            if (IsAttacking && IsCheckingHit)
            {
                foreach (var hitbox in m_Hitboxes)
                {
                    hitbox.CheckHit(); 
                }
            }
        }

        private void RemoveListeners()
        {
            foreach (var hitbox in m_Hitboxes)
            {
                hitbox.OnHit.RemoveListener(Hitbox_OnHit);
            }

            foreach (var hurtbox in m_Hurtboxes)
            {
                hurtbox.OnHurt.RemoveListener(Hurtbox_OnHurt);
            }
        }

        private void ListenEvents()
        {
            foreach (var hitbox in m_Hitboxes)
            {
                hitbox.OnHit.AddListener(Hitbox_OnHit);
            }

            foreach (var hurtbox in m_Hurtboxes)
            {
                hurtbox.OnHurt.AddListener(Hurtbox_OnHurt);
            }
        }

        private void Hurtbox_OnHurt(HurtboxType type)
        {
            if (!IsBeingAttack) 
            { 
                IsBeingAttack = true;
                OnHurtEvent?.Invoke(type);
            }
        }

        private void Hitbox_OnHit(AttackType type)
        {
            if (type != AttackType.Range)
            {
                OnMeleeAttackHitEvent?.Invoke(type);
            }
        }

        public void StopReceivingAttack()
        {
            IsBeingAttack = false;
        }

        public void CheckHit()
        {
            IsCheckingHit = true;
        }

        public void StopCheckingHit()
        {
            IsCheckingHit = false;
        }

        public void InputMeleeAttack(AttackType type)
        {
            if (!CanPerform()) return;

            if (type != AttackType.Range)
            {
                if (CanPerformCombo) ExecuteAttackInCombo(type);
                else
                {
                    ExecuteAttack(type);
                }
            }
        }

        public void InputRangeAttack()
        {
            if (!CanPerform()) return;

            ExecuteAttack(AttackType.Range);
        }

        public void OpenComboWindow()
        {
            CanPerformCombo = true;
            OnComboWindowOpenEvent?.Invoke();
            ComboWindowCoroutine = StartCoroutine(CloseComboWindowRoutine());
        }

        public void LaunchProjectile()
        {
            m_RangeAttackLauncher.Launch();
        }

        public void FinishAttack()
        {
            IsAttacking = false;
            if (CurrentComboLevel == MaxComboLevel)
                ResetCombo();
        }

        private bool CanPerform()
        {
            return !IsAttacking && !IsBeingAttack;
        }

        private void CloseComboWindow()
        {
            CanPerformCombo = false;
            if (ComboWindowCoroutine != null)
            {
                StopCoroutine(ComboWindowCoroutine);
                ComboWindowCoroutine = null;
            }
            OnComboWindowCloseEvent?.Invoke();
        }

        private IEnumerator CloseComboWindowRoutine()
        {
            yield return new WaitForSeconds(ComboWindowTime);
            ResetCombo();
            CloseComboWindow();
        }

        private void ResetCombo()
        {
            CurrentComboLevel = 0;
        }

        private void ExecuteAttackInCombo(AttackType type)
        {
            CloseComboWindow(); 

            if (CurrentComboLevel <= MaxComboLevel)
                CurrentComboLevel++;

            ExecuteAttack(type);
        }

        private void ExecuteAttack(AttackType type)
        {
            IsAttacking = true;

            if (type == AttackType.Range)
            {
                OnRangeAttackStartEvent?.Invoke();
            } else
            {
                OnMeleeAttackStartEvent?.Invoke(type);
            }
        }
        
    }
}