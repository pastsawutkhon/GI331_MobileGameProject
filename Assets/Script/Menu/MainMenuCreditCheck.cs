using UnityEngine;
using UnityEngine.UI;

public class MainMenuCreditCheck : MonoBehaviour
{
    public GameObject UI_ToClose;

    [Header("Candle 1 (Chapter 1)")]
    public Image candle1;
    public Sprite candle1Lit;       // เทียนติด (ก่อนจบเกม)
    public Sprite candle1BurntOut;  // เทียนมอด (หลังจบเอนดิ้ง)

    [Header("Candle 2 (Chapter 2)")]
    public Image candle2;
    public Sprite candle2Unused;    // เทียนใหม่ ยังไม่ใช้ (ก่อนจบเกม)
    public Sprite candle2Lit;       // เทียนติด (หลังจบเอนดิ้ง)

    private void Start()
    {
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
}