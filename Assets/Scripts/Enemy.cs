using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 10f;
    [SerializeField] private float _moveSpeed = 1f;

    private float _currentHealth;

    public float moveSpeed => _moveSpeed;

    void Start(){
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float amount){
        //ensures that _currentHealth does not go into negatives (for future purpose)
        if (_currentHealth < amount)
            _currentHealth = 0f;
        else
            _currentHealth -= amount;
        if (_currentHealth <= 0f){
            Die();
        }
    }

    //needs to connect w base dmg
    public void ReachEnd(){
        //call baseDmg (-= _currentHealth)
        Destroy(gameObject);
    }

    private void Die(){
        Destroy(gameObject);
    }
}