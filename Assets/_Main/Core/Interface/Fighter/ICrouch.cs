using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface ICrouch
    {
        public bool IsCrouching { get; }
        public UnityEvent OnCrouchStart { get; }
        public UnityEvent OnCrouchEnd { get; }
        public void StartCrouch();
        public void EndCrouch();
    }
}
