using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TowerIconButton : MonoBehaviour
{
    [SerializeField] private TMP_Text _priceText;

    public TowerPlacement towerPlacement;
    public GameObject towerPrefab;

    private Button button;

    void Start(){
        button = GetComponent<Button>();
        button.onClick.AddListener(WhenIconClicked);

        //price text
        Tower tower = towerPrefab.GetComponent<Tower>();
        _priceText.text = "$" + tower.buyCost;
    }

    void WhenIconClicked(){
        towerPlacement.StartPlacingTower(towerPrefab, this);
    }

    public void HideIcon(){
        gameObject.SetActive(false);
    }
    public void ShowIcon(){
        gameObject.SetActive(true);
    }
}