using UnityEngine;

public class Ending : MonoBehaviour
{
    [SerializeField] private GameObject showFamUI1;
    [SerializeField] private GameObject showFamUI2;
    [SerializeField] private GameObject showFamUI3;
    [SerializeField] private GameObject[] uiEnding;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ShowFamEnding1()
    {
        foreach (GameObject obj in uiEnding)
            if (obj != null) obj.SetActive(false);

        showFamUI1.SetActive(true);
    }

    public void ShowFamEnding2()
    {
        foreach (GameObject obj in uiEnding)
            if (obj != null) obj.SetActive(false);

        showFamUI2.SetActive(true);
    }

    public void ShowFamEnding3()
    {
        foreach (GameObject obj in uiEnding)
            if (obj != null) obj.SetActive(false);

        showFamUI3.SetActive(true);
    }

    public void Back()
    {
        foreach (GameObject obj in uiEnding)
            if (obj != null) obj.SetActive(true);

        showFamUI1.SetActive(false);
        showFamUI2.SetActive(false);
        showFamUI3.SetActive(false);
    }
}
