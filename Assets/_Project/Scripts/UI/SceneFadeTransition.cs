using System.Collections;
using CancerGame.Audio;
using CancerGame.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.UI
{
    /// <summary>
    /// Smooth warm-cream fade overlay subscribed to GameManager.OnSceneLoadRequested.
    /// </summary>
    public class SceneFadeTransition : MonoBehaviour
    {
        [SerializeField] private float fadeDuration = 0.24f;
        private Image _fadeImage;
        private bool _isTransitioning;

        private void Awake()
        {
            var canvasObj = new GameObject("FadeOverlayCanvas");
            canvasObj.transform.SetParent(transform, false);
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;

            var imgObj = new GameObject("FadeImage", typeof(RectTransform), typeof(Image));
            imgObj.transform.SetParent(canvasObj.transform, false);
            var rt = imgObj.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            _fadeImage = imgObj.GetComponent<Image>();
            _fadeImage.color = new Color(0.968f, 0.957f, 0.933f, 0f);
            _fadeImage.raycastTarget = false;
        }

        private void OnEnable()
        {
            var gm = GetComponent<GameManager>();
            if (gm != null) gm.OnSceneLoadRequested += HandleSceneLoad;
        }

        private void OnDisable()
        {
            var gm = GetComponent<GameManager>();
            if (gm != null) gm.OnSceneLoadRequested -= HandleSceneLoad;
        }

        private void HandleSceneLoad(string sceneName)
        {
            if (_isTransitioning) return;
            AudioManager.Instance?.PlayPositiveChime();
            StartCoroutine(FadeAndLoadRoutine(sceneName));
        }

        private IEnumerator FadeAndLoadRoutine(string sceneName)
        {
            _isTransitioning = true;
            _fadeImage.raycastTarget = true;

            yield return FadeRoutine(0f, 1f);
            SceneManager.LoadScene(sceneName);
            yield return null;
            yield return FadeRoutine(1f, 0f);

            _fadeImage.raycastTarget = false;
            _isTransitioning = false;
        }

        private IEnumerator FadeRoutine(float fromAlpha, float toAlpha)
        {
            float t = 0f;
            Color c = _fadeImage.color;
            while (t < fadeDuration)
            {
                t += Time.unscaledDeltaTime;
                c.a = Mathf.Lerp(fromAlpha, toAlpha, Mathf.Clamp01(t / fadeDuration));
                _fadeImage.color = c;
                yield return null;
            }
            c.a = toAlpha;
            _fadeImage.color = c;
        }
    }
}
