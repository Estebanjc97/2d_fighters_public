using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IHurtbox
    {
        public HurtboxType HurtboxType { get; }

        public Collider2D Collider2D { get; }

        public HurtEvent OnHurt { get; }

        public void Hurt();
    }

    public enum HurtboxType
    {
        Head,
        Chest,
        Legs
    }
}