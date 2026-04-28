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
    protected float _damageBuffMultiplier = 1f;

    [SerializeField] protected TargetingMode _targetingMode = TargetingMode.FirstInPath;
    protected Animator _animator;

    protected SpriteRenderer _spriteRenderer;
    

    protected virtual void Start(){

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    protected Enemy GetEnemy(){
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        Enemy bestTarget = null;

        foreach (Enemy enemy in enemies){
            float distanceToEnemy = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distanceToEnemy > range)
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

    private bool IsBetterTarget(Enemy enemy, Enemy currentBestEnemy){
        switch (_targetingMode){
            case TargetingMode.FirstInPath:
                return enemy.pathProgress > currentBestEnemy.pathProgress;

            case TargetingMode.LastInPath:
                return enemy.pathProgress < currentBestEnemy.pathProgress;

            case TargetingMode.Strongest:
                return enemy.currentHealth > currentBestEnemy.currentHealth;

            case TargetingMode.Closest:
                return IsCloser(enemy, currentBestEnemy);

            default:
                return false;
        }
    }

    private bool IsCloser(Enemy Enemy, Enemy currentBestEnemy){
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

    public void ApplyDamageBuff(float percent){
        _damageBuffMultiplier = 1f + (percent / 100f);
    }

    public void ClearDamageBuff(){
        _damageBuffMultiplier = 1f;
    }

    protected float FinalDamage(){
        return _damage * _damageBuffMultiplier;
    }

    protected override void ApplyUpgrade(){
        base.ApplyUpgrade();

        _damage *= 1f + (_damageUpgradePercent / 100f);
    }

    public void CycleTargetingMode(){
        int next = ((int)_targetingMode + 1) % System.Enum.GetValues(typeof(TargetingMode)).Length;
        _targetingMode = (TargetingMode)next;
    }

    public override string GetTowerInfoText(){
        return
            base.GetTowerInfoText() + "\n" +
            $"Damage: {FinalDamage():0}\n" +
            $"Target: {_targetingMode}";
    }

    protected void PlayAttackAnimation(){
        if (_animator != null)
            _animator.SetTrigger("Attack");
    } 
}