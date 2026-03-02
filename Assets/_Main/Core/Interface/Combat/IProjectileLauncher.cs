using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface IProjectileLauncher
    {
        public Vector3 LaunchPoint { get; }

        public void Launch();
    }
}
