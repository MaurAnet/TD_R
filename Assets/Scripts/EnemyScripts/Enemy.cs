using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 10f;
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private int _coinReward = 50;
    [SerializeField] private Slider _healthBar;
    [SerializeField] private Transform _targetPoint;

    private float _pathProgress;
    private float _currentHealth;

    public float moveSpeed => _moveSpeed;
    public float currentHealth => _currentHealth;
    public Transform targetPoint => _targetPoint;
    public float pathProgress => _pathProgress;

    //Effect variables
    //Poison
    private Coroutine _poisonCoroutine;
    private float _currentPoisonDPS;
    //Root
    private bool _isRooted;
    public bool IsRooted => _isRooted;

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

    //Poison
    public void ApplyPoison(float duration, float damagePerSecond){
        //makes sure only stronger poison is active
        if (damagePerSecond < _currentPoisonDPS)
            return;

        //stops current if there's one and replaces poison if the new poison is stronger
        if (_poisonCoroutine != null)
            StopCoroutine(_poisonCoroutine);

        _currentPoisonDPS = damagePerSecond;
        _poisonCoroutine = StartCoroutine(Poison(duration, damagePerSecond));
    }
    private IEnumerator Poison(float duration, float damagePerSecond){
        float timer = 0f;

        while (timer < duration){
            TakeDamage(damagePerSecond);

            yield return new WaitForSeconds(1f);

            timer += 1f;
        }
        _poisonCoroutine = null;
    }

    //Root
    public void ApplyRoot(float duration){
        if (_isRooted)
            return;

        StartCoroutine(Root(duration));
    }
    private IEnumerator Root(float duration){
        _isRooted = true;

        yield return new WaitForSeconds(duration);

        _isRooted = false;
    }
    //Knockback
    public void Knockback(float distance){
        transform.position -= transform.right * distance;
    }




    //tracking for tower targeting - first/last enemy on path
    public void AddProgress(float amount){
        _pathProgress += amount;
    }


    //Enemy Death
    //deal dmg to base, die - only when enemy reaches the exit
    public void ReachEnd(){
        Base.Instance.TakeDamage(_currentHealth);
        WaveManager.Instance.EnemyFinished();
        Destroy(gameObject);
    }

    //add coins, die - only when enemy is defeated
    private void Die(){
        Coins.Instance.AddCoins(_coinReward);
        WaveManager.Instance.EnemyFinished();
        Destroy(gameObject);
    }
}