using UnityEngine;

public class DruidTower : DamageTower
{
    [SerializeField] private float _rootDuration = 2f;

    private Enemy _currentRootTarget;

    protected override void Act(){
        //prevents from rooting multiple enemies at once
        if (_currentRootTarget != null)
            return;

        Enemy target = GetEnemy();

        if (target == null)
            return;

        FaceTarget(target);
        PlayAttackAnimation();

        _currentRootTarget = target;

        target.ApplyRoot(_rootDuration);
        StartCoroutine(ClearTargetAfterRoot(_rootDuration));
    }

    private System.Collections.IEnumerator ClearTargetAfterRoot(float duration){
        yield return new WaitForSeconds(duration);

        _currentRootTarget = null;
    }
}