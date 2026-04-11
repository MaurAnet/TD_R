using UnityEngine;

public class MonkTower : DamageTower
{
    [SerializeField] private float _knockbackDistance = 0.5f;

    protected override void Act(){
        Enemy target = GetEnemy();

        if (target == null)
            return;

        FaceTarget(target);
        PlayAttackAnimation();

        target.TakeDamage(FinalDamage());
        target.Knockback(_knockbackDistance);
    }
}