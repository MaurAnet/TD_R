using UnityEngine;

public class Tower : MonoBehaviour
{
    //general values
    [SerializeField] protected float _range = 2.5f;
    [SerializeField] protected float _cooldown = 1f;
    [SerializeField] protected int _buyCost = 100;
    //upgrade values
    [SerializeField] protected int _level = 1;
    [SerializeField] protected int _maxLevel = 5;
    [SerializeField] protected int _upgradeCost = 100;
    [SerializeField] protected float _rangeUpgradePercent = 10f;
    [SerializeField] protected float _upgradeCostMultiplier = 1.25f;

    protected float _cooldownTimer;

    public int Level => _level;
    public int UpgradeCost => _upgradeCost;
    public bool IsMaxLevel => _level >= _maxLevel;
    public int buyCost => _buyCost;

    protected virtual void Update(){
        _cooldownTimer -= Time.deltaTime;

        if (_cooldownTimer > 0f)
            return;

        Act();

        _cooldownTimer = _cooldown;
    }

    protected virtual void Act()
    {
        // overriden by children of tower
    }

    private void OnDrawGizmosSelected(){
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _range);
    }

    public virtual bool Upgrade(){
        if (IsMaxLevel)
            return false;

        if (!Coins.Instance.SpendCoins(_upgradeCost))
            return false;

        _level++;

        ApplyUpgrade();

        _upgradeCost = Mathf.RoundToInt(_upgradeCost * _upgradeCostMultiplier);

        return true;
    }

    protected virtual void ApplyUpgrade(){
        _range *= 1f + (_rangeUpgradePercent / 100f);
    }
}