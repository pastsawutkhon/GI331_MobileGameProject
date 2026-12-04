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
#if UNITY_STANDALONE_WIN
        if (messagePanel && messageText)
        {
            var panel = (RectTransform)messagePanel.transform;
            panel.anchorMin = new Vector2(.10f, .38f);
            panel.anchorMax = new Vector2(.90f, .38f);
            panel.anchoredPosition = Vector2.zero;
            panel.sizeDelta = new Vector2(0, 180);
            var label = messageText.rectTransform;
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.offsetMin = new Vector2(16, 8);
            label.offsetMax = new Vector2(-16, -8);
            messageText.margin = Vector4.zero;
            messageText.enableAutoSizing = true;
            messageText.alignment = TextAlignmentOptions.Center;
        }
#endif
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
