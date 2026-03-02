using QueChimbaGames.PoliticalFighter.Combat;
using QueChimbaGames.PoliticalFighter.Enums;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IMeleeAttack
    {
        public List<Hitbox> Hitboxes { get; }

        public Coroutine MeleeCombatCoroutine { get; }

        public AttackEvent OnMeleeAttackStart { get; }
        public AttackEvent OnMeleeAttackHit { get; }

        public void InputMeleeAttack(AttackType type);

    }
}
