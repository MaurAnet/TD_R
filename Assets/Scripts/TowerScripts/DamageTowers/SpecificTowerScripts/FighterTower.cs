using UnityEngine;

public class FighterTower : DamageTower
{
    protected override void Act(){
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies){
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= _range){
                FaceTarget(enemy);
                PlayAttackAnimation();
                enemy.TakeDamage(FinalDamage());
            }
        }
    }
}