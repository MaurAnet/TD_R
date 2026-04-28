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
    [SerializeField] protected float _rangeUpgradePercent = 5f;
    [SerializeField] protected float _upgradeCostMultiplier = 1.25f;

    [SerializeField] private string _description;

    public string Description => _description;

    private TowerIconButton _iconButton;

    protected float _cooldownTimer;

    public int level => _level;
    public int upgradeCost => _upgradeCost;
    public bool IsMaxLevel => _level >= _maxLevel;
    public int buyCost => _buyCost;

    //range buffs
    protected float _rangeBuffMultiplier = 1f;
    public float range => _range * _rangeBuffMultiplier;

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

    protected virtual void ApplyUpgrade(){
        _range *= 1f + (_rangeUpgradePercent / 100f);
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

    public void ApplyRangeBuff(float percent){
        _rangeBuffMultiplier = 1f + (percent / 100f);
    }

    public void ClearRangeBuff(){
        _rangeBuffMultiplier = 1f;
    }

    public void SetIconButton(TowerIconButton iconButton){
        _iconButton = iconButton;
    }

    private void OnMouseOver(){
        if (Input.GetKeyDown(KeyCode.U)){
        Upgrade();
        TowerUIManager.Instance.ShowTowerHoverUI(this);
        }

        if (Input.GetKeyDown(KeyCode.V)){
            Sell();
        }
        if (Input.GetKeyDown(KeyCode.T)){
            if (this is DamageTower damageTower){
                damageTower.CycleTargetingMode();
                TowerUIManager.Instance.ShowTowerHoverUI(this);
            }
        }
    }

    private void Sell(){
        Coins.Instance.AddCoins(_buyCost / 2);

        if (_iconButton != null)
            _iconButton.ShowIcon();

        Destroy(gameObject);
    }

    private void OnMouseEnter(){
        TowerUIManager.Instance.ShowTowerHoverUI(this);
    }

    private void OnMouseExit(){
        TowerUIManager.Instance.HideTowerHoverUI();
    }

    public virtual string GetTowerInfoText(){
        string cleanName = gameObject.name.Replace("(Clone)", "");

        return
            $"{cleanName}\n" +
            $"{_description}\n\n" +
            $"Level: {_level}/{_maxLevel}\n" +
            $"Range: {range:0.0}\n" +
            $"Upgrade: {_upgradeCost} coins\n" +
            $"Sell: {_buyCost / 2} coins";
    }

    private void OnDrawGizmosSelected(){
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}