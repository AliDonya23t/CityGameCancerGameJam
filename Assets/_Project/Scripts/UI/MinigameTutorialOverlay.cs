using System;
using CancerGame.Core;
using CancerGame.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CancerGame.UI
{
    /// <summary>
    /// Reusable pre-minigame slide tutorial modal.
    /// Automatically opens on minigame start with Next, Back, and Skip controls.
    /// </summary>
    public class MinigameTutorialOverlay : MonoBehaviour
    {
        [SerializeField] private TMP_Text slideCounterText;
        [SerializeField] private TMP_Text slideTitleText;
        [SerializeField] private TMP_Text slideBodyText;
        [SerializeField] private GameObject visualRowObj;
        [SerializeField] private Button prevButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private TMP_Text nextButtonLabel;
        [SerializeField] private Button skipButton;

        private TutorialSlide[] _slides;
        private int _index;
        private Action _onCompleted;
        private bool _wiredListeners;

        public void WireReferences(
            TMP_Text counterTxt, TMP_Text titleTxt, TMP_Text bodyTxt, GameObject visualRow,
            Button prevBtn, Button nextBtn, TMP_Text nextLbl, Button skipBtn)
        {
            slideCounterText = counterTxt;
            slideTitleText = titleTxt;
            slideBodyText = bodyTxt;
            visualRowObj = visualRow;
            prevButton = prevBtn;
            nextButton = nextBtn;
            nextButtonLabel = nextLbl;
            skipButton = skipBtn;
        }

        public void Show(MinigameId id, TutorialSlide[] fallbackSlides, Action onCompleted)
        {
            _onCompleted = onCompleted;

            TreatmentBriefSO brief = GameManager.Instance != null ? GameManager.Instance.GetBrief(id) : null;
            if (brief != null && brief.tutorialSlides != null && brief.tutorialSlides.Length > 0)
            {
                _slides = brief.tutorialSlides;
            }
            else
            {
                _slides = fallbackSlides;
            }

            if (_slides == null || _slides.Length == 0)
            {
                gameObject.SetActive(false);
                _onCompleted?.Invoke();
                return;
            }

            if (!_wiredListeners)
            {
                _wiredListeners = true;
                if (prevButton != null) prevButton.onClick.AddListener(OnPrevClicked);
                if (nextButton != null) nextButton.onClick.AddListener(OnNextClicked);
                if (skipButton != null) skipButton.onClick.AddListener(FinishTutorial);
            }

            _index = 0;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            RenderCurrentSlide();
        }

        private void RenderCurrentSlide()
        {
            TutorialSlide slide = _slides[_index];
            int total = _slides.Length;

            if (slideCounterText != null)
                RtlTextMeshPro.SetPersianText(slideCounterText, $"آموزش {_index + 1} از {total}");

            if (slideTitleText != null)
                RtlTextMeshPro.SetPersianText(slideTitleText, slide.title);

            if (slideBodyText != null)
                RtlTextMeshPro.SetPersianText(slideBodyText, slide.body);

            // Show optional dual-handle visual helper on slide 2 (index 1) when present
            if (visualRowObj != null)
                visualRowObj.SetActive(_index == 1);

            if (prevButton != null)
                prevButton.gameObject.SetActive(_index > 0);

            if (nextButtonLabel != null)
                RtlTextMeshPro.SetPersianText(nextButtonLabel, _index >= total - 1 ? "شروع بازی" : "صفحه‌ی بعد");
        }

        private void OnPrevClicked()
        {
            if (_index > 0)
            {
                _index--;
                RenderCurrentSlide();
            }
        }

        private void OnNextClicked()
        {
            if (_index + 1 < _slides.Length)
            {
                _index++;
                RenderCurrentSlide();
            }
            else
            {
                FinishTutorial();
            }
        }

        private void FinishTutorial()
        {
            gameObject.SetActive(false);
            var cb = _onCompleted;
            _onCompleted = null;
            cb?.Invoke();
        }
    }
}
