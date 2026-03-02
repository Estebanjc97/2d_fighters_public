using QueChimbaGames.PoliticalFighter.Base;
using UnityEngine;
using UnityEngine.InputSystem;

namespace QueChimbaGames.PoliticalFighter.Movement
{
    public class Inputs : MonoBehaviour
    {
        [Header("Fighter Controllers")]
        [SerializeField] private FighterBase FighterController;
        [SerializeField] private CombatBase CombatController;

        [Header("Fighter Input Values")]
        public Vector2 Move;
        public bool Puch;
        public bool Kick;
        public bool RangeAttack;

        [Header("Jump Settings")]
        [Range(0, 1)]
        [SerializeField] private float JumpThreshold = 0.5f;
        [Range(-1, 0)]
        [SerializeField] private float DownDashThreshold = -0.5f;

#if ENABLE_INPUT_SYSTEM
        public void OnMove(InputValue value)
        {
            MoveInput(value.Get<Vector2>());
        }

        public void OnPuch(InputValue value)
        {
            PuchInput(value.isPressed);
        }

        public void OnKick(InputValue value)
        {
            KickInput(value.isPressed);
        }
#endif

        public void MoveInput(Vector2 newMoveDirection)
        {
            Move = newMoveDirection;
            if (FighterController != null)
            {
                FighterController.Move(newMoveDirection.x);
                if (newMoveDirection.y >= JumpThreshold)
                    FighterController.Jump();
                else if (newMoveDirection.y <= DownDashThreshold)
                {
                    if (FighterController.IsGrounded) FighterController.StartCrouch();
                    else FighterController.DashDown();
                } else
                {
                    if (FighterController.IsCrouching) FighterController.EndCrouch();
                }
            }
        }

        public void PuchInput(bool newPuchState)
        {
            Puch = newPuchState;
            if (newPuchState && CombatController != null)
            {
                CombatController.InputMeleeAttack(Enums.AttackType.Punch);
            }
        }

        public void KickInput(bool newKickState)
        {
            Kick = newKickState;
            if (CombatController != null)
            {
                CombatController.InputMeleeAttack(Enums.AttackType.Kick);
            }
        }

        public void RangeAttackInput(bool newAttackState)
        {
            RangeAttack = newAttackState;
            if (CombatController != null)
            {
                CombatController.InputRangeAttack();
            }
        }
    }
}
