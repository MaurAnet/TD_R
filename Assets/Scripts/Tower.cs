using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] protected float _range = 2.5f;
    [SerializeField] protected float _cooldown = 1f;

    protected float _cooldownTimer;

    protected virtual void Update(){
        _cooldownTimer -= Time.deltaTime;

        if (_cooldownTimer > 0f)
            return;

        Act();

        _cooldownTimer = _cooldown;
    }

    /*
    private Enemy GetEnemyInRange(){
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies){
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= _range)
                return enemy;
        }
        return null;
    }
    */
    protected virtual void Act()
    {
        // overriden by children of tower
    }

    private void OnDrawGizmosSelected(){
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _range);
    }

    /*
    private void FaceTarget(Enemy target){
        Vector3 direction = target.transform.position - transform.position;
        
        if (direction.x > 0.01f)
            _spriteRenderer.flipX = false;
        else if (direction.x < -0.01f)
            _spriteRenderer.flipX = true;
    }
    */
}