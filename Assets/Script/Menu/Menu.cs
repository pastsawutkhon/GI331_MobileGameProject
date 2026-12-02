
using UnityEngine;

public class Menu : MonoBehaviour
{
    [Header("Background")]
    [SerializeField] private GameObject mainBackground;
    [SerializeField] private GameObject selectionBackground;

    [Header("Main Menu Buttons")]
    [SerializeField] private GameObject[] mainMenuButtons;

    [Header("Selection UI")]
    [SerializeField] private GameObject chapterUI;
    [SerializeField] private GameObject endingUI;

    [Header("Back Button")]
    [SerializeField] private GameObject backButton;

    [Header("Other UI To Hide")]
    [SerializeField] private GameObject[] uiFam;

    [Header("Ending Controller")]
    [SerializeField] private Ending endingController;

    private void Start()
    {
        ShowMainMenu();
    }

    // ===== Chapter =====
    public void ShowChapter()
    {
        if (endingController != null)
            endingController.BackToList();

        mainBackground.SetActive(false);
        selectionBackground.SetActive(true);

        foreach (GameObject obj in mainMenuButtons)
            if (obj != null) obj.SetActive(false);

        chapterUI.SetActive(true);
        endingUI.SetActive(false);
        backButton.SetActive(true);
    }

    // ===== Ending =====
    public void ShowEnding()
    {
        if (endingController != null)
            endingController.BackToList();

        mainBackground.SetActive(false);
        selectionBackground.SetActive(true);

        foreach (GameObject obj in mainMenuButtons)
            if (obj != null) obj.SetActive(false);

        chapterUI.SetActive(false);
        endingUI.SetActive(true);
        backButton.SetActive(true);
    }

    // ===== Main Menu =====
    public void ShowMainMenu()
    {
        if (endingController != null)
            endingController.BackToList();

        mainBackground.SetActive(true);
        selectionBackground.SetActive(false);

        foreach (GameObject obj in mainMenuButtons)
            if (obj != null) obj.SetActive(true);

        foreach (GameObject obj in uiFam)
            if (obj != null) obj.SetActive(false);

        chapterUI.SetActive(false);
        endingUI.SetActive(false);
        backButton.SetActive(false);
    }
}
