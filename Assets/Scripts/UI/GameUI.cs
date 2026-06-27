using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("In-Game UI")]
    [SerializeField] private TextMeshProUGUI m_scoreText;
    [SerializeField] private TextMeshProUGUI m_levelText;
    [SerializeField] private TextMeshProUGUI m_enemyCountText;

    [Header("Game Over Panel")]
    [SerializeField] private GameObject m_gameOverPanel;
    [SerializeField] private TextMeshProUGUI m_gameOverScoreText;
    [SerializeField] private Button m_replayButton;
    [SerializeField] private Button m_homeButton;

    [Header("Level Complete Panel")]
    [SerializeField] private GameObject m_levelCompletePanel;
    [SerializeField] private TextMeshProUGUI m_completeScoreText;
    [SerializeField] private Button m_nextLevelButton;
    [SerializeField] private Button m_replayFromCompleteButton;
    [SerializeField] private Button m_homeFromCompleteButton;

    private void Start()
    {
        if (m_gameOverPanel != null) m_gameOverPanel.SetActive(false);
        if (m_levelCompletePanel != null) m_levelCompletePanel.SetActive(false);

        // Subscribe to events
        GameManager.Instance.OnScoreChanged += UpdateScore;
        GameManager.Instance.OnGameOver += ShowGameOver;
        GameManager.Instance.OnLevelComplete += ShowLevelComplete;

        // Setup buttons
        if (m_replayButton != null) m_replayButton.onClick.AddListener(OnReplay);
        if (m_homeButton != null) m_homeButton.onClick.AddListener(OnHome);
        if (m_nextLevelButton != null) m_nextLevelButton.onClick.AddListener(OnNextLevel);
        if (m_replayFromCompleteButton != null) m_replayFromCompleteButton.onClick.AddListener(OnReplay);
        if (m_homeFromCompleteButton != null) m_homeFromCompleteButton.onClick.AddListener(OnHome);

        // Init display
        UpdateLevelText();
        UpdateScore(0);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
            GameManager.Instance.OnGameOver -= ShowGameOver;
            GameManager.Instance.OnLevelComplete -= ShowLevelComplete;
        }
    }

    private void UpdateScore(int score)
    {
        if (m_scoreText != null)
            m_scoreText.text = $"Score: {score}";
        
        if (m_enemyCountText != null)
            m_enemyCountText.text = $"Enemies: {GameManager.Instance.EnemiesSlain}/{GameManager.Instance.TotalEnemies}";
    }

    private void UpdateLevelText()
    {
        if (m_levelText != null)
            m_levelText.text = $"Level {GameManager.Instance.CurrentLevel}";
    }

    private void ShowGameOver()
    {
        if (m_gameOverPanel != null)
        {
            m_gameOverPanel.SetActive(true);
            if (m_gameOverScoreText != null)
                m_gameOverScoreText.text = $"Score: {GameManager.Instance.Score}\nEnemies Slain: {GameManager.Instance.EnemiesSlain}/{GameManager.Instance.TotalEnemies}";
        }
    }

    private void ShowLevelComplete()
    {
        if (m_levelCompletePanel != null)
        {
            m_levelCompletePanel.SetActive(true);
            if (m_completeScoreText != null)
                m_completeScoreText.text = $"All Enemies Slain!\nScore: {GameManager.Instance.Score}";
        }
    }

    private void OnReplay()
    {
        GameManager.Instance.ReplayLevel();
    }

    private void OnNextLevel()
    {
        GameManager.Instance.NextLevel();
    }

    private void OnHome()
    {
        GameManager.Instance.GoToHome();
    }
}
