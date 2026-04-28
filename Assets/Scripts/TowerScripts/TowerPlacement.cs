using UnityEngine;

public class TowerPlacement : MonoBehaviour
{
    public GameObject towerPrefab;

    public LayerMask buildableLayer;
    public LayerMask pathLayer;

    private GameObject previewTower;
    private SpriteRenderer previewTowerSprite;

    private TowerIconButton currentIconButton;

    //for TowerUIManager
    public bool IsPlacingTower => previewTower != null;

    void Update(){
        if (previewTower == null)
            return;

        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        previewTower.transform.position = mousePosition;

        bool isOnBuildableArea = Physics2D.OverlapPoint(mousePosition, buildableLayer);
        bool isOnPath = Physics2D.OverlapPoint(mousePosition, pathLayer);

        bool canPlaceTower = isOnBuildableArea && !isOnPath;

        //Color(R, G, B, T)
        if (canPlaceTower){
            //green sprite
            previewTowerSprite.color = new Color(0, 1, 0, 0.5f);
        }
        else{
            //red sprite
            previewTowerSprite.color = new Color(1, 0, 0, 0.5f);
        }

        if (Input.GetMouseButtonDown(0) && canPlaceTower){
            Tower towerScript = towerPrefab.GetComponent<Tower>();

            if (!Coins.Instance.SpendCoins(towerScript.buyCost)){
                TowerUIManager.Instance.ShowWarning("You don't have enough coins!");
                return;
            }

            GameObject placedTower = Instantiate(towerPrefab, mousePosition, Quaternion.identity);

            Tower placedTowerScript = placedTower.GetComponent<Tower>();
            placedTowerScript.SetIconButton(currentIconButton);

            if (currentIconButton != null){
                currentIconButton.HideIcon();
            }

            CancelPlacement();
        }

        if (Input.GetMouseButtonDown(1))
            CancelPlacement();
    }

    public void StartPlacingTower(GameObject selectedTowerPrefab, TowerIconButton iconButton){
        TowerUIManager.Instance.ShowPlacingText();
        towerPrefab = selectedTowerPrefab;
        currentIconButton = iconButton;

        if (previewTower != null){
            Destroy(previewTower);
        }

        previewTower = Instantiate(towerPrefab);
        previewTowerSprite = previewTower.GetComponent<SpriteRenderer>();

        Tower towerScript = previewTower.GetComponent<Tower>();
        
        DisablePreviewTowerScripts();

        previewTowerSprite.color = new Color(1, 1, 1, 0.5f);
    }
    

    private void DisablePreviewTowerScripts(){
        Tower[] towerScripts = previewTower.GetComponentsInChildren<Tower>();

        foreach (Tower towerScript in towerScripts){
        towerScript.enabled = false;
        }
    }
    private void CancelPlacement(){
        TowerUIManager.Instance.HidePlacingText();
        if (previewTower != null){
            Destroy(previewTower);
            previewTower = null;
        }

        towerPrefab = null;
        currentIconButton = null;
    }
}