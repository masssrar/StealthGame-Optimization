using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Lab2AssetLoader : MonoBehaviour
{
    private readonly Dictionary<string, Object> assetCache = new Dictionary<string, Object>();
    private readonly Dictionary<int, int> damageCache = new Dictionary<int, int>();

    public IEnumerator LoadSceneAsync(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[Lab2] —цена '{sceneName}' не найдена в Build Profiles");
            yield break;
        }

        Debug.Log($"[Lab2] Start async load: {sceneName}");

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        if (op == null)
        {
            Debug.LogError($"[Lab2] LoadSceneAsync вернул null");
            yield break;
        }

        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            yield return null;
        }

        Debug.Log($"[Lab2] Scene loaded to 90%, activating...");

        yield return null;
        yield return null;

        op.allowSceneActivation = true;

        while (!op.isDone)
        {
            yield return null;
        }

        Debug.Log($"[Lab2] Scene activated: {sceneName}");
    }

    public T GetAssetLazy<T>(string path) where T : Object
    {
        if (assetCache.TryGetValue(path, out Object cached))
            return cached as T;

        T loaded = Resources.Load<T>(path);
        assetCache[path] = loaded;
        return loaded;
    }

    public int GetCachedDamage(int weaponId, int enemyId)
    {
        int key = weaponId * 1000 + enemyId;
        if (damageCache.TryGetValue(key, out int cached))
            return cached;

        int result = 0;
        for (int i = 0; i < 100000; i++)
            result += (weaponId + enemyId + i) % 7;

        damageCache[key] = result;
        return result;
    }
}