using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Solution
{
    public sealed class BoardClueDissolve : MonoBehaviour
    {
        private Material ink;

        internal static void Play(Image slot)
        {
            var copy = new GameObject("Dissolving board clue", typeof(RectTransform), typeof(Image));
            var image = copy.GetComponent<Image>();
            var rect = image.rectTransform;
            rect.SetParent(slot.rectTransform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            image.sprite = slot.sprite;
            image.color = slot.color;
            image.preserveAspect = true;
            image.raycastTarget = false;
            var effect = copy.AddComponent<BoardClueDissolve>();
            effect.ink = new Material(Resources.Load<Shader>("PaperDissolve"));
            image.material = effect.ink;
            effect.StartCoroutine(effect.Fade());
        }

        private IEnumerator Fade()
        {
            const float duration = .95f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                ink.SetFloat("_Progress", Mathf.SmoothStep(0, 1, elapsed / duration));
                yield return null;
            }
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (ink) Destroy(ink);
        }
    }
}
