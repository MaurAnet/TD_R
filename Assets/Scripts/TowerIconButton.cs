using UnityEngine;
using UnityEngine.UI;

public class TowerIconButton : MonoBehaviour
{
    public TowerPlacement towerPlacement;
    public GameObject towerPrefab;

    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(WhenIconClicked);
    }

    void WhenIconClicked()
    {
        towerPlacement.StartPlacingTower(towerPrefab, this);
    }

    public void HideIcon()
    {
        gameObject.SetActive(false);
    }
}