using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab; // 存放標靶模具的空位
    public int maxTargets = 3;      // 場上同時維持的最大標靶數量（類似 Aim Lab 的 3 顆）

    void Update()
    {
        // 尋找場上所有貼著 "Target" 標籤的物件
        int currentTargets = GameObject.FindGameObjectsWithTag("Target").Length;

        // 如果場上的標靶少於設定的數量，就生成新的
        if (currentTargets < maxTargets)
        {
            SpawnTarget();
        }
    }

    void SpawnTarget()
    {
        // 設定隨機生成的範圍 (X是左右, Y是上下, Z是前後距離)
        // 這些數值你可以之後自己修改，調整出最適合你練槍的範圍
        float randomX = Random.Range(-4f, 4f);
        float randomY = Random.Range(1f, 4f);
        float randomZ = Random.Range(4f, 8f); 

        Vector3 spawnPosition = new Vector3(randomX, randomY, randomZ);

        // 將標靶模具，生成在這個隨機座標上
        Instantiate(targetPrefab, spawnPosition, Quaternion.identity);
    }
}