using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject m_enemyPrefab;
    [SerializeField] private GameObject m_wallPrefab;
    [SerializeField] private GameObject m_heroBallPrefab;
    [SerializeField] private GameObject m_slingshotPrefab;

    [Header("Level Data")]
    [SerializeField] private LevelData[] m_levels;

    [Header("Fallback - Generate Random")]
    [SerializeField] private int m_defaultEnemyCount = 5;
    [SerializeField] private float m_roomWidth = 5f;
    [SerializeField] private float m_roomHeight = 8f;

    private void Start()
    {
        GenerateLevel();
    }

    private void GenerateLevel()
    {
        int levelIndex = GameManager.Instance.CurrentLevel;
        
        if (m_levels != null && levelIndex - 1 < m_levels.Length && m_levels[levelIndex - 1] != null)
        {
            GenerateFromData(m_levels[levelIndex - 1]);
        }
        else
        {
            GenerateRandom(levelIndex);
        }
    }

    private void GenerateFromData(LevelData data)
    {
        // Spawn enemies
        int enemyCount = data.enemies != null ? data.enemies.Length : 0;
        GameManager.Instance.InitLevel(enemyCount);

        if (data.enemies != null)
        {
            foreach (var spawn in data.enemies)
            {
                GameObject enemy = Instantiate(m_enemyPrefab, spawn.position, Quaternion.identity);
                var enemyComp = enemy.GetComponent<Enemy>();
                // Enemy component will use its serialized defaults
            }
        }

        // Spawn ball
        SpawnBallAndSlingshot(data.ballStartPosition);
    }

    private void GenerateRandom(int level)
    {
        int enemyCount = m_defaultEnemyCount + (level - 1) * 2;
        GameManager.Instance.InitLevel(enemyCount);

        float minX = -m_roomWidth * 0.4f;
        float maxX = m_roomWidth * 0.4f;
        float minY = -m_roomHeight * 0.1f;
        float maxY = m_roomHeight * 0.4f;

        for (int i = 0; i < enemyCount; i++)
        {
            float x = Random.Range(minX, maxX);
            float y = Random.Range(minY, maxY);
            Vector2 pos = new Vector2(x, y);
            Instantiate(m_enemyPrefab, pos, Quaternion.identity);
        }

        SpawnBallAndSlingshot(new Vector2(0, -m_roomHeight * 0.4f));
    }

    private void SpawnBallAndSlingshot(Vector2 ballPos)
    {
        GameObject ball = Instantiate(m_heroBallPrefab, ballPos, Quaternion.identity);
        GameObject slingshot = Instantiate(m_slingshotPrefab, ballPos, Quaternion.identity);

        var controller = slingshot.GetComponent<SlingshotController>();
        if (controller != null)
        {
            // Use reflection or public field to assign ball reference at runtime
            // For simplicity, we use a FindObjectOfType approach in SlingshotController
        }
    }
}
