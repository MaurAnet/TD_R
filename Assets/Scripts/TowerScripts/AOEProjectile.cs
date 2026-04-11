using UnityEngine;

public class AoEProjectile : Projectile
{
    [SerializeField] private float _explosionRange = 1.5f;

    protected override void HitTarget(){
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies){
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= _explosionRange){
                enemy.TakeDamage(_damage);
            }
        }

        Destroy(gameObject);
    }
}