using CancerGame.Core;
using CancerGame.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CancerGame.UI
{
    public class MenuController : MonoBehaviour
    {
        [Header("Panels")]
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
            GameObject titleP, GameObject selectP, GameObject briefP,
            Button startBtn, Button lungBtn, Button colonBtn, Button leukemiaBtn,
            TMP_Text bTitle, TMP_Text bBody, Image bAccent, Button bBack, Button bConfirm)
        {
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

            ShowTitle();
        }

        public void ShowTitle()
        {
            if (titlePanel != null) titlePanel.SetActive(true);
            if (cancerSelectPanel != null) cancerSelectPanel.SetActive(false);
            if (cancerBriefPanel != null) cancerBriefPanel.SetActive(false);
        }

        public void ShowCancerSelect()
        {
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
