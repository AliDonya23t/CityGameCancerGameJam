using UnityEngine;

namespace CancerGame.Input
{
    /// <summary>
    /// Enforces a clean centered 9:16 portrait camera viewport on wide Windows desktop windows
    /// while remaining full-bleed on native portrait mobile screens.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PortraitAspectEnforcer : MonoBehaviour
    {
        [SerializeField] private float targetAspect = 9f / 16f;

        private Camera _cam;
        private int _lastW;
        private int _lastH;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            ApplyAspect();
        }

        private void Update()
        {
            if (Screen.width != _lastW || Screen.height != _lastH)
            {
                ApplyAspect();
            }
        }

        private void ApplyAspect()
        {
            if (_cam == null || Screen.width <= 0 || Screen.height <= 0) return;

            _lastW = Screen.width;
            _lastH = Screen.height;

            float windowAspect = Screen.width / (float)Screen.height;
            // On portrait phones (e.g. 9:16, 9:19.5, 9:20), fill full screen naturally
            if (windowAspect <= targetAspect + 0.04f)
            {
                _cam.rect = new Rect(0f, 0f, 1f, 1f);
                return;
            }

            // On landscape desktop windows, pillarbox to exact 9:16 portrait in center
            float scaleWidth = targetAspect / windowAspect;
            float marginX = (1f - scaleWidth) * 0.5f;
            _cam.rect = new Rect(marginX, 0f, scaleWidth, 1f);
        }
    }
}
