using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private float _range = 2.5f;
    [SerializeField] private float _damage = 10;
    [SerializeField] private float _cooldown = 1f;

    private float _cooldownTimer;
    private SpriteRenderer _spriteRenderer;

    void Start(){
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update(){
        _cooldownTimer -= Time.deltaTime;

        if (_cooldownTimer > 0f)
            return;

        Enemy target = GetFirstEnemyInRange();
        
        //
        if (target != null){
            FaceTarget(target);
            target.TakeDamage(_damage);
            _cooldownTimer = _cooldown;
        }
    }

    private Enemy GetFirstEnemyInRange(){
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies){
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= _range)
                return enemy;
        }
        return null;
    }

    private void OnDrawGizmosSelected(){
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _range);
    }

    private void FaceTarget(Enemy target){
        Vector3 direction = target.transform.position - transform.position;
        
        if (direction.x > 0.01f)
            _spriteRenderer.flipX = false;
        else if (direction.x < -0.01f)
            _spriteRenderer.flipX = true;
    }
}