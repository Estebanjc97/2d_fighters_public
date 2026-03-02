using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IProjectile
    {
        public Rigidbody2D Rigidbody { get; }
        public Collider2D Collider { get; }

        public UnityEvent OnHit { get; }

        public void Hit();
    }
}