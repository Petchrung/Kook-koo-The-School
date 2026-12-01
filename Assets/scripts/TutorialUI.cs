using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialUI : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject tutorialPanel;

    [Header("Gameplay Scene")]
    [SerializeField] private string gameplaySceneName = "SampleScene";

    // กด BACK กลับหน้า Home
    public void Back()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        Debug.Log("Back to Main Menu");
    }

    // กด START GAME เข้า Gameplay
    public void StartGame()
    {
        Debug.Log("Starting Gameplay");

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }
}