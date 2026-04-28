using UnityEngine;
using TMPro;

public class TowerUIManager : MonoBehaviour
{
    public static TowerUIManager Instance;

    [SerializeField] private TowerPlacement _towerPlacement;

    [SerializeField] private TMP_Text _keybindText;
    [SerializeField] private TMP_Text _towerInfoText;

    [SerializeField] private GameObject _towerInfoPanel;

    [SerializeField] private TMP_Text _warningText;
    [SerializeField] private TMP_Text _placingText;



    private void Awake(){
        Instance = this;
        HideTowerHoverUI();

        _warningText.text = "";
        _placingText.text = "";
    }

    public void ShowTowerHoverUI(Tower tower){
        if (_towerPlacement != null && _towerPlacement.IsPlacingTower)
            return;

        _keybindText.text = "V: Sell | U: Upgrade | T: Target";

        _towerInfoPanel.SetActive(true);
        _towerInfoText.text = tower.GetTowerInfoText();
    }

    public void HideTowerHoverUI(){
        _keybindText.text = "";

        _towerInfoPanel.SetActive(false);
    }
    public void ShowWarning(string text){
        _warningText.text = text;
        CancelInvoke(nameof(HideWarning));
        Invoke(nameof(HideWarning), 1.5f);
    }

    private void HideWarning(){
        _warningText.text = "";
    }

    public void ShowPlacingText(){
        _placingText.text = "Left Click: Place | Right Click: Cancel";
    }

    public void HidePlacingText(){
        _placingText.text = "";
    }
}