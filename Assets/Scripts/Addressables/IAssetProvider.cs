using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lines
{
    public interface IAssetProvider
    {
        UniTask<T> LoadComponent<T>(string address) where T : Component;
        UniTask<T> LoadObject<T>(string address) where T : Object;
    }
}
