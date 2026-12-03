
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Solution
{
    [Serializable]
    public class HintEntry
    {
        public string name;
        public string[] hasAll;
        public string[] hasNone;
        [TextArea] public string hint;
    }

    [Serializable]
    public class StringEvent : UnityEvent<string> { }

    public class HintSystem : MonoBehaviour
    {
        [Header("References (เว้นว่างได้ ระบบจะหาเอง)")]
        [HideInInspector] public Inventory inventory;
        public AdsSample ads;

        [Tooltip("Panel หรือปุ่มทั้งหมดที่บังข้อความคำใบ้ไว้")]
        public GameObject[] hintPanels;

        [Header("Hints ส่วนกลาง (ใช้ทุกซีน ต่อท้ายคำใบ้ของ SceneHints)")]
        public List<HintEntry> hints = new List<HintEntry>();

        [TextArea]
        public string fallbackHint = "ลองสำรวจรอบ ๆ ให้ละเอียดอีกครั้งนะ";

        [Tooltip("เปิดไว้ = ตอนเล่นใน Unity Editor กดปุ่มแล้วได้คำใบ้ทันทีโดยไม่ดูโฆษณา")]
        public bool skipAdInEditor = true;

        [Header("Events (ผูกกับ UI ของคุณ)")]
        public StringEvent onHintShown;
        public UnityEvent onHintReset;

        private string unlockedHint;
        private bool waitingAd;
        private int requestVersion;
        private Scene boundScene;
        [SerializeField] private TMPro.TMP_Text hintLabel;
        private Inventory subscribedInventory;

        private void OnEnable()
        {
            SceneHints.OnChanged += Recheck;
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
            BindScene(SceneManager.GetActiveScene());
        }

        private void OnDisable()
        {
            SceneHints.OnChanged -= Recheck;
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            requestVersion++;
            waitingAd = false;

            if (subscribedInventory != null)
                subscribedInventory.OnInventoryChanged -= Recheck;

            subscribedInventory = null;
        }

        private void Start()
        {
            SetPanelsActive(true);
        }

        // เปลี่ยนซีนแล้วค้นหา Inventory ใหม่
        private void OnActiveSceneChanged(Scene previous, Scene current) => BindScene(current);

        private void BindScene(Scene scene)
        {
            if (boundScene == scene)
            {
                EnsureRefs();
                Recheck();
                return;
            }
            boundScene = scene;
            requestVersion++;
            if (subscribedInventory != null)
                subscribedInventory.OnInventoryChanged -= Recheck;

            subscribedInventory = null;
            inventory = null;

            EnsureRefs();

            unlockedHint = null;
            waitingAd = false;

            SetPanelsActive(true);
            onHintReset?.Invoke();
        }

        // เปิด/ปิด Panel ที่บังปุ่มคำใบ้
        private void SetPanelsActive(bool state)
        {
            if (state && hintLabel) hintLabel.text = string.Empty;
            if (hintPanels == null) return;

            foreach (GameObject panel in hintPanels)
            {
                if (panel != null)
                    panel.SetActive(state);
            }
        }

        // หา Inventory / AdsSample อัตโนมัติ
        private void EnsureRefs()
        {
            if (inventory == null || inventory.gameObject.scene != SceneManager.GetActiveScene())
            {
                inventory = null;
                var scene = SceneManager.GetActiveScene();
                if (scene.isLoaded)
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        inventory = root.GetComponentInChildren<Inventory>(true);
                        if (inventory) break;
                    }
            }

            if (ads == null)
                ads = FindObjectOfType<AdsSample>();

            if (inventory != subscribedInventory)
            {
                if (subscribedInventory != null)
                    subscribedInventory.OnInventoryChanged -= Recheck;

                subscribedInventory = inventory;

                if (subscribedInventory != null)
                    subscribedInventory.OnInventoryChanged += Recheck;
            }
        }

        public void OnHintButtonClicked()
        {
            EnsureRefs();

            if (unlockedHint != null)
            {
                Display(unlockedHint);
                return;
            }

            if (waitingAd) return;

            if (Application.isEditor && skipAdInEditor)
            {
                OnAdRewarded();
                return;
            }

            if (ads == null)
            {
                Debug.LogWarning("HintSystem: AdsSample not found");
                return;
            }

            waitingAd = true;

            int version = requestVersion;
            bool started = ads.ShowRewarded(
                () => { if (version == requestVersion) OnAdRewarded(); },
                () => { if (version == requestVersion) waitingAd = false; }
            );

            if (!started)
            {
                waitingAd = false;
                Debug.Log("Ad not ready");
            }
        }

        // ปิดหน้าต่างคำใบ้
        public void CloseHint()
        {
            SetPanelsActive(true);
            onHintReset?.Invoke();
        }

        // เมื่อดูโฆษณาจบและได้รับรางวัล
        private void OnAdRewarded()
        {
            unlockedHint = GetHint();
            Display(unlockedHint);
        }

        // แสดงข้อความคำใบ้
        private void Display(string text)
        {
            SetPanelsActive(false);
            onHintShown?.Invoke(text);
        }

        // ตรวจสอบว่าเงื่อนไขคำใบ้เปลี่ยนหรือไม่
        private void Recheck()
        {
            if (unlockedHint == null) return;
            if (GetHint() == unlockedHint) return;

            unlockedHint = null;

            SetPanelsActive(true);
            onHintReset?.Invoke();
        }

        public string GetHint()
        {
            EnsureRefs();

            if (inventory == null)
                return fallbackHint;

            SceneHints scene = SceneHints.Current;

            if (scene != null)
            {
                if (!string.IsNullOrEmpty(scene.ProgressHint)) return scene.ProgressHint;
                foreach (HintEntry e in scene.hints)
                    if (Matches(e))
                        return e.hint;
            }

            foreach (HintEntry e in hints)
                if (Matches(e))
                    return e.hint;

            if (scene != null && !string.IsNullOrEmpty(scene.fallbackHint))
                return scene.fallbackHint;

            return fallbackHint;
        }

        private bool Matches(HintEntry e)
        {
            if (inventory == null) return false;

            if (e.hasAll != null)
            {
                foreach (string item in e.hasAll)
                    if (!inventory.HasItem(item, 1))
                        return false;
            }

            if (e.hasNone != null)
            {
                foreach (string item in e.hasNone)
                    if (inventory.HasItem(item, 1))
                        return false;
            }

            return true;
        }
    }
}
