using System.Collections;
using UnityEngine;

public class Lab5AssetLazyLoader : MonoBehaviour
{
    public string resourcePath = "SomeAsset";

    private Object loadedAsset;

    [ContextMenu("Load On Demand")]
    public void LoadOnDemand()
    {
        if (loadedAsset != null)
        {
            Debug.Log("[Lazy] Already loaded, using cache");
            return;
        }

        StartCoroutine(LoadAsync());
    }

    private IEnumerator LoadAsync()
    {
        ResourceRequest req = Resources.LoadAsync(resourcePath);
        while (!req.isDone)
            yield return null;

        loadedAsset = req.asset;
        Debug.Log($"[Lazy] Loaded {resourcePath}: {(loadedAsset != null ? "OK" : "NULL")}");
    }

    [ContextMenu("Unload")]
    public void Unload()
    {
        if (loadedAsset != null)
        {
            Resources.UnloadAsset(loadedAsset);
            loadedAsset = null;
            Debug.Log("[Lazy] Unloaded");
        }
    }
}