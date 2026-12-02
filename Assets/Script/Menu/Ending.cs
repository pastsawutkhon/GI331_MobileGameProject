
using UnityEngine;

public class Ending : MonoBehaviour
{
    [Header("Ending List")]
    [SerializeField] private GameObject[] uiEnding;

    [Header("Ending Details")]
    [SerializeField] private GameObject[] showFamUI;

    // ===== Show Ending 1 =====
    public void ShowFamEnding1()
    {
        ShowFamEnding(0);
    }

    // ===== Show Ending 2 =====
    public void ShowFamEnding2()
    {
        ShowFamEnding(1);
    }

    // ===== Show Ending 3 =====
    public void ShowFamEnding3()
    {
        ShowFamEnding(2);
    }

    // ===== Show Selected Ending =====
    private void ShowFamEnding(int index)
    {
        // ปิดหน้ารายการแฟ้มทั้งหมด
        foreach (GameObject obj in uiEnding)
            if (obj != null) obj.SetActive(false);

        // ปิดหน้ารายละเอียดทั้งหมด
        foreach (GameObject obj in showFamUI)
            if (obj != null) obj.SetActive(false);

        // เปิดรายละเอียดที่เลือก
        if (index >= 0 && index < showFamUI.Length)
        {
            if (showFamUI[index] != null)
                showFamUI[index].SetActive(true);
        }
    }

    // ===== Back To Ending List =====
    public void BackToList()
    {
        // ปิดรายละเอียดทั้งหมด
        foreach (GameObject obj in showFamUI)
            if (obj != null) obj.SetActive(false);

        // เปิดรายการแฟ้มทั้งหมด
        foreach (GameObject obj in uiEnding)
            if (obj != null) obj.SetActive(true);
    }
}
