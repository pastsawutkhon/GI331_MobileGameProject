using System.Collections;
using UnityEngine;
using TMPro;

public class Message : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject messagePanel;
    [SerializeField] private TMP_Text messageText;

    [Header("Settings")]
    [TextArea]
    [SerializeField] private string message = "This feature is not available yet.";

    [SerializeField] private float displayDuration = 2.5f;

    private Coroutine messageCoroutine;

    private void Awake()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);
    }

    public void ShowMessage()
    {
        // ถ้ากำลังแสดงข้อความอยู่ ไม่ให้แสดงซ้ำ
        if (messageCoroutine != null)
            return;

        if (messageText != null)
            messageText.text = message;

        if (messagePanel != null)
            messagePanel.SetActive(true);

        messageCoroutine = StartCoroutine(HideMessage());
    }

    private IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(displayDuration);

        if (messagePanel != null)
            messagePanel.SetActive(false);

        messageCoroutine = null;
    }
}
