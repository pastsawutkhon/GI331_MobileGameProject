
using UnityEngine;

namespace Solution
{
    public class BackToMainMenu : MonoBehaviour
    {
        [SerializeField] private string destinationScene = "MainMenu";

        private bool isTransitioning = false;

        public void BackToMenu()
        {
            if (isTransitioning || string.IsNullOrEmpty(destinationScene)) return;

            isTransitioning = true;

            RollingText.CameFromCredit = true;

            PlayerPrefs.SetInt("GameCompleted", 1);
            PlayerPrefs.Save();

            SceneEntranceFade.Begin(destinationScene, null, false);
        }
    }
}
