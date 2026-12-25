using System.Collections;
using UnityEngine;

public class Lab2TestInput : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "DemoScene";
    private bool loading;

    private void Update()
    {
        if (Lab2GameManager.Instance == null) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Lab2GameManager.Instance.EnemyPool.GetEnemy(transform.position + transform.forward * 3f);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Lab2GameManager.Instance.EnemyPool.ReturnAll();
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            int dmg = Lab2GameManager.Instance.AssetLoader.GetCachedDamage(1, 2);
            Debug.Log($"[Lab2] Cached damage: {dmg}");
        }

        if (Input.GetKeyDown(KeyCode.L) && !loading)
        {
            StartCoroutine(LoadNext());
        }
    }

    private IEnumerator LoadNext()
    {
        loading = true;

        yield return null;

        yield return Lab2GameManager.Instance.AssetLoader.LoadSceneAsync(nextSceneName);

        loading = false;
    }
}