

using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

    namespace Lines
    {
        public class BallPool
        {
            private readonly DiContainer _container;
            private readonly RectTransform _canvasPoolContainer;
            private readonly Stack<BallView> _pool = new();

            private GameObject _prefab;
            private Transform _root;
            private UniTaskCompletionSource _configuredUTCS = new UniTaskCompletionSource();
            
            private bool IsConfigured => _prefab != null;
            
            public UniTask WaitConfiguredAsync() => _configuredUTCS.Task; 

            public BallPool(DiContainer container, [Inject(Id = "PoolContainer")] RectTransform poolContainer)
            {
                _container = container;
                _canvasPoolContainer = poolContainer;
            }

            public void Configure(GameObject prefab, int warmCount)
            {
                if (prefab is null) return;
                if (_prefab is not null) return;

                _prefab = prefab;
                
                GameObject poolObj = new GameObject("BallsPool", typeof(RectTransform));
                poolObj.transform.SetParent(_canvasPoolContainer, false);
                _root = poolObj.transform;

                for (int i = 0; i < warmCount; i++)
                {
                    var v = CreateNew();
                    _pool.Push(v);
                }
                
                _configuredUTCS.TrySetResult();
            }

            public BallView Spawn()
            {
                if (!IsConfigured) return null;

                var v = _pool.Count > 0 ? _pool.Pop() : CreateNew();
    
                return v;
            }

            public void Despawn(BallView v)
            {
                if (v is null) return;

                v.gameObject.SetActive(false);

                if (_root is not null)
                    v.transform.SetParent(_root, false);

                _pool.Push(v);
            }

            private BallView CreateNew()
            {
                return _container.InstantiatePrefabForComponent<BallView>(_prefab, _root);
            }
        }
    }