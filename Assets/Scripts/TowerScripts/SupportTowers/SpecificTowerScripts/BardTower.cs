using UnityEngine;

public class BardTower : Tower
{
    [SerializeField] private int _coinsPerWave = 20;

    private int _lastWave = -1;

    private void Start(){
        //prevents giving money on spawn
        _lastWave = WaveManager.Instance.currentWave;
    }

    protected override void Act(){
        int currentWave = WaveManager.Instance.currentWave;

        // if a new wave started
        if (currentWave != _lastWave){
            _lastWave = currentWave;
            Coins.Instance.AddCoins(_coinsPerWave);
        }
    }

    protected override void ApplyUpgrade(){
        base.ApplyUpgrade();
        _coinsPerWave += 10;
    }
}