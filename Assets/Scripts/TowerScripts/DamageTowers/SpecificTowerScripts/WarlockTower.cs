using UnityEngine;

public class WarlockTower : PoisonTower
{
    protected override void Act(){
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies){
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance <= _range){
                PlayAttackAnimation();
                enemy.ApplyPoison(_poisonDuration, _poisonDamagePerSecond);
            }
        }
    }
}