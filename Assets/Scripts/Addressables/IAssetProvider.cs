using UnityEngine;

namespace Lines
{
    public interface IAssetProvider
    {
        T LoadComponent<T>(string address) where T : Component;

        T LoadObject<T>(string address) where T : Object;
    }
}
