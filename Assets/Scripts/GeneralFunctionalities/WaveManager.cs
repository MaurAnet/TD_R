using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [System.Serializable]
        public class EnemyGroup{
            public GameObject enemyPrefab;
            public int enemyCount;
            public float spawnInterval;
    }

    [System.Serializable]
        public class Wave{
            public EnemyGroup[] enemyGroups;
            public float timeBeforeNextWave;
    }

    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private Wave[] _waves;

    private int _enemiesLeft;
    private int _currentWaveIndex;

    public int currentWave => _currentWaveIndex;

    private void Awake(){
        Instance = this;
    }

    public void StartWaves(){
        StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves(){
        while (_currentWaveIndex < _waves.Length){
            if (GameManager.Instance.IsGameOver)
                yield break;

            UI.Instance.UpdateWave(_currentWaveIndex + 1, _waves.Length);

            Wave wave = _waves[_currentWaveIndex];

            Coroutine timerCoroutine = StartCoroutine(WaveTimer(wave.timeBeforeNextWave));

            foreach (EnemyGroup group in wave.enemyGroups){
                if (GameManager.Instance.IsGameOver)
                    yield break;

                _enemiesLeft += group.enemyCount;
                UI.Instance.UpdateEnemiesLeft(_enemiesLeft);

                StartCoroutine(
                    _enemySpawner.SpawnWave(
                        group.enemyPrefab,
                        group.enemyCount,
                        group.spawnInterval
                    )
                );
            }

            yield return StartCoroutine(WaitForWaveToEnd(wave.timeBeforeNextWave));

            if (timerCoroutine != null)
                StopCoroutine(timerCoroutine);

            UI.Instance.UpdateWaveTimer(0f);

            _currentWaveIndex++;
        }

        GameManager.Instance.Win();
    }

    public void EnemyFinished(){
    _enemiesLeft--;

    if (_enemiesLeft < 0)
        _enemiesLeft = 0;

    UI.Instance.UpdateEnemiesLeft(_enemiesLeft);
    }

    private IEnumerator WaveTimer(float duration){
        float timer = duration;

        while (timer > 0f){
            UI.Instance.UpdateWaveTimer(timer);

            timer -= Time.deltaTime;
            yield return null;
        }

        UI.Instance.UpdateWaveTimer(0f);
    }
    private IEnumerator WaitForWaveToEnd(float duration){
        float timer = duration;

        while (timer > 0f && _enemiesLeft > 0){
            timer -= Time.deltaTime;
            yield return null;
        }
    }
}