using UnityEngine;
using TMPro; 

public class MouseLook : MonoBehaviour
{
    public Transform playerBody;
    public float valSensitivity = 0.35f; 
    public float magicMultiplier = 2.0f; 
    private float xRotation = 0f;

    [Header("UI 介面")]
    public GameObject settingsPanel; 
    public TMP_InputField sensitivityInput; 
    private bool isSettingsOpen = false; 

    void Start()
    {
        // 遊戲剛啟動時的初始化
        isSettingsOpen = false;
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (sensitivityInput != null) sensitivityInput.text = valSensitivity.ToString();

        // 【需求 1】遊戲剛啟動的時候沒有鼠標 (鎖定並隱藏)
        LockMouse();
    }

    void Update()
    {
        // 【需求 2】點擊 ESC 直接打開/關閉設定選單
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleSettingsMenu();
        }

        // 當設定選單是「關閉」狀態時，才處理 Alt 鍵邏輯
        if (!isSettingsOpen)
        {
            // 【需求 3】壓著 Alt 鍵時，解鎖鼠標
            if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
            {
                UnlockMouse();
            }
            // 放開 Alt 鍵時，重新鎖定鼠標
            else if (Input.GetKeyUp(KeyCode.LeftAlt) || Input.GetKeyUp(KeyCode.RightAlt))
            {
                LockMouse();
            }

            // 確保玩家如果不小心點到畫面，但沒壓著 Alt 時，保持鎖定
            if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.None)
            {
                if (!Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt))
                {
                    LockMouse();
                }
            }
        }

        // 【關鍵限制】只有在鼠標被完美鎖定時（代表沒壓著 Alt 也沒開選單），才允許轉動畫面
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            HandleMouseLook();
        }
    }

    // 處理滑鼠轉動畫面的數學邏輯 (原本的程式碼)
    void HandleMouseLook()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * valSensitivity * magicMultiplier;
        float mouseY = Input.GetAxisRaw("Mouse Y") * valSensitivity * magicMultiplier;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }

    public void ToggleSettingsMenu()
    {
        isSettingsOpen = !isSettingsOpen;

        if (isSettingsOpen)
            OpenSettings();
        else
            CloseSettings();
    }

    void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        UnlockMouse();
        Time.timeScale = 0f; // 暫停遊戲
    }

    public void CloseSettings()
    {
        isSettingsOpen = false;
        if (settingsPanel != null) settingsPanel.SetActive(false);
        LockMouse();
        Time.timeScale = 1f; // 恢復遊戲
    }

    void LockMouse()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockMouse()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ChangeSensitivity(string inputString)
    {
        if (float.TryParse(inputString, out float newSens))
        {
            valSensitivity = newSens;
            Debug.Log("🎯 靈敏度已更新為：" + valSensitivity);
        }
    }
}