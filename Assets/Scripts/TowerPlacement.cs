using UnityEngine;

public class TowerPlacement : MonoBehaviour
{
    public GameObject towerPrefab;

    public LayerMask buildableLayer;
    public LayerMask pathLayer;

    private GameObject previewTower;
    private SpriteRenderer previewTowerSprite;

    private TowerIconButton currentIconButton;

    void Update(){
        if (previewTower == null)
            return;

        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        previewTower.transform.position = mousePosition;

        bool isOnBuildableArea = Physics2D.OverlapPoint(mousePosition, buildableLayer);
        bool isOnPath = Physics2D.OverlapPoint(mousePosition, pathLayer);

        bool canPlaceTower = isOnBuildableArea && !isOnPath;

        if (canPlaceTower){
            previewTowerSprite.color = new Color(0, 1, 0, 0.5f);
        }
        else{
            previewTowerSprite.color = new Color(1, 0, 0, 0.5f);
        }

        if (Input.GetMouseButtonDown(0) && canPlaceTower){
            Instantiate(towerPrefab, mousePosition, Quaternion.identity);

            if (currentIconButton != null){
                currentIconButton.HideIcon();
            }

            Destroy(previewTower);
            previewTower = null;
            towerPrefab = null;
            currentIconButton = null;
        }
    }

    public void StartPlacingTower(GameObject selectedTowerPrefab, TowerIconButton iconButton){
        towerPrefab = selectedTowerPrefab;
        currentIconButton = iconButton;

        if (previewTower != null){
            Destroy(previewTower);
        }

        previewTower = Instantiate(towerPrefab);
        previewTowerSprite = previewTower.GetComponent<SpriteRenderer>();

        previewTowerSprite.color = new Color(1, 1, 1, 0.5f);
    }
}