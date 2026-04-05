using UnityEngine;

public enum TargetingMode{
    Closest,
    FirstInPath,
    LastInPath,
    Strongest
}

public class DamageTower : Tower
{
    [SerializeField] protected float _damage = 50f;
    [SerializeField] protected float _damageUpgradePercent = 15f;

    [SerializeField] protected TargetingMode _targetingMode = TargetingMode.FirstInPath;

    protected SpriteRenderer _spriteRenderer;

    protected virtual void Start(){
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected Enemy GetEnemy(){
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        Enemy bestTarget = null;

        foreach (Enemy enemy in enemies){
            float distanceToEnemy = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distanceToEnemy > _range)
                continue;

            if (bestTarget == null){
                bestTarget = enemy;
                continue;
            }

            if (IsBetterTarget(enemy, bestTarget)){
                bestTarget = enemy;
            }
        }
        return bestTarget;
    }

    private bool IsBetterTarget(Enemy Enemy, Enemy currentBestEnemy)
    {
        switch (_targetingMode)
        {
            case TargetingMode.FirstInPath:
                return Enemy.pathProgress > currentBestEnemy.pathProgress;

            case TargetingMode.LastInPath:
                return Enemy.pathProgress < currentBestEnemy.pathProgress;

            case TargetingMode.Strongest:
                return Enemy.currentHealth > currentBestEnemy.currentHealth;

            case TargetingMode.Closest:
                return IsCloser(Enemy, currentBestEnemy);

            default:
                return false;
        }
    }

    private bool IsCloser(Enemy Enemy, Enemy currentBestEnemy)
    {
        float newDistance = Vector2.Distance(transform.position, Enemy.transform.position);
        float currentBestDistance = Vector2.Distance(transform.position, currentBestEnemy.transform.position);

        return newDistance < currentBestDistance;
    }

    protected void FaceTarget(Enemy target){
        Vector3 direction = target.transform.position - transform.position;
        
        if (direction.x > 0.01f)
            _spriteRenderer.flipX = false;
        else if (direction.x < -0.01f)
            _spriteRenderer.flipX = true;
    }

    protected override void ApplyUpgrade(){
        base.ApplyUpgrade();

        _damage *= 1f + (_damageUpgradePercent / 100f);
    }
    
}