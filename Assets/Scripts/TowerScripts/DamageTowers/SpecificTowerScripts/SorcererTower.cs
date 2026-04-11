using UnityEngine;

public class SorcererTower : DamageTower
{
    [SerializeField] private GameObject _aoeProjectilePrefab;
    [SerializeField] private Transform _projectileSpawnPoint;

    protected override void Act(){
        Enemy target = GetEnemy();

        if (target == null)
            return;

        FaceTarget(target);
        PlayAttackAnimation();

        GameObject projectileObject = Instantiate(
            _aoeProjectilePrefab,
            _projectileSpawnPoint.position,
            Quaternion.identity
        );

        AoEProjectile projectile = projectileObject.GetComponent<AoEProjectile>();
        projectile.Setup(target, FinalDamage());
        Debug.Log(FinalDamage());
    }
}