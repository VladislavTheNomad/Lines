using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Lines
{
    public class AssetsService : IAssetProvider, IDisposable
    {
        private readonly List<AsyncOperationHandle> _handles = new List<AsyncOperationHandle>(2);

        public void Dispose()
        {
            foreach (var h in _handles)
                Addressables.Release(h);

            _handles.Clear();
        }

        public async UniTask<T> LoadComponent<T>(string address) where T : Component
        {
            var prefab = await LoadObject<GameObject>(address);
            return prefab != null ? prefab.GetComponent<T>() : null;
        }

        public async UniTask<T> LoadObject<T>(string address) where T : UnityEngine.Object
        {
            var handle = Addressables.LoadAssetAsync<T>(address);

            T asset;
            try
            {
                asset = await handle.Task;
            }
            catch
            {
                Addressables.Release(handle);
                return null;
            }

            if (handle.Status != AsyncOperationStatus.Succeeded || asset == null)
            {
                Addressables.Release(handle);
                return null;
            }

            _handles.Add(handle);
            return asset;
        }
    }
}