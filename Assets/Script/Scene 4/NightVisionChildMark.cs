using UnityEngine;
using UnityEngine.UI;

namespace Solution
{
    public class NightVisionChildMark : MonoBehaviour
    {
        [SerializeField] private CameraSlot cameraSlot;
        [SerializeField] private RectTransform fingerMark;
        [SerializeField] private GameObject picConnector;
        [SerializeField] private Image zoomBoardSource;

        private CanvasGroup canvasGroup;
        private Image markImage;
        private Image picImage;
        private RectTransform anchorTransform;
        private Camera worldCam;
        private GameObject overlayObj;
        private bool isInitialized;

        private void Awake()
        {
            if (cameraSlot == null)
                cameraSlot = FindFirstObjectByType<CameraSlot>();
            if (fingerMark == null)
                fingerMark = GetComponent<RectTransform>();
        }

        private void OnEnable()
        {
            if (!isInitialized)
                SetupOverlay();
        }

        private void SetupOverlay()
        {
            if (isInitialized || fingerMark == null || fingerMark.parent == null) return;

            canvasGroup = fingerMark.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = fingerMark.gameObject.AddComponent<CanvasGroup>();

            markImage = fingerMark.GetComponent<Image>();
            if (picConnector != null)
                picImage = picConnector.GetComponent<Image>();

            Canvas parentCanvas = fingerMark.GetComponentInParent<Canvas>();
            worldCam = parentCanvas != null && parentCanvas.worldCamera != null
                ? parentCanvas.worldCamera
                : Camera.main;

            GameObject anchorObj = new GameObject(fingerMark.name + "_Anchor", typeof(RectTransform));
            anchorObj.transform.SetParent(fingerMark.parent, false);
            anchorTransform = anchorObj.GetComponent<RectTransform>();
            anchorTransform.anchorMin = fingerMark.anchorMin;
            anchorTransform.anchorMax = fingerMark.anchorMax;
            anchorTransform.pivot = fingerMark.pivot;
            anchorTransform.anchoredPosition = fingerMark.anchoredPosition;
            anchorTransform.sizeDelta = fingerMark.sizeDelta;
            anchorTransform.localRotation = fingerMark.localRotation;
            anchorTransform.localScale = fingerMark.localScale;

            overlayObj = new GameObject("GoldMarkOverlayCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            Canvas overlayCanvas = overlayObj.GetComponent<Canvas>();
            overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            overlayCanvas.sortingOrder = -2;

            if (parentCanvas != null && parentCanvas.TryGetComponent<CanvasScaler>(out var srcScaler))
            {
                CanvasScaler dstScaler = overlayObj.GetComponent<CanvasScaler>();
                dstScaler.uiScaleMode = srcScaler.uiScaleMode;
                dstScaler.referenceResolution = srcScaler.referenceResolution;
                dstScaler.screenMatchMode = srcScaler.screenMatchMode;
                dstScaler.matchWidthOrHeight = srcScaler.matchWidthOrHeight;
            }

            Vector3 savedScale = fingerMark.localScale;
            fingerMark.SetParent(overlayObj.transform, false);
            fingerMark.localScale = savedScale;

            if (markImage != null)
            {
                markImage.color = Color.white;
                markImage.raycastTarget = false;
            }

            isInitialized = true;
            UpdateVisibility();
        }

        private void LateUpdate()
        {
            if (isInitialized)
                UpdateVisibility();
        }

        private void UpdateVisibility()
        {
            if (cameraSlot == null || canvasGroup == null || anchorTransform == null) return;

            bool isPicActive = picConnector != null
                ? picConnector.activeInHierarchy
                : (anchorTransform.parent != null && anchorTransform.parent.gameObject.activeInHierarchy);

            bool isZoomedBoard = zoomBoardSource == null || zoomBoardSource.sprite == null ||
                (picImage != null && picImage.sprite == zoomBoardSource.sprite);

            bool shouldShow = isPicActive && isZoomedBoard;
            float opacity = cameraSlot.NightVisionOpacity;

            canvasGroup.alpha = shouldShow ? opacity : 0f;
            canvasGroup.blocksRaycasts = false;

            if (shouldShow && opacity > 0.001f)
            {
                Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(worldCam, anchorTransform.position);
                fingerMark.position = new Vector3(screenPos.x, screenPos.y, 0f);
                fingerMark.rotation = anchorTransform.rotation;
            }
        }

        private void OnDestroy()
        {
            if (overlayObj != null)
                Destroy(overlayObj);
        }
    }
}