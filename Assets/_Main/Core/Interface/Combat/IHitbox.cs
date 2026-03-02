using QueChimbaGames.PoliticalFighter.Enums;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IHitbox
    {
        public AttackType AttackType { get; }

        public AttackEvent OnHit { get; }

        public void CheckHit();
    }
}