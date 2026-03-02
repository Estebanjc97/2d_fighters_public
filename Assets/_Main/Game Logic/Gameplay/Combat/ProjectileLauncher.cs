using QueChimbaGames.Core.Patterns.ObjectPooling;
using QueChimbaGames.PoliticalFighter.Interfaces;
using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Combat
{
    [RequireComponent(typeof(SimpleObjectPool))]
    public class ProjectileLauncher : MonoBehaviour, IProjectileLauncher
    {
        [SerializeField] private Transform m_LaunchPoint;

        private SimpleObjectPool m_ObjectPool;

        public Vector3 LaunchPoint => m_LaunchPoint.position;

        public void Launch()
        {
            GameObject proj = m_ObjectPool.Pool.Get();
            proj.transform.position = m_LaunchPoint.position;
        }

        private void Awake()
        {
            m_ObjectPool = GetComponent<SimpleObjectPool>();
        }
    }
}
