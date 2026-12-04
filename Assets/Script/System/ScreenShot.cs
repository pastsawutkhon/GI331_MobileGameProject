using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class ScreenShot : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string gameName = "MyGame";

    [Header("UI ที่ต้องซ่อนตอนถ่าย (ใส่ได้หลายอัน)")]
    [Tooltip("จะถูกซ่อนตอนถ่าย และซ่อนต่อระหว่างอยู่หน้า Preview แล้วกลับมาเมื่อกดย้อนกลับ")]
    [SerializeField] private List<GameObject> uiToHide = new List<GameObject>();

    [Header("UI ที่ซ่อนด้วย Tag (เช่น Inventory ประจำแต่ละซีน)")]
    [Tooltip("ตอนกดถ่าย จะหา object ที่ติด Tag นี้ในซีนปัจจุบันแล้วซ่อนให้")]
    [SerializeField] private string hideTag = "HideOnCapture";

    [Header("Preview Panel (มีปุ่ม Save / Share / Close)")]
    [SerializeField] private GameObject previewPanel;
    [SerializeField] private RawImage previewImage;

    private readonly List<GameObject> hiddenByCapture = new List<GameObject>();

    private Texture2D previewTexture;
    private byte[] currentBytes;
    private string currentFilePath;   // ไฟล์ชั่วคราวใน cache สำหรับ Share / Save
    private string currentFileName;
    private bool isCapturing;
    private bool isPreviewOpen;

    private void Start()
    {
#if UNITY_STANDALONE_WIN
        LayoutWindowsPreview();
#endif
        if (previewPanel != null) previewPanel.SetActive(false);
    }

    // ===== ผูกกับปุ่ม "ถ่ายรูป" =====
    public void OnClickTakeScreenshot()
    {
        if (isCapturing || isPreviewOpen) return;
        StartCoroutine(CaptureRoutine());
    }

    private IEnumerator CaptureRoutine()
    {
        isCapturing = true;

        HideCaptureUI();

        yield return new WaitForEndOfFrame();

        int width = Screen.width;
        int height = Screen.height;

        Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        tex.Apply();

        currentBytes = tex.EncodeToPNG();
        Destroy(tex);

        // เก็บไฟล์ชั่วคราว (ยังไม่เข้า Gallery)
        currentFileName = $"{gameName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
        currentFilePath = Path.Combine(Application.temporaryCachePath, currentFileName);
        File.WriteAllBytes(currentFilePath, currentBytes);

        ShowPreview();

        isCapturing = false;
    }

    // ===== ซ่อน / คืน UI =====
    private void HideCaptureUI()
    {
        hiddenByCapture.Clear();

        // 1) UI ที่ลากใส่ไว้ใน Inspector
        foreach (GameObject ui in uiToHide)
            TryHide(ui);

        // 2) UI ที่หาด้วย Tag ในซีนปัจจุบัน
        if (!string.IsNullOrEmpty(hideTag))
        {
            GameObject[] tagged = GameObject.FindGameObjectsWithTag(hideTag);
            foreach (GameObject ui in tagged)
                TryHide(ui);
        }

        Debug.Log($"ซ่อน UI ทั้งหมด {hiddenByCapture.Count} อัน");
    }

    private void TryHide(GameObject ui)
    {
        if (ui != null && ui.activeSelf && !hiddenByCapture.Contains(ui))
        {
            ui.SetActive(false);
            hiddenByCapture.Add(ui);
        }
    }

    private void RestoreCaptureUI()
    {
        foreach (GameObject ui in hiddenByCapture)
        {
            if (ui != null) ui.SetActive(true);
        }

        hiddenByCapture.Clear();
    }

    // ===== Preview =====
