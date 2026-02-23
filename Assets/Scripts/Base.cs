using UnityEngine;

//Represents the exit the player is defending

public class Base : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 100f;

    private float _currentHealth;

    void Start(){
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damageTaken){
        //Base health won't go into negatives for UI
        if (_currentHealth < damageTaken)
        _currentHealth = 0f;
        else
        _currentHealth -= damageTaken;
        
        Debug.Log("Current HP: " + _currentHealth);
        
        if (_currentHealth <= 0f){
        Die();
        }
    }

    private void Die(){
        Debug.Log("Base died");
        //tbc
    }
}