using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int m_score;
    private int m_currentLevel = 1;
    private int m_maxUnlockedLevel = 1;
    private int m_totalEnemies;
    private int m_enemiesSlain;
    private bool m_isGameOver;

    public int Score => m_score;
    public int CurrentLevel => m_currentLevel;
    public int MaxUnlockedLevel => m_maxUnlockedLevel;
    public int TotalEnemies => m_totalEnemies;
    public int EnemiesSlain => m_enemiesSlain;
    public bool IsGameOver => m_isGameOver;

    public System.Action<int> OnScoreChanged;
    public System.Action OnGameOver;
    public System.Action OnLevelComplete;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadProgress();
    }

    public void InitLevel(int enemyCount)
    {
        m_score = 0;
        m_enemiesSlain = 0;
        m_totalEnemies = enemyCount;
        m_isGameOver = false;
        OnScoreChanged?.Invoke(m_score);
    }

    public void AddScore(int points)
    {
        if (m_isGameOver) return;
        m_score += points;
        m_enemiesSlain++;
        OnScoreChanged?.Invoke(m_score);

        if (m_enemiesSlain >= m_totalEnemies)
        {
            LevelComplete();
        }
    }

    public void BallLost()
    {
        if (m_isGameOver) return;
        m_isGameOver = true;
        OnGameOver?.Invoke();
    }

    private void LevelComplete()
    {
        m_isGameOver = true;
        if (m_currentLevel >= m_maxUnlockedLevel)
        {
            m_maxUnlockedLevel = m_currentLevel + 1;
            SaveProgress();
        }
        OnLevelComplete?.Invoke();
    }

    public void SetCurrentLevel(int level)
    {
        m_currentLevel = level;
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ReplayLevel()
    {
        LoadScene("GameScene");
    }

    public void NextLevel()
    {
        m_currentLevel++;
        LoadScene("GameScene");
    }

    public void GoToHome()
    {
        LoadScene("HomeScene");
    }

    public void GoToLevelSelect()
    {
        LoadScene("LevelSelectScene");
    }

    private void SaveProgress()
    {
        PlayerPrefs.SetInt("MaxUnlockedLevel", m_maxUnlockedLevel);
        PlayerPrefs.Save();
    }

    private void LoadProgress()
    {
        m_maxUnlockedLevel = PlayerPrefs.GetInt("MaxUnlockedLevel", 1);
    }
}
