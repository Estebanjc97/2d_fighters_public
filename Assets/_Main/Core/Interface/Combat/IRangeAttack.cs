using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IRangeAttack
    {
        public float RangeAttackCooldownTime { get; }
        public IProjectileLauncher RangeAttackLauncher { get; }
        public UnityEvent OnRangeAttackStart { get; }
        public UnityEvent OnRangeAttackEnd { get; }
        public void InputRangeAttack();
        public void LaunchProjectile();
    }
}
