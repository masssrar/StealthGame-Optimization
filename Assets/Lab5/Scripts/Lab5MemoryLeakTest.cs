using System.Collections.Generic;
using UnityEngine;

public class Lab5MemoryLeakTest : MonoBehaviour
{
    public string assetPath = "SomeAsset";
    public int iterations = 50;

    private readonly List<Object> leaked = new List<Object>();

    [ContextMenu("Leak: Load Without Unload")]
    public void LeakLoad()
    {
        for (int i = 0; i < iterations; i++)
        {
            var obj = Resources.Load(assetPath);
            if (obj != null) leaked.Add(obj);
        }
        Debug.Log($"[Leak] Loaded {leaked.Count} objects without unload");
    }

    [ContextMenu("Fix: Load And Unload")]
    public void FixedLoad()
    {
        for (int i = 0; i < iterations; i++)
        {
            var obj = Resources.Load(assetPath);
            if (obj != null)
            {
                Resources.UnloadAsset(obj);
            }
        }
        Debug.Log($"[Fixed] Loaded and unloaded {iterations} times");
    }

    [ContextMenu("Clear Leaked")]
    public void ClearLeaked()
    {
        leaked.Clear();
        Resources.UnloadUnusedAssets();
        System.GC.Collect();
        Debug.Log("[Leak] Cleared and GC");
    }
}