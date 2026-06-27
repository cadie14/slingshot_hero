using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Auto-builds the Home scene UI at runtime when no UI Canvas exists.
/// Attach this to an empty GameObject in HomeScene.
/// </summary>
public class HomeSceneBootstrap : MonoBehaviour
{
    private void Start()
    {
        // Ensure GameManager exists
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
        // Create Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
        canvasObj.GetComponent<CanvasScaler>().matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // EventSystem
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        // Title
        CreateText(canvasObj.transform, "TitleText", "Pinball Hero", 80,
            new Vector2(0, 300), new Color(1f, 0.85f, 0.2f));

        // Subtitle
        CreateText(canvasObj.transform, "SubtitleText", "Slay the Enemies!", 36,
            new Vector2(0, 200), Color.white);

        // Start Button
        CreateButton(canvasObj.transform, "StartButton", "START GAME",
            new Vector2(0, -50), new Vector2(400, 100), new Color(0.2f, 0.7f, 0.3f),
            () => {
                GameManager.Instance.SetCurrentLevel(1);
                GameManager.Instance.LoadScene("GameScene");
            });

        // Level Select Button
        CreateButton(canvasObj.transform, "LevelSelectButton", "SELECT LEVEL",
            new Vector2(0, -200), new Vector2(400, 100), new Color(0.2f, 0.5f, 0.8f),
            () => { GameManager.Instance.GoToLevelSelect(); });

        // Quit Button
        CreateButton(canvasObj.transform, "QuitButton", "QUIT",
            new Vector2(0, -350), new Vector2(400, 100), new Color(0.6f, 0.2f, 0.2f),
            () => {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });
    }

    private TextMeshProUGUI CreateText(Transform parent, string name, string content, int fontSize,
        Vector2 position, Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(800, 120);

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

        // Button label
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(buttonObj.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI text = labelObj.AddComponent<TextMeshProUGUI>();
        text.text = label;
        text.fontSize = 36;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;

        return button;
    }
}
