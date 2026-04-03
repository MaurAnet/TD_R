using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;

    private Enemy target;
    private float damage;

    public void Setup(Enemy newTarget, float newDamage){
        target = newTarget;
        damage = newDamage;
    }

    private void Update(){
        // incase enemy dies before projectile hit
        if (target == null){
            Destroy(gameObject);
            return;
        }

        Vector2 _currentPosition = transform.position;
        Vector2 _targetPosition = target.targetPoint.position;

        // Move toward target
        transform.position = Vector2.MoveTowards(_currentPosition, _targetPosition, speed * Time.deltaTime);

        // Check if we reached the target
        float distanceToTarget = Vector2.Distance(transform.position, _targetPosition);

        if (distanceToTarget <= 0.05f){
            HitTarget();
        }
    }

    private void HitTarget(){
        if (target != null)
        {
            target.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}