using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject _gameOverScreen;
    [SerializeField] private GameObject _winScreen;
    [SerializeField] private Curtains _curtains;

    public bool IsGameOver { get; private set; }

    private void Awake(){
        Instance = this;
        Screen.SetResolution(880, 496, false);

        //to be able to find curtains on its own, incase it breaks AGAIN
        if (_curtains == null){
            _curtains = FindFirstObjectByType<Curtains>();
        }
    }

    private void Start(){
        _gameOverScreen.SetActive(false);
        _winScreen.SetActive(false);
    }

    public void GameOver(){
        if (IsGameOver)
            return;

        IsGameOver = true;

        StartCoroutine(GameOverSequence());
    }

    //close curtains + show game over screen
    private IEnumerator GameOverSequence(){
        Time.timeScale = 0f;

        //Enemies get destroyed when game over initiates
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies){
            Destroy(enemy.gameObject);
        }

        yield return StartCoroutine(_curtains.CloseCurtains());

        _gameOverScreen.SetActive(true);
    }

    public void Win(){
        if (IsGameOver)
            return;

        IsGameOver = true;

        StartCoroutine(WinSequence());
    }

    private IEnumerator WinSequence(){
        Time.timeScale = 0f;

        yield return StartCoroutine(_curtains.CloseCurtains());

        _winScreen.SetActive(true);
    }


    //Scene loading
    public void Retry(){
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void MainMenu(){
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}