using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    [SerializeField] private TMP_Text _coinsText;
    [SerializeField] private TMP_Text _baseHealthText;
    //[SerializeField] private Slider _healthBar;

    void Update(){
        _coinsText.text = Coins.Instance.coins.ToString();
        _baseHealthText.text = Base.Instance.currentHealth.ToString() + "/" + Base.Instance.maxHealth.ToString();

        //_healthBar.maxValue = Base.Instance.maxHealth;
        //_healthBar.value = Base.Instance.currentHealth;
    }
}