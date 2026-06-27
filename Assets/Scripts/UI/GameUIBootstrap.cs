using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Auto-builds in-game UI (score, level, panels) at runtime.
/// Attach to GameScene alongside GameSceneSetup.
/// </summary>
public class GameUIBootstrap : MonoBehaviour
{
    private TextMeshProUGUI m_scoreText;
    private TextMeshProUGUI m_levelText;
    private TextMeshProUGUI m_enemyText;
    private GameObject m_gameOverPanel;
    private GameObject m_levelCompletePanel;

    private void Start()
    {
        BuildUI();

        // Subscribe to GameManager events
        GameManager.Instance.OnScoreChanged += UpdateScore;
        GameManager.Instance.OnGameOver += ShowGameOver;
        GameManager.Instance.OnLevelComplete += ShowLevelComplete;

        UpdateLevelInfo();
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

    private void BuildUI()
    {
        // Canvas
        GameObject canvasObj = new GameObject("GameCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // EventSystem
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        // HUD - Top area
        m_scoreText = CreateText(canvasObj.transform, "ScoreText", "Score: 0", 40,
            new Vector2(0, 880), Color.white);
        m_levelText = CreateText(canvasObj.transform, "LevelText", "Level 1", 32,
            new Vector2(-350, 880), new Color(0.8f, 0.8f, 0.3f));
        m_enemyText = CreateText(canvasObj.transform, "EnemyText", "Enemies: 0/0", 32,
            new Vector2(350, 880), new Color(0.9f, 0.4f, 0.4f));

        // Instruction text at bottom
        CreateText(canvasObj.transform, "InstructionText", "Drag to aim, release to launch!", 28,
            new Vector2(0, -850), new Color(0.7f, 0.7f, 0.7f, 0.8f));

        // Game Over Panel
        m_gameOverPanel = CreatePanel(canvasObj.transform, "GameOverPanel",
            "GAME OVER", new Color(0.8f, 0.2f, 0.2f),
            new ButtonInfo[] {
                new ButtonInfo("Replay", new Color(0.2f, 0.6f, 0.3f), () => GameManager.Instance.ReplayLevel()),
                new ButtonInfo("Home", new Color(0.4f, 0.4f, 0.4f), () => GameManager.Instance.GoToHome())
            });

        // Level Complete Panel
        m_levelCompletePanel = CreatePanel(canvasObj.transform, "LevelCompletePanel",
            "LEVEL COMPLETE!", new Color(0.2f, 0.8f, 0.3f),
            new ButtonInfo[] {
                new ButtonInfo("Next Level", new Color(0.2f, 0.5f, 0.8f), () => GameManager.Instance.NextLevel()),
                new ButtonInfo("Replay", new Color(0.2f, 0.6f, 0.3f), () => GameManager.Instance.ReplayLevel()),
                new ButtonInfo("Home", new Color(0.4f, 0.4f, 0.4f), () => GameManager.Instance.GoToHome())
            });

        m_gameOverPanel.SetActive(false);
        m_levelCompletePanel.SetActive(false);
    }

    private void UpdateScore(int score)
    {
        if (m_scoreText != null)
            m_scoreText.text = $"Score: {score}";
        if (m_enemyText != null)
            m_enemyText.text = $"Enemies: {GameManager.Instance.EnemiesSlain}/{GameManager.Instance.TotalEnemies}";
    }

    private void UpdateLevelInfo()
    {
        if (m_levelText != null)
            m_levelText.text = $"Level {GameManager.Instance.CurrentLevel}";
        if (m_enemyText != null)
            m_enemyText.text = $"Enemies: 0/{GameManager.Instance.TotalEnemies}";
    }

    private void ShowGameOver()
    {
        if (m_gameOverPanel != null)
            m_gameOverPanel.SetActive(true);
    }

    private void ShowLevelComplete()
    {
        if (m_levelCompletePanel != null)
            m_levelCompletePanel.SetActive(true);
    }

    private struct ButtonInfo
    {
        public string label;
        public Color color;
        public UnityEngine.Events.UnityAction action;

        public ButtonInfo(string label, Color color, UnityEngine.Events.UnityAction action)
        {
            this.label = label;
            this.color = color;
            this.action = action;
        }
    }

    private GameObject CreatePanel(Transform parent, string name, string title, Color titleColor, ButtonInfo[] buttons)
    {
        // Panel background
        GameObject panelObj = new GameObject(name);
        panelObj.transform.SetParent(parent, false);
        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image bgImage = panelObj.AddComponent<Image>();
        bgImage.color = new Color(0, 0, 0, 0.85f);

        // Title
        CreateText(panelObj.transform, "Title", title, 64,
            new Vector2(0, 200), titleColor);

        // Score info
        CreateText(panelObj.transform, "ScoreInfo",
            $"Score: {GameManager.Instance.Score}", 36,
            new Vector2(0, 80), Color.white);

        // Buttons
        float startY = -50f;
        float spacing = 130f;
        for (int i = 0; i < buttons.Length; i++)
        {
            var info = buttons[i];
            CreateButton(panelObj.transform, $"{name}_{info.label}Button", info.label,
                new Vector2(0, startY - i * spacing), new Vector2(350, 90), info.color, info.action);
        }

        return panelObj;
    }

    private TextMeshProUGUI CreateText(Transform parent, string name, string content, int fontSize,
        Vector2 position, Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(600, 80);

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;

        return text;
    }

    private Button CreateButton(Transform parent, string name, string label,
        Vector2 position, Vector2 size, Color bgColor, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent, false);
        RectTransform rect = buttonObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = buttonObj.AddComponent<Image>();
        image.color = bgColor;

        Button button = buttonObj.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        // Label
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(buttonObj.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI text = labelObj.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.fontSize = 32;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;

        return button;
    }
}
