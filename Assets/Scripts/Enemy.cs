using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 10f;
    [SerializeField] public float moveSpeed = 1f;

    private float _currentHealth;

    void Start(){
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float amount){
        _currentHealth -= amount;

        if (_currentHealth <= 0f){
            Die();
        }
    }

    private void Die(){
        Destroy(gameObject);
    }
}