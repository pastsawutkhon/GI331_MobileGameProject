using UnityEngine;
using UnityEngine.SceneManagement;

public class Setting : MonoBehaviour
{
    [SerializeField] private GameObject uiSetting;
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string firstLevelScene = "Scene 1";
    private bool isTransitioning = false;

    public void OpenSetting()
    {
        uiSetting.SetActive(true);
    }

    public void ClosedSetting()
    {
        uiSetting.SetActive(false);
    }

    public void BackToMainMenu()
    {
        if (isTransitioning || string.IsNullOrEmpty(mainMenuScene)) return;
        isTransitioning = true;

        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void ResetGame()
    {
        if (isTransitioning || string.IsNullOrEmpty(firstLevelScene)) return;
        isTransitioning = true;

        // 1. ปิด UI Setting
        if (uiSetting != null) uiSetting.SetActive(false);

        // 2. คืนค่าเวลาให้เกมเดินปกติ (เผื่อตอนเปิด Setting เกมหยุดอยู่)
        Time.timeScale = 1f;

        // 3. โหลด Scene 1 ใหม่ (หรือใช้ SceneManager.GetActiveScene().name ถ้าต้องการรีเซ็ตด่านปัจจุบัน)
        SceneManager.LoadScene(firstLevelScene);
    }
}
