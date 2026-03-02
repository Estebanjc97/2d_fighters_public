using QueChimbaGames.PoliticalFighter.Base;
using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Animation
{
    public class HurtBehaviour : StateMachineBehaviour
    {
        override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (animator.TryGetComponent<CombatBase>(out CombatBase combat))
            {
                combat.StopReceivingAttack();
            }
        }
    }
}
