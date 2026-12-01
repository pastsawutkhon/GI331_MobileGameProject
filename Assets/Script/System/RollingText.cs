
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RollingText : MonoBehaviour
{
    public float scollSpeed = 40f;

    private RectTransform rectTransform;
    private bool isRolling = false;

    public string mainMenuScene = "MainMenu";

    public static bool CameFromCredit = false;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (isRolling)
        {
            rectTransform.anchoredPosition +=
                new Vector2(0, scollSpeed * Time.unscaledDeltaTime);
        }
    }

    public void Rolling()
    {
        if (isRolling) return;

        isRolling = true;
        StartCoroutine(ToMainMenu());
    }

    private IEnumerator ToMainMenu()
    {
        yield return new WaitForSecondsRealtime(40f);

        GoToMainMenu();
    }

    public void SkipCredit()
    {
        if (!isRolling) return;

        StopAllCoroutines();
        GoToMainMenu();
    }

    private void GoToMainMenu()
    {
        isRolling = false;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        CameFromCredit = true;

        PlayerPrefs.SetInt("GameCompleted", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(mainMenuScene);
    }
}
