using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _pausePanel;

    private bool _isPaused;

    void Start(){
        _pausePanel.SetActive(false);
    }

    public void OpenPauseMenu(){
        _pausePanel.SetActive(true);
        Time.timeScale = 0f;
        _isPaused = true;
    }

    public void ResumeGame(){
        _pausePanel.SetActive(false);
        Time.timeScale = 1f;
        _isPaused = false;
    }

    public void QuitGame(){
        Time.timeScale = 1f;
        Application.Quit();
    }

    void Update(){
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_isPaused)
                ResumeGame();
            else
                OpenPauseMenu();
        }
    }
}