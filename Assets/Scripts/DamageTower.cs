using UnityEngine;

public class DamageTower : Tower
{
    [SerializeField] protected float _damage = 50f;

    protected SpriteRenderer _spriteRenderer;

    protected virtual void Start(){
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected Enemy GetEnemy(){
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies){
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= _range)
                return enemy;
        }
        return null;
    }

    protected void FaceTarget(Enemy target){
        Vector3 direction = target.transform.position - transform.position;
        
        if (direction.x > 0.01f)
            _spriteRenderer.flipX = false;
        else if (direction.x < -0.01f)
            _spriteRenderer.flipX = true;
    }
    
}