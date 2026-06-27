using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Auto-builds the Level Select scene UI at runtime.
/// </summary>
public class LevelSelectBootstrap : MonoBehaviour
{
    [SerializeField] private int m_totalLevels = 10;
    [SerializeField] private int m_columns = 3;

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }

        SetupCamera();
        BuildUI();
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 4.8f;
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.12f);
        }
    }

    private void BuildUI()
    {
        // Canvas
        GameObject canvasObj = new GameObject("Canvas");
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

        // Title
        CreateText(canvasObj.transform, "TitleText", "SELECT LEVEL", 60,
            new Vector2(0, 700), new Color(1f, 0.85f, 0.2f));

        // Level buttons grid
        CreateLevelGrid(canvasObj.transform);

        // Back Button
        CreateButton(canvasObj.transform, "BackButton", "BACK",
            new Vector2(0, -750), new Vector2(300, 80), new Color(0.5f, 0.5f, 0.5f),
            () => { GameManager.Instance.GoToHome(); });
    }

    private void CreateLevelGrid(Transform parent)
    {
        // Create grid container
        GameObject gridObj = new GameObject("LevelGrid");
        gridObj.transform.SetParent(parent, false);
        RectTransform gridRect = gridObj.AddComponent<RectTransform>();
        gridRect.anchoredPosition = new Vector2(0, 100);
        gridRect.sizeDelta = new Vector2(800, 1000);

        GridLayoutGroup grid = gridObj.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(200, 200);
        grid.spacing = new Vector2(30, 30);
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = m_columns;

        int maxUnlocked = GameManager.Instance.MaxUnlockedLevel;

        for (int i = 1; i <= m_totalLevels; i++)
        {
            bool isUnlocked = i <= maxUnlocked;
            int levelIndex = i;

            Color bgColor = isUnlocked
                ? new Color(0.2f, 0.6f, 0.3f)
                : new Color(0.3f, 0.3f, 0.3f);

            string label = isUnlocked ? i.ToString() : "🔒";

            GameObject btn = CreateLevelButton(gridObj.transform, $"Level_{i}", label, bgColor);
            Button button = btn.GetComponent<Button>();
            button.interactable = isUnlocked;

            if (isUnlocked)
            {
                button.onClick.AddListener(() =>
                {
                    GameManager.Instance.SetCurrentLevel(levelIndex);
                    GameManager.Instance.LoadScene("GameScene");
                });
            }
        }
    }

    private GameObject CreateLevelButton(Transform parent, string name, string label, Color color)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent, false);
        RectTransform rect = buttonObj.AddComponent<RectTransform>();

        Image image = buttonObj.AddComponent<Image>();
        image.color = color;

        Button button = buttonObj.AddComponent<Button>();
        button.targetGraphic = image;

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
        text.fontSize = 48;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;

        return buttonObj;
    }

    private void CreateText(Transform parent, string name, string content, int fontSize,
        Vector2 position, Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(800, 100);

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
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
