using UnityEngine;
using UnityEngine.UI;

public class CrosshairManager : MonoBehaviour
{
    [Header("場景中央的真實準心")]
    public RectTransform crosshairRect;
    public Image crosshairImage;

    [Header("設定面板裡的預覽準心")]
    public RectTransform previewRect;
    public Image previewImage;

    [Header("內建圖形庫")]
    public Sprite squareSprite;
    public Sprite circleSprite;

    // --- 調整大小 ---
    public void ChangeSize(float newSize)
    {
        // 同步修改真實準心
        crosshairRect.sizeDelta = new Vector2(newSize, newSize);
        // 同步修改預覽準心
        previewRect.sizeDelta = new Vector2(newSize, newSize);
    }

    // --- 調整顏色 ---
    public void ChangeColor(int colorIndex)
    {
        Color selectedColor = Color.white;
        switch (colorIndex)
        {
            case 0: selectedColor = Color.white; break;
            case 1: selectedColor = Color.green; break;
            case 2: selectedColor = Color.red; break;
            case 3: selectedColor = Color.cyan; break;
        }
        
        crosshairImage.color = selectedColor;
        previewImage.color = selectedColor;
    }

    // --- 調整形狀 ---
    public void ChangeShape(int shapeIndex)
    {
        Sprite selectedSprite = (shapeIndex == 0) ? squareSprite : circleSprite;
        
        crosshairImage.sprite = selectedSprite;
        previewImage.sprite = selectedSprite;
    }
}