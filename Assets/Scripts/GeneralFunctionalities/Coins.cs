using UnityEngine;

public class Coins : MonoBehaviour
{
    public static Coins Instance { get; private set; }

    [SerializeField] private int _coins = 100;

    public int coins => _coins;

    void Start(){
        UI.Instance.UpdateCoins(_coins);
    }

    void Awake(){
        Instance = this;
    }

    public void AddCoins(int amount){
        _coins += amount;
        UI.Instance.UpdateCoins(_coins);
    }

    public bool SpendCoins(int amount){
        if (_coins < amount){
            Debug.Log("Not enough coins");
            return false;
        }
        _coins -= amount;
        UI.Instance.UpdateCoins(_coins);
        return true;
    }
}