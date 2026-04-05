using UnityEngine;

//Represents the exit the player is defending
public class Base : MonoBehaviour
{
    public static Base Instance { get; private set; }

    [SerializeField] private float _maxHealth = 1000f;

    private float _currentHealth;

    public float currentHealth => _currentHealth;
    public float maxHealth => _maxHealth;

    void Awake(){
        Instance = this;
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damageTaken){
        //Base health won't go into negatives for UI
        if (_currentHealth < damageTaken)
        _currentHealth = 0f;

        else
        _currentHealth -= damageTaken;

        if (_currentHealth <= 0f){
        Die();
        }
    }

    private void Die(){
        Debug.Log("Base died");
        //tbc
    }
}