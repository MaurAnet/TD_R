using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TowerUIManager : MonoBehaviour
{
    public static TowerUIManager Instance;

    [SerializeField] private TowerPlacement _towerPlacement;

    [Header("Keybinds")]
    [SerializeField] private TMP_Text _keybindText;

    [Header("Tower Info Panel")]
    [SerializeField] private GameObject _towerInfoPanel;
    [SerializeField] private Image _towerIcon;
    [SerializeField] private TMP_Text _towerInfoText;

    private void Awake(){
        Instance = this;
        HideTowerHoverUI();
    }

    public void ShowTowerHoverUI(Tower tower){
        if (_towerPlacement != null && _towerPlacement.IsPlacingTower)
            return;

        _keybindText.text = "V: Sell | U: Upgrade";

        _towerInfoPanel.SetActive(true);
        _towerIcon.sprite = tower.GetComponent<SpriteRenderer>().sprite;
        _towerInfoText.text = tower.GetTowerInfoText();
    }

    public void HideTowerHoverUI(){
        _keybindText.text = "";

        _towerInfoPanel.SetActive(false);
        _towerInfoText.text = "";
    }
}