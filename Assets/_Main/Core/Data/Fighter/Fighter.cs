using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Data
{
    [CreateAssetMenu(fileName = "Fighter", menuName = "Data/Figther")]
    public class Fighter : ScriptableObject
    {
        public float MaxHealth = 100f;
        public float InitialMeleeAttackDamage = 10f;
        public float InitialRangeAttackDamage = 8f;
        public float PunchAttackBonnifier = 2f;
        public float KickAttackBonnifier = 3f;
        public float ComboAttackBonnifier = 5f;
        public float MovementSpeed = 5f;
        public float JumpForce = 10f;
        public float DownDashForce = 7f;
        public float GravityMultiplier = 1f;
    }
}
