using System;
using System.Collections.Generic;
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
            foreach (var item in _handles)
            {
                item.Release();
            }
            _handles.Clear();
        }

        public T LoadComponent<T>(string address) where T : Component
        {
            AsyncOperationHandle<GameObject> handle = Addressables.LoadAssetAsync<GameObject>(address);

            handle.WaitForCompletion();

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                _handles.Add(handle);
                GameObject objectInAddressables = handle.Result;
                T component = objectInAddressables.GetComponent<T>();
                return component;
            }
            else
            {
                Addressables.Release(handle);
                return null;
            }

        }

        public T LoadObject<T>(string address) where T : UnityEngine.Object
        {
            var handle = Addressables.LoadAssetAsync<T>(address);
            handle.WaitForCompletion();

            if(handle.Status == AsyncOperationStatus.Succeeded)
            {
                _handles.Add(handle);
                T newObject = handle.Result;
                return newObject;
            }
            else
            {
                handle.Release();
                return null;
            }
        }
    }
}