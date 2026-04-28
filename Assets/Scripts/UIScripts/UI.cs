using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    public static UI Instance { get; private set; }

    [SerializeField] private TMP_Text _coinsText;
    [SerializeField] private TMP_Text _baseHealthText;
    [SerializeField] private TMP_Text _waveText;
    [SerializeField] private TMP_Text _enemiesLeftText;
    [SerializeField] private TMP_Text _waveTimerText;

    private void Awake(){
        Instance = this;
    }

    public void UpdateCoins(int coins){
        _coinsText.text = coins.ToString();
    }

    public void UpdateBaseHealth(float currentHealth, float maxHealth){
        _baseHealthText.text = currentHealth.ToString() + "/" + maxHealth.ToString();
    }

    public void UpdateWave(int currentWave, int maxWaves){
        _waveText.text = currentWave.ToString() + "/" + maxWaves.ToString();
    }

    public void UpdateEnemiesLeft(int enemiesLeft){
        _enemiesLeftText.text = enemiesLeft.ToString();
    }
    public void UpdateWaveTimer(float timeLeft){
        _waveTimerText.text = timeLeft.ToString("F1") + "s";
    }
}