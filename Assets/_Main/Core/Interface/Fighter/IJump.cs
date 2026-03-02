using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IJump
    {
        public bool IsGrounded { get; }

        public UnityEvent OnJump { get; }
        public UnityEvent OnLand { get; }

        void Jump();

        void CheckGround();
    }
}
