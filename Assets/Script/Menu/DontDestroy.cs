using UnityEngine;
using UnityEngine.SceneManagement;

public class DontDestroy : MonoBehaviour
{
    private static DontDestroy current;

    private void Awake()
    {
        if (current && current != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        current = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Scene 6" || scene.name == "MainMenu")
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (current == this) current = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}