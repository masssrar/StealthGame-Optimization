using UnityEngine;

public class Lab2GameManager : MonoBehaviour
{
    public static Lab2GameManager Instance { get; private set; }

    public Lab2EnemyPool EnemyPool { get; private set; }
    public Lab2AssetLoader AssetLoader { get; private set; }

    private int score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        EnemyPool = GetComponent<Lab2EnemyPool>();
        AssetLoader = GetComponent<Lab2AssetLoader>();
    }

    public void AddScore(int value)
    {
        score += value;
        Debug.Log($"[Lab2] Score: {score}");
    }
}