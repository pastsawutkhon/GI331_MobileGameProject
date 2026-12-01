using UnityEngine;
using UnityEngine.UI;

public class MainMenuCreditCheck : MonoBehaviour
{
    public GameObject UI_ToClose;

    [Header("Candle 1 (Chapter 1)")]
    public Image candle1;
    public Sprite candle1Lit;
    public Sprite candle1BurntOut;

    [Header("Candle 2 (Chapter 2)")]
    public Image candle2;
    public Sprite candle2Unused;
    public Sprite candle2Lit;

    private void Start()
    {
        // ถ้าไม่ได้กลับมาจากเครดิต = เปิดเกมใหม่ -> รีเซ็ตเป็นสถานะเริ่มต้น
        if (!RollingText.CameFromCredit)
        {
            PlayerPrefs.SetInt("GameCompleted", 0);
            PlayerPrefs.Save();
        }

        bool isCompleted = PlayerPrefs.GetInt("GameCompleted", 0) == 1;

        if (candle1 != null)
            candle1.sprite = isCompleted ? candle1BurntOut : candle1Lit;

        if (candle2 != null)
            candle2.sprite = isCompleted ? candle2Lit : candle2Unused;

        if (RollingText.CameFromCredit)
        {
            if (UI_ToClose != null)
                UI_ToClose.SetActive(false);

            RollingText.CameFromCredit = false;
        }
    }

    [ContextMenu("Reset GameCompleted")]
    private void ResetGameCompleted()
    {
        PlayerPrefs.SetInt("GameCompleted", 0);
        PlayerPrefs.Save();
        Debug.Log("Reset แล้ว");
    }
}