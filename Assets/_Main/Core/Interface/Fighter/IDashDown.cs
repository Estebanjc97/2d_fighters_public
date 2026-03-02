using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IDashDown
    {
        public UnityEvent OnDashDown { get; }
        public void DashDown();
    }
}