using UnityEngine;

public class SupportTower : Tower
{
    protected Tower[] GetTowersInRange(){
        Tower[] towers = FindObjectsByType<Tower>(FindObjectsSortMode.None);

        return towers;
    }
}