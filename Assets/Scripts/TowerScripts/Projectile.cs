using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed = 12f;

    protected Enemy _target;
    protected float _damage;

    public void Setup(Enemy newTarget, float newDamage){
        _target = newTarget;
        _damage = newDamage;
    }

    private void Update(){
        //incase enemy dies before projectile hit
        if (_target == null){
            Destroy(gameObject);
            return;
        }

        Vector2 currentPosition = transform.position;
        Vector2 targetPosition = _target.targetPoint.position;

        transform.position = Vector2.MoveTowards(
            currentPosition,
            targetPosition,
            _speed * Time.deltaTime
        );

        //to check if we reached the target
        float distanceToTarget = Vector2.Distance(transform.position, targetPosition);

        if (distanceToTarget <= 0.05f){
            HitTarget();
        }
    }

    protected virtual void HitTarget(){
        if (_target != null){
            _target.TakeDamage(_damage);
        }

        Destroy(gameObject);
    }
}