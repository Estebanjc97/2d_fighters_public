using UnityEngine;
using UnityEngine.Pool;

namespace QueChimbaGames.Core.Patterns.ObjectPooling
{
    public class SimpleObjectPool : MonoBehaviour
    {
        [Header("Pool Config")]
        [Tooltip("The prefabs this pool is gonna instantiate")]
        [SerializeField] private PooleableObject prefab;

        [Tooltip("Initial capacity.")]
        [SerializeField] private int defaultCapacity = 20;

        [Tooltip("Max Pool Size.")]
        [SerializeField] private int maxSize = 100;

        private IObjectPool<GameObject> _pool;

        public IObjectPool<GameObject> Pool
        {
            get
            {
                if (_pool == null)
                {
                    _pool = new ObjectPool<GameObject>(
                        CreatePooledItem,
                        OnTakeFromPool,
                        OnReturnedToPool,
                        OnDestroyPoolObject,
                        collectionCheck: true,
                        defaultCapacity,
                        maxSize
                    );
                }
                return _pool;
            }
        }

        private void Start()
        {
            for (int i = 0; i < defaultCapacity; i++)
            {
                Pool.Release(CreatePooledItem());
            }
        }

        private GameObject CreatePooledItem()
        {
            PooleableObject instance = Instantiate(prefab);

            instance.SetPool(Pool);

            instance.transform.SetParent(transform);

            return instance.gameObject;
        }

        private void OnTakeFromPool(GameObject obj)
        {
            obj.SetActive(true);
        }

        private void OnReturnedToPool(GameObject obj)
        {
            obj.SetActive(false);
        }

        private void OnDestroyPoolObject(GameObject obj)
        {
            Destroy(obj);
        }
    }
}