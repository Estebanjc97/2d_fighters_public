using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IDamageable
    {
        protected float Health { get; set; }

        public UnityEvent OnDamage { get; }
        public UnityEvent OnDeath { get; }

        private void TakeDamage(float damage) { }

        private void Die() { }
    }
}