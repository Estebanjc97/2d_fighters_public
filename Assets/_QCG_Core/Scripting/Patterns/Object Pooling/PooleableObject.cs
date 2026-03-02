using UnityEngine;
using UnityEngine.Pool;

namespace QueChimbaGames.Core.Patterns.ObjectPooling
{
    public class PooleableObject : MonoBehaviour
    {
        [SerializeField] private float lifeTime = 5f;

        private IObjectPool<GameObject> _pool;

        void OnEnable()
        {
            CancelInvoke(nameof(ReturnToPool));
            Invoke(nameof(ReturnToPool), lifeTime);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(ReturnToPool));
        }

        public void SetPool(IObjectPool<GameObject> pool)
        {
            _pool = pool;
        }

        public void ReturnToPool()
        {
            if (_pool != null)
            {
                CancelInvoke(nameof(ReturnToPool));
                _pool.Release(gameObject);
            }
            else
            {
                Debug.LogWarning("Pool not set for this object.");
                Destroy(gameObject);
            }
        }
    }
}