
using System.Collections;
using UnityEngine;

public class EndCredit : MonoBehaviour
{
    public GameObject UI_endCredit;
    public RollingText rollingText;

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
        UI_endCredit.SetActive(true);
        rollingText.Rolling();

        yield return null;
    }
}
