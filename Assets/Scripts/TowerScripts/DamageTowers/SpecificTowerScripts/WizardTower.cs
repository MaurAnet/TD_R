using UnityEngine;

public class WizardTower : DamageTower
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _projectileSpawnPoint;

    protected override void Act()
    {
        Enemy _target = GetEnemy();

        if (_target == null)
            return;

        FaceTarget(_target);
        PlayAttackAnimation();

        GameObject _projectileObject = Instantiate(_projectilePrefab, _projectileSpawnPoint.position, Quaternion.identity);

        Projectile _projectile = _projectileObject.GetComponent<Projectile>();
        _projectile.Setup(_target, FinalDamage());
    }
}