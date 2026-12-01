
using UnityEngine;

namespace Solution
{
    public class StartGameButton : MonoBehaviour
    {
        [SerializeField] private string destinationScene = "Scene 1";

        private bool isTransitioning = false;

        public void StartGame()
        {
            if (isTransitioning || string.IsNullOrEmpty(destinationScene)) return;
            isTransitioning = true;

            PlayerPrefs.SetInt("GameCompleted", 0);
            PlayerPrefs.Save();

            SceneEntranceFade.Begin(destinationScene, null, false);
        }
    }
}
