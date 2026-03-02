using QueChimbaGames.PoliticalFighter.Base;
using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Animation
{
    public class RangeAttackBehaviour : StateMachineBehaviour
    {
        [Header("Time Config")]
        [Tooltip("Percentage when fire the attack (0.5 is 50%)")]
        [Range(0f, 1f)]
        public float executionPercentage = 0.5f;

        private CombatBase combatBase;
        private bool hasExecuted;

        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            hasExecuted = false;

            if (animator.TryGetComponent<CombatBase>(out CombatBase combat))
            {
                combatBase = combat;
            }
        }

        override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!hasExecuted && stateInfo.normalizedTime >= executionPercentage)
            {
                if (combatBase == null && animator.TryGetComponent<CombatBase>(out CombatBase combat))
                {
                    combatBase = combat;
                }

                if (combatBase != null)
                {
                    combatBase.LaunchProjectile();
                } else
                {
                    Debug.LogWarning("CombatBase component not found on the animator's GameObject.", animator.gameObject);
                }

                hasExecuted = true;
            }
        }
    }
}