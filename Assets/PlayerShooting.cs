using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    private Camera cam;

    void Start()
    {
        // 自動獲取掛載這個腳本的攝影機
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        // 加上一個條件：只有在鼠標被鎖定（CursorLockMode.Locked）時，點擊左鍵才會開槍
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // 1. 從攝影機畫面正中央 (0.5, 0.5) 發射一條隱形射線
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // 2. 如果這條射線打中了任何有碰撞體的東西
        if (Physics.Raycast(ray, out hit))
        {
            // 3. 檢查打中的東西，標籤是不是 "Target"
            if (hit.collider.CompareTag("Target"))
            {
                // 4. 摧毀被打中的物件
                Destroy(hit.collider.gameObject);
                
                // 5. 在 Console 印出訊息，方便我們確認
                Debug.Log("🎯 擊中目標！");
            }
        }
    }
}