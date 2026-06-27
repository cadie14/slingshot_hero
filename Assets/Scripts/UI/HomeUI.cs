using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HomeUI : MonoBehaviour
{
    [SerializeField] private Button m_startButton;
    [SerializeField] private Button m_levelSelectButton;
    [SerializeField] private Button m_quitButton;
    [SerializeField] private TextMeshProUGUI m_titleText;

    private void Start()
    {
        if (m_startButton != null)
            m_startButton.onClick.AddListener(OnStartGame);
        if (m_levelSelectButton != null)
            m_levelSelectButton.onClick.AddListener(OnLevelSelect);
        if (m_quitButton != null)
            m_quitButton.onClick.AddListener(OnQuit);

        // Ensure GameManager exists
        if (GameManager.Instance == null)
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }
    }

    private void OnStartGame()
    {
        GameManager.Instance.SetCurrentLevel(1);
        GameManager.Instance.LoadScene("GameScene");
    }

    private void OnLevelSelect()
    {
        GameManager.Instance.GoToLevelSelect();
    }

    private void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
