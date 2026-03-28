using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 10f;
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private int _coinReward = 50;

    private float _currentHealth;

    public float moveSpeed => _moveSpeed;

    void Start(){
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damageTaken){
        //ensures that _currentHealth does not go into negatives for UI
        if (_currentHealth < damageTaken)
            _currentHealth = 0f;
        else
            _currentHealth -= damageTaken;
        if (_currentHealth <= 0f){
            Die();
        }
    }

    //deal dmg to base, die
    public void ReachEnd(){
        Base.Instance.TakeDamage(_currentHealth);
        Destroy(gameObject);
    }

    //add coins, die
    private void Die(){
        Coins.Instance.AddCoins(_coinReward);
        Destroy(gameObject);
    }
}