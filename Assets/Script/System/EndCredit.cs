
using System.Collections;
using UnityEngine;

public class EndCredit : MonoBehaviour
{
    public GameObject UI_endCredit;
    public RollingText rollingText;

    [SerializeField] private RectTransform skipButton;

#if UNITY_STANDALONE_WIN
    private void FitWindowsCredits()
    {
        var panel = (RectTransform)UI_endCredit.transform;
        var wrapper = (RectTransform)panel.parent;
        wrapper.SetAsLastSibling();
        StretchToParent(wrapper);
        StretchToParent(panel);
        skipButton.anchorMin = skipButton.anchorMax = skipButton.pivot = Vector2.one;
        skipButton.anchoredPosition = new Vector2(-32f, -32f);
    }

    private static void StretchToParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
#endif

    private bool hasStarted = false;

    private void Start()
    {
        UI_endCredit.SetActive(false);
    }

    private void Update()
    {
        if (Solution.Scene6Controller.isEndingFinished && !hasStarted)
        {
            hasStarted = true;
            StartCoroutine(EndCreditGame());
        }
    }

    private IEnumerator EndCreditGame()
    {
#if UNITY_STANDALONE_WIN
        FitWindowsCredits();
#endif
        HospitalAudio.StopGameplayMusic();
        UI_endCredit.SetActive(true);
        rollingText.Rolling();

        yield return null;
    }
}
