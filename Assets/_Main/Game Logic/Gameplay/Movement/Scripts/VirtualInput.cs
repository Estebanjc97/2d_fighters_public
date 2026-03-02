using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Movement
{
    // Adaptation from StarterAssets/Runtime/Mobile/Scripts/VirtualInput.cs.
    public class VirtualInput : MonoBehaviour
    {
        [Header("Output")]
        public Inputs PlayerInputs;

        public void VirtualMoveInput(Vector2 virtualMoveDirection)
        {
            PlayerInputs.MoveInput(virtualMoveDirection);
        }

        public void VirtualPuchInput(bool virtualPuchState)
        {
            PlayerInputs.PuchInput(virtualPuchState);
        }

        public void VirtualKickInput(bool virtualKickState)
        {
            PlayerInputs.KickInput(virtualKickState);
        }

        public void VirtualRangeAttackInput(bool virtualKickState)
        {
            PlayerInputs.RangeAttackInput(virtualKickState);
        }
    }
}
