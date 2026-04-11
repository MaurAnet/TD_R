using UnityEngine;

public class ClericTower : Tower
{
    [SerializeField] private float _damageBuffPercent = 20f;

    protected override void Act(){
        DamageTower[] towers = FindObjectsByType<DamageTower>(FindObjectsSortMode.None);

        foreach (DamageTower tower in towers){
            if (tower == this)
                continue;

            float distance = Vector2.Distance(transform.position, tower.transform.position);

            if (distance <= range)
                tower.ApplyDamageBuff(_damageBuffPercent);
            else
                tower.ClearDamageBuff();
        }
    }
}