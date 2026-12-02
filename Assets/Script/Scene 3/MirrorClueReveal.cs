using UnityEngine;
using UnityEngine.Playables;

namespace Solution
{
    [RequireComponent(typeof(PlayableDirector))]
    public sealed class MirrorClueReveal : MonoBehaviour
    {
        private bool hasStarted;

        private void OnEnable()
        {
            var timeline = GetComponent<PlayableDirector>();
            timeline.Play();
            if (hasStarted)
            {
                // Stay just inside the last clip so both the writing and powder keep their final pose.
                timeline.time = System.Math.Max(0, timeline.duration - 0.0001);
                timeline.Evaluate();
                timeline.Pause();
            }
            hasStarted = true;
        }
    }
}
