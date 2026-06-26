using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button continueButton;

    void Start()
    {
        GameSettings.Init();
        if (continueButton != null)
            continueButton.interactable = GameSaveData.Exists;
    }

    public void StartGame()
    {
        GameSaveData.Clear();
        SceneManager.LoadScene("Home");
    }

    public void ContinueGame()
    {
        PlayerPrefs.SetInt("Game_Continue", 1);
        SceneManager.LoadScene("ShotGame");
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
