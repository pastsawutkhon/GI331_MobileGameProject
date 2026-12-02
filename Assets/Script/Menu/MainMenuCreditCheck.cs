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

    [Header("Ending Content Groups")]
    public GameObject endingNoAnythingGroup; // กลุ่ม UI/ปุ่ม ตอนยังไม่จบเกม
    public GameObject endingSumGroup;        // กลุ่ม UI/ปุ่ม ตอนจบเกมแล้ว

    private void Start()
    {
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

        // สลับเปิด-ปิดเนื้อหาข้างในสมุดแทนการเปลี่ยนรูปสมุดทั้งเล่ม
        if (endingNoAnythingGroup != null)
            endingNoAnythingGroup.SetActive(!isCompleted);

        if (endingSumGroup != null)
            endingSumGroup.SetActive(isCompleted);

        if (RollingText.CameFromCredit)
        {
            if (UI_ToClose != null)
                UI_ToClose.SetActive(false);

            RollingText.CameFromCredit = false;
        }
    }
}