using UnityEngine;

public class RogueTower : PoisonTower{
    protected override void Act(){
        Enemy target = GetEnemy();

        if (target == null)
            return;

        FaceTarget(target);
        PlayAttackAnimation();

        //apply poison
        base.Act();
        target.TakeDamage(FinalDamage());
    }
}