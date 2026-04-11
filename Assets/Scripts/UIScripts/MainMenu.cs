using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    public void Play(){
        SceneManager.LoadScene("Level_Forest");
    }

    public void Exit(){
        Application.Quit();
    }

    public void OpenSettings(){
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void BackToMenu(){
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
}