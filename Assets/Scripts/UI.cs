using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private TMP_Text _coinsText;
    [SerializeField] private TMP_Text _baseHealthText;

    void Update(){
        _coinsText.text = "Coins: " + Coins.Instance.coins;
        _baseHealthText.text = "Base HP: " + Base.Instance.currentHealth;
    }
}