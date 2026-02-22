using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 10f;
    [SerializeField] private float _moveSpeed = 1f;

    private float _currentHealth;

    public float moveSpeed => _moveSpeed;

    private Base _base;


    void Start(){
        _base = FindAnyObjectByType<Base>();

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

    public void ReachEnd(){
        _base.TakeDamage(_currentHealth);
        Destroy(gameObject);
    }

    private void Die(){
        Destroy(gameObject);
    }
}