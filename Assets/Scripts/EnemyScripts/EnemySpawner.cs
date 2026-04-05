using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _pathParent;

    public IEnumerator SpawnWave(GameObject enemyPrefab, int enemyCount, float spawnInterval){
        for (int i = 0; i < enemyCount; i++){
            if (GameManager.Instance.IsGameOver)
                yield break;

            SpawnEnemy(enemyPrefab);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnEnemy(GameObject enemyPrefab){
        GameObject enemyObject = Instantiate(enemyPrefab, _spawnPoint.position, Quaternion.identity);

        EnemyMovement enemyMovement = enemyObject.GetComponent<EnemyMovement>();

        if (enemyMovement != null){
            enemyMovement.pathParent = _pathParent;
        }

        else{
            Debug.LogWarning("No EnemyMovement on Enemy");
        }
    }
}