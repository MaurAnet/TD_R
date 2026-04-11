using UnityEngine;

public class PoisonTower : DamageTower
{
    [SerializeField] protected float _poisonDuration = 3f;
    [SerializeField] protected float _poisonDamagePerSecond = 2f;

    protected override void Act(){
        Enemy target = GetEnemy();

        if (target == null)
            return;

        FaceTarget(target);

        target.ApplyPoison(_poisonDuration, _poisonDamagePerSecond);
    }

    protected override void ApplyUpgrade(){
        base.ApplyUpgrade();

        _poisonDuration += 0.5f;
        _poisonDamagePerSecond += 1f;
    }

    public override string GetTowerInfoText(){
        return
            base.GetTowerInfoText() + "\n" +
            $"Poison: {_poisonDamagePerSecond}/sec\n" +
            $"Duration: {_poisonDuration}s";
    }
}