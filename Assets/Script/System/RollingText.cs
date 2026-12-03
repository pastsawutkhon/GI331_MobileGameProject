
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RollingText : MonoBehaviour
{
    [Header("Rolling Settings")]
    public float scollSpeed = 40f;
    public string mainMenuScene = "MainMenu";

    [Header("Background Music")]
    public AudioSource audioSource;

    private RectTransform rectTransform;
    private bool isRolling = false;

    public static bool CameFromCredit = false;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        if (audioSource != null)
        {
            audioSource.loop = true;
        }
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

        // เริ่มเล่นเพลง BG
        if (audioSource != null)
        {
            audioSource.Play();
        }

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

        // หยุดเพลง BG
        if (audioSource != null)
        {
            audioSource.Stop();
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        CameFromCredit = true;

        PlayerPrefs.SetInt("GameCompleted", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(mainMenuScene);
    }
}
