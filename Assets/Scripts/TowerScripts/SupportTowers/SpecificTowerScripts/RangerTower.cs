using UnityEngine;

//ranger is technically a hybrid tower

public class RangerTower : DamageTower
{
    [SerializeField] private float _rangeBuffPercent = 15f;

    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _projectileSpawnPoint;

    protected override void Act(){
        BuffNearbyTowers();

        Enemy target = GetEnemy();

        if (target == null)
            return;

        FaceTarget(target);
        PlayAttackAnimation();

        GameObject projectileObject = Instantiate(
            _projectilePrefab,
            _projectileSpawnPoint.position,
            Quaternion.identity
        );

        Projectile projectile = projectileObject.GetComponent<Projectile>();
        projectile.Setup(target, FinalDamage());
    }

    private void BuffNearbyTowers(){
        Tower[] towers = FindObjectsByType<Tower>(FindObjectsSortMode.None);

        foreach (Tower tower in towers){
            if (tower == this)
                continue;

            float distance = Vector2.Distance(transform.position, tower.transform.position);

            if (distance <= _range){
                tower.ApplyRangeBuff(_rangeBuffPercent);
            }
        }
    }
}