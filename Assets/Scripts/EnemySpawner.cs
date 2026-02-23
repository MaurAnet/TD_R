using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _pathParent;
    [SerializeField] private float _spawnInterval = 2f;
    [SerializeField] private int _enemiesToSpawn = 10;

    private float _timer;
    private int _spawnedCount;

    void Update(){
        if (_spawnedCount >= _enemiesToSpawn)
            return;

        _timer -= Time.deltaTime;

        if (_timer <= 0f){
            SpawnEnemy();
            _timer = _spawnInterval;
        }
    }

    private void SpawnEnemy(){
        GameObject enemyObject = Instantiate(_enemyPrefab, _spawnPoint.position, Quaternion.identity);

        EnemyMovement enemyMovement = enemyObject.GetComponent<EnemyMovement>();

        if (enemyMovement != null){
            enemyMovement.pathParent = _pathParent;
        }
        else{
            Debug.LogWarning("No EnemyMovement on Enemy");
        }

        _spawnedCount++;
    }
}