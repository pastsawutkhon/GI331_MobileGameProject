using UnityEngine;

namespace Solution
{
    [RequireComponent(typeof(Animation))]
    public sealed class MirrorPowderReveal : MonoBehaviour
    {
        private bool hasShownPowder;

        private void OnEnable()
        {
            var animation = GetComponent<Animation>();
            if (!hasShownPowder)
            {
                hasShownPowder = true;
                animation.Play();
                return;
            }

            animation.Stop();
            animation.clip.SampleAnimation(gameObject, animation.clip.length);
        }
    }
}
