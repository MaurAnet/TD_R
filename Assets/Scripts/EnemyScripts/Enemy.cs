using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 10f;
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private int _coinReward = 50;
    [SerializeField] private Slider _healthBar;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Transform _targetPoint;

    private float _pathProgress;
    private float _currentHealth;

    public float moveSpeed => _moveSpeed;
    public float currentHealth => _currentHealth;
    public Transform targetPoint => _targetPoint;
    public float pathProgress => _pathProgress;

    void Start(){
        _currentHealth = _maxHealth;

        //setting up values for the health bar UI
        _healthBar.maxValue = _maxHealth;
        _healthBar.value = _currentHealth;
        _healthBar.gameObject.SetActive(false);
    }


    //UI
    //Hover UI
    void OnMouseEnter(){
        _healthBar.gameObject.SetActive(true);
    }

    void OnMouseExit(){
        _healthBar.gameObject.SetActive(false);
    }

    private void HealthBarUpdate(){
        _healthBar.value = _currentHealth;
        _healthText.text = ((int)_currentHealth) + " / " + _maxHealth;
    }


    //Tower functions
    //dealing damage + calling UI update
    public void TakeDamage(float damageTaken){
        //ensures that _currentHealth does not go into negatives for UI
        if (_currentHealth < damageTaken)
            _currentHealth = 0f;
        else
            _currentHealth -= damageTaken;

        HealthBarUpdate();
        if (_currentHealth <= 0f){
            Die();
        }
    }
    //tracking for tower targeting - first/last enemy on path
    public void AddProgress(float amount){
        _pathProgress += amount;
    }


    //Enemy Death
    //deal dmg to base, die - only when enemy reaches the exit
    public void ReachEnd(){
        Base.Instance.TakeDamage(_currentHealth);
        Destroy(gameObject);
    }

    //add coins, die - only when enemy is defeated
    private void Die(){
        Coins.Instance.AddCoins(_coinReward);
        Destroy(gameObject);
    }
}