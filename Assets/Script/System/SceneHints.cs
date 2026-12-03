using System;
using System.Collections.Generic;
using UnityEngine;

namespace Solution
{
    // วางไว้ในแต่ละซีนของเกม (ซีนที่มีของและ puzzle) เพื่อเก็บตารางคำใบ้ของซีนนั้น
    // HintSystem ที่อยู่ในซีน UI จะดึงตารางจากตัวนี้เอง
    public class SceneHints : MonoBehaviour
    {
        [Tooltip("เรียงจากบนลงล่าง ข้อแรกที่เงื่อนไขตรงจะถูกใช้")]
        public List<HintEntry> hints = new List<HintEntry>();

        [TextArea] public string fallbackHint;

        [SerializeField] private MorseKeypadLock locker;
        [SerializeField, TextArea] private string unlockedLockerHint;
        public string ProgressHint => locker && locker.IsUnlocked ? unlockedLockerHint : null;

        private void NotifyChanged() => OnChanged?.Invoke();

        private static readonly List<SceneHints> active = new List<SceneHints>();
        public static event Action OnChanged;

        public static SceneHints Current
        {
            get
            {
                var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                return active.FindLast(entry => entry && entry.gameObject.scene == scene);
            }
        }

        private void OnEnable()
        {
            active.Add(this);
            if (locker) locker.onUnlocked.AddListener(NotifyChanged);
            OnChanged?.Invoke();
        }

        private void OnDisable()
        {
            active.Remove(this);
            if (locker) locker.onUnlocked.RemoveListener(NotifyChanged);
            OnChanged?.Invoke();
        }
    }
}