#if UNITY_STANDALONE_WIN
    private static void Place(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private void LayoutWindowsPreview()
    {
        if (!previewPanel || !previewImage) return;
        Place((RectTransform)previewPanel.transform, Vector2.zero, Vector2.one);
        Place((RectTransform)previewImage.transform.parent, Vector2.zero, Vector2.one);
        Place(previewImage.rectTransform, new Vector2(.12f, .17f), new Vector2(.88f, .93f));
        foreach (var button in previewPanel.GetComponentsInChildren<Button>(true))
        {
            var rect = (RectTransform)button.transform;
            switch (button.name)
            {
                case "Save": Place(rect, new Vector2(.12f, .05f), new Vector2(.47f, .14f)); break;
                case "Share": Place(rect, new Vector2(.53f, .05f), new Vector2(.88f, .14f)); break;
                case "Back": Place(rect, new Vector2(.85f, .92f), new Vector2(.98f, .99f)); break;
            }
        }
    }
#endif

    private void ShowPreview()
    {
        if (previewTexture != null) Destroy(previewTexture);

        previewTexture = new Texture2D(2, 2, TextureFormat.RGB24, false);
        previewTexture.LoadImage(currentBytes);

        if (previewImage != null)
            previewImage.texture = previewTexture;

        if (previewPanel != null) previewPanel.SetActive(true);

        isPreviewOpen = true;
    }

    // ===== ผูกกับปุ่ม "Close / ย้อนกลับ" ใน Preview =====
    public void OnClickClosePreview()
    {
        if (previewPanel != null) previewPanel.SetActive(false);

        isPreviewOpen = false;

        // UI กลับมาตอนย้อนกลับจากหน้าเซฟ
        RestoreCaptureUI();
    }

    // ===== ผูกกับปุ่ม "Save" ใน Preview =====
    public void OnClickSave()
    {
        if (currentBytes == null) return;

#if UNITY_EDITOR
        SaveInEditor();
#elif UNITY_STANDALONE_WIN
        string pictures = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        string folder = Path.Combine(pictures, "When the Candle Die");
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, currentFileName), currentBytes);
        Debug.Log("Saved screenshot to " + folder);
#else
        SaveOnDevice();
#endif
    }

#if UNITY_EDITOR
    private void SaveInEditor()
    {
        string folder = Path.Combine(Application.dataPath, "../Screenshots");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        string path = Path.Combine(folder, currentFileName);
        File.WriteAllBytes(path, currentBytes);

        Debug.Log($"[Editor] บันทึกรูปที่: {path}");
    }
#else
    private async void SaveOnDevice()
    {
        NativeGallery.Permission permission = await NativeGallery.RequestPermissionAsync(
            NativeGallery.PermissionType.Write,
            NativeGallery.MediaType.Image);

        if (permission != NativeGallery.Permission.Granted)
        {
            Debug.LogWarning($"ไม่ได้รับสิทธิ์บันทึกรูป: {permission}");
            return;
        }

        NativeGallery.SaveImageToGallery(
            currentFilePath,
            gameName,
            currentFileName,
            (success, path) => Debug.Log($"[Gallery] Save: {success} | {path}"));
    }
#endif

    // ===== ผูกกับปุ่ม "Share" ใน Preview =====
    public void OnClickShare()
    {
        if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
        {
            Debug.LogWarning("ยังไม่มีรูปให้แชร์");
            return;
        }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        var helper = Path.Combine(Application.dataPath, "SharePicture.exe");
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = helper,
            Arguments = "\"" + Path.GetFullPath(currentFilePath) + "\"",
            UseShellExecute = false
        });
#else
        new NativeShare()
            .AddFile(currentFilePath)
            .SetSubject("แชร์ภาพจากเกมของฉัน!")
            .SetText("ดูภาพหน้าจอจากเกมนี้สิ!")
            .SetCallback((result, target) =>
                Debug.Log($"Share result: {result}, target: {target}"))
            .Share();
#endif
    }

    private void OnDisable()
    {
        // กัน UI ค้างซ่อน ถ้าสคริปต์ถูกปิดระหว่างอยู่หน้า Preview
        RestoreCaptureUI();
        isPreviewOpen = false;
        isCapturing = false;
    }

    private void OnDestroy()
    {
        if (previewTexture != null) Destroy(previewTexture);
    }
}