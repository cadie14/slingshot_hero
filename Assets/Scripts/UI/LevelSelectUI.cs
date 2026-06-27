using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSelectUI : MonoBehaviour
{
    [SerializeField] private Transform m_levelButtonContainer;
    [SerializeField] private GameObject m_levelButtonPrefab;
    [SerializeField] private Button m_backButton;
    [SerializeField] private int m_totalLevels = 10;

    private void Start()
    {
        if (m_backButton != null)
            m_backButton.onClick.AddListener(OnBack);

        GenerateLevelButtons();
    }

    private void GenerateLevelButtons()
    {
        if (m_levelButtonContainer == null || m_levelButtonPrefab == null) return;

        int maxUnlocked = GameManager.Instance.MaxUnlockedLevel;

        for (int i = 1; i <= m_totalLevels; i++)
        {
            GameObject buttonObj = Instantiate(m_levelButtonPrefab, m_levelButtonContainer);
            Button button = buttonObj.GetComponent<Button>();
            TextMeshProUGUI text = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

            if (text != null)
                text.text = i.ToString();

            bool isUnlocked = i <= maxUnlocked;
            if (button != null)
            {
                button.interactable = isUnlocked;
                int levelIndex = i; // Capture for closure
                button.onClick.AddListener(() => OnLevelSelected(levelIndex));
            }

            // Visual feedback for locked levels
            if (!isUnlocked)
            {
                var colors = button.colors;
                colors.normalColor = new Color(0.3f, 0.3f, 0.3f, 1f);
                button.colors = colors;
            }
        }
    }

    private void OnLevelSelected(int level)
    {
        GameManager.Instance.SetCurrentLevel(level);
        GameManager.Instance.LoadScene("GameScene");
    }

    private void OnBack()
    {
        GameManager.Instance.GoToHome();
    }
}
