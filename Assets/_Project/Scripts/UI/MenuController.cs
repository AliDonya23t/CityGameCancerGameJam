using System.Collections;
using CancerGame.Core;
using CancerGame.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CancerGame.UI
{
    public class MenuController : MonoBehaviour
    {
        private static bool _introShownThisSession;

        [Header("Panels")]
        [SerializeField] private GameObject introSplashPanel;
        [SerializeField] private Image introProgressBar;
        [SerializeField] private float introDurationSeconds = 5.0f;

        [SerializeField] private GameObject titlePanel;
        [SerializeField] private GameObject cancerSelectPanel;
        [SerializeField] private GameObject cancerBriefPanel;

        [Header("Title Controls")]
        [SerializeField] private Button startButton;

        [Header("Cancer Select Buttons")]
        [SerializeField] private Button lungButton;
        [SerializeField] private Button colonButton;
        [SerializeField] private Button leukemiaButton;

        [Header("Cancer Brief Elements")]
        [SerializeField] private TMP_Text briefTitleText;
        [SerializeField] private TMP_Text briefBodyText;
        [SerializeField] private Image briefAccentBar;
        [SerializeField] private Button briefBackButton;
        [SerializeField] private Button briefConfirmButton;

        private CancerType _selectedCancer = CancerType.Lung;

        public void WireReferences(
            GameObject introP, Image introBar,
            GameObject titleP, GameObject selectP, GameObject briefP,
            Button startBtn, Button lungBtn, Button colonBtn, Button leukemiaBtn,
            TMP_Text bTitle, TMP_Text bBody, Image bAccent, Button bBack, Button bConfirm)
        {
            introSplashPanel = introP;
            introProgressBar = introBar;
            titlePanel = titleP;
            cancerSelectPanel = selectP;
            cancerBriefPanel = briefP;
            startButton = startBtn;
            lungButton = lungBtn;
            colonButton = colonBtn;
            leukemiaButton = leukemiaBtn;
            briefTitleText = bTitle;
            briefBodyText = bBody;
            briefAccentBar = bAccent;
            briefBackButton = bBack;
            briefConfirmButton = bConfirm;
        }

        private void Start()
        {
            if (startButton != null) startButton.onClick.AddListener(ShowCancerSelect);
            if (lungButton != null) lungButton.onClick.AddListener(() => SelectCancer(CancerType.Lung));
            if (colonButton != null) colonButton.onClick.AddListener(() => SelectCancer(CancerType.Colon));
            if (leukemiaButton != null) leukemiaButton.onClick.AddListener(() => SelectCancer(CancerType.Leukemia));
            if (briefBackButton != null) briefBackButton.onClick.AddListener(ShowCancerSelect);
            if (briefConfirmButton != null) briefConfirmButton.onClick.AddListener(ConfirmSelectedCancer);

            if (!_introShownThisSession && introSplashPanel != null)
            {
                _introShownThisSession = true;
                StartCoroutine(ShowIntroSplashRoutine());
            }
            else
            {
                ShowTitle();
            }
        }

        private IEnumerator ShowIntroSplashRoutine()
        {
            if (introSplashPanel != null) introSplashPanel.SetActive(true);
            if (titlePanel != null) titlePanel.SetActive(false);
            if (cancerSelectPanel != null) cancerSelectPanel.SetActive(false);
            if (cancerBriefPanel != null) cancerBriefPanel.SetActive(false);

            float elapsed = 0f;
            while (elapsed < introDurationSeconds)
            {
                elapsed += Time.deltaTime;
                if (introProgressBar != null)
                {
                    introProgressBar.fillAmount = Mathf.Clamp01(elapsed / introDurationSeconds);
                }
                yield return null;
            }

            ShowTitle();
        }

        public void ShowTitle()
        {
            if (introSplashPanel != null) introSplashPanel.SetActive(false);
            if (titlePanel != null) titlePanel.SetActive(true);
            if (cancerSelectPanel != null) cancerSelectPanel.SetActive(false);
            if (cancerBriefPanel != null) cancerBriefPanel.SetActive(false);
        }

        public void ShowCancerSelect()
        {
            if (introSplashPanel != null) introSplashPanel.SetActive(false);
            if (titlePanel != null) titlePanel.SetActive(false);
            if (cancerSelectPanel != null) cancerSelectPanel.SetActive(true);
            if (cancerBriefPanel != null) cancerBriefPanel.SetActive(false);
        }

        private void SelectCancer(CancerType type)
        {
            _selectedCancer = type;
            CancerProfileSO profile = GameManager.Instance != null ? GameManager.Instance.GetProfile(type) : null;

            if (profile != null)
            {
                if (briefTitleText != null) RtlTextMeshPro.SetPersianText(briefTitleText, profile.displayTitle);
                if (briefBodyText != null) RtlTextMeshPro.SetPersianText(briefBodyText, profile.briefInfo);
                if (briefAccentBar != null) briefAccentBar.color = profile.accentColor;
            }

            if (introSplashPanel != null) introSplashPanel.SetActive(false);
            if (titlePanel != null) titlePanel.SetActive(false);
            if (cancerSelectPanel != null) cancerSelectPanel.SetActive(false);
            if (cancerBriefPanel != null) cancerBriefPanel.SetActive(true);
        }

        private void ConfirmSelectedCancer()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartCancerRun(_selectedCancer);
            }
        }
    }
}
