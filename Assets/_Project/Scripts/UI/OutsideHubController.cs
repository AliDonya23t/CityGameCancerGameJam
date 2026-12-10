using CancerGame.Core;
using CancerGame.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CancerGame.UI
{
    public class OutsideHubController : MonoBehaviour
    {
        [Header("Top HUD")]
        [SerializeField] private TMP_Text cancerTitleText;
        [SerializeField] private TMP_Text turnBadgeText;
        [SerializeField] private DiseaseBatteryView batteryView;

        [Header("Dialogue & Feedback")]
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private GameObject lastOutcomeBadge;
        [SerializeField] private TMP_Text lastOutcomeText;

        [Header("Center Character")]
        [SerializeField] private Image characterImage;
        [SerializeField] private TMP_Text sideEffectStageText;

        [Header("Bottom Actions")]
        [SerializeField] private Button continueTreatmentButton;
        [SerializeField] private TMP_Text continueButtonLabel;
        [SerializeField] private Button menuButton;

        [Header("Treatment Brief Modal")]
        [SerializeField] private GameObject treatmentModal;
        [SerializeField] private TMP_Text modalTitleText;
        [SerializeField] private TMP_Text modalBodyText;
        [SerializeField] private TMP_Text modalControlHintText;
        [SerializeField] private Image modalAccentBar;
        [SerializeField] private Button modalEnterMinigameButton;
        [SerializeField] private Button modalCloseButton;

        [Header("Fallback Simulator (Only If Scene Not In Build Settings)")]
        [SerializeField] private GameObject sandboxSimPanel;
        [SerializeField] private Button simWeakButton;
        [SerializeField] private Button simMediumButton;
        [SerializeField] private Button simMaxButton;

        [Header("Cycle End Monitoring Modal")]
        [SerializeField] private GameObject cycleEndModal;
        [SerializeField] private TMP_Text endDialogueText;
        [SerializeField] private TMP_Text endNoteText;
        [SerializeField] private Button endReturnMenuButton;
        [SerializeField] private Button endQuitButton;

        private static readonly string[] StageLabels =
        {
            "وضعیت ظاهری: بدون عوارض ظاهری",
            "وضعیت ظاهری: رنگ‌پریدگی",
            "وضعیت ظاهری: ریزش مو",
            "وضعیت ظاهری: کچلی کامل"
        };

        public void WireReferences(
            TMP_Text cTitle, TMP_Text tBadge, DiseaseBatteryView bat,
            TMP_Text dlg, GameObject outBadge, TMP_Text outTxt,
            Image charImg, TMP_Text stageTxt,
            Button contBtn, TMP_Text contLbl, Button mBtn,
            GameObject tModal, TMP_Text mTitle, TMP_Text mBody, TMP_Text mHint, Image mAccent,
            Button mEnter, Button mClose,
            GameObject simPanel, Button sWeak, Button sMed, Button sMax,
            GameObject endModal, TMP_Text eDlg, TMP_Text eNote, Button eBack, Button eQuit)
        {
            cancerTitleText = cTitle;
            turnBadgeText = tBadge;
            batteryView = bat;
            dialogueText = dlg;
            lastOutcomeBadge = outBadge;
            lastOutcomeText = outTxt;
            characterImage = charImg;
            sideEffectStageText = stageTxt;
            continueTreatmentButton = contBtn;
            continueButtonLabel = contLbl;
            menuButton = mBtn;
            treatmentModal = tModal;
            modalTitleText = mTitle;
            modalBodyText = mBody;
            modalControlHintText = mHint;
            modalAccentBar = mAccent;
            modalEnterMinigameButton = mEnter;
            modalCloseButton = mClose;
            sandboxSimPanel = simPanel;
            simWeakButton = sWeak;
            simMediumButton = sMed;
            simMaxButton = sMax;
            cycleEndModal = endModal;
            endDialogueText = eDlg;
            endNoteText = eNote;
            endReturnMenuButton = eBack;
            endQuitButton = eQuit;
        }

        private void Start()
        {
            if (continueTreatmentButton != null) continueTreatmentButton.onClick.AddListener(OnContinueClicked);
            if (menuButton != null) menuButton.onClick.AddListener(OnReturnMenu);
            if (modalEnterMinigameButton != null) modalEnterMinigameButton.onClick.AddListener(OnEnterMinigame);
            if (modalCloseButton != null) modalCloseButton.onClick.AddListener(HideModals);
            if (simWeakButton != null) simWeakButton.onClick.AddListener(() => OnSimulateResult(ImpactTier.Weak, 80));
            if (simMediumButton != null) simMediumButton.onClick.AddListener(() => OnSimulateResult(ImpactTier.Medium, 200));
            if (simMaxButton != null) simMaxButton.onClick.AddListener(() => OnSimulateResult(ImpactTier.Max, 360));
            if (endReturnMenuButton != null) endReturnMenuButton.onClick.AddListener(OnReturnMenu);
            if (endQuitButton != null) endQuitButton.onClick.AddListener(OnQuitApp);

            HideModals();
            RefreshView();
        }

        public void RefreshView()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State.activeCancer == null)
            {
                return;
            }

            GameState st = gm.State;
            CancerProfileSO profile = st.activeCancer;
            int spriteIdx = st.GetCharacterSpriteIndex();

            if (cancerTitleText != null)
                RtlTextMeshPro.SetPersianText(cancerTitleText, profile.displayTitle);

            if (turnBadgeText != null)
                RtlTextMeshPro.SetPersianText(turnBadgeText, st.turnCount == 0 ? "آغاز دوره" : $"نوبت {st.turnCount}");

            if (batteryView != null)
                batteryView.UpdateLevel(st.diseaseLevel);

            if (characterImage != null)
            {
                Sprite sp = gm.GetCurrentCharacterSprite();
                if (sp != null) characterImage.sprite = sp;
            }

            if (sideEffectStageText != null)
            {
                string stageLabel = StageLabels[Mathf.Clamp(spriteIdx, 0, StageLabels.Length - 1)];
                RtlTextMeshPro.SetPersianText(sideEffectStageText, $"{stageLabel} (عوارض: {st.sideEffectValue:0.0} از ۱۰)");
            }

            bool completed = st.IsCourseCompleted();
            string currentDialogue = completed
                ? profile.endCycleDialogue
                : (!string.IsNullOrEmpty(st.currentDialogue) ? st.currentDialogue : profile.endCycleDialogue);
            if (dialogueText != null)
                RtlTextMeshPro.SetPersianText(dialogueText, currentDialogue);

            if (lastOutcomeBadge != null)
            {
                lastOutcomeBadge.SetActive(st.hasLastResult);
                if (st.hasLastResult && lastOutcomeText != null)
                {
                    string tierLabel = MinigameScoring.GetTierPersianLabel(st.lastImpactTier);
                    string deltaStr = st.lastDiseaseDelta < 0
                        ? $"بیماری {Mathf.Abs(st.lastDiseaseDelta)} سطح کمتر شد"
                        : (st.lastDiseaseDelta > 0 ? $"بیماری {st.lastDiseaseDelta} سطح پیشروی کرد" : "سطح بیماری ثابت ماند");
                    RtlTextMeshPro.SetPersianText(lastOutcomeText, $"{tierLabel} | امتیاز: {st.lastScore} | {deltaStr}");
                }
            }

            if (continueButtonLabel != null)
            {
                RtlTextMeshPro.SetPersianText(continueButtonLabel, completed ? "مشاهده‌ی نتیجه‌ی پایش" : "ادامه‌ی درمان");
            }
        }

        private void OnContinueClicked()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.State.activeCancer == null) return;

            if (gm.State.IsCourseCompleted())
            {
                ShowCycleEndModal(gm.State.activeCancer);
                return;
            }

            MinigameId nextId = gm.PeekNextScheduledMinigame();
            TreatmentBriefSO brief = gm.GetBrief(nextId);

            if (brief != null)
            {
                if (modalTitleText != null) RtlTextMeshPro.SetPersianText(modalTitleText, brief.treatmentTitle);
                if (modalBodyText != null) RtlTextMeshPro.SetPersianText(modalBodyText, brief.briefDescription);
                if (modalControlHintText != null) RtlTextMeshPro.SetPersianText(modalControlHintText, $"راهنما: {brief.controlHint}");
                if (modalAccentBar != null) modalAccentBar.color = brief.accentColor;
            }

            string sceneName = SceneNames.GetMinigameScene(nextId);
            bool sceneReady = Application.CanStreamedLevelBeLoaded(sceneName);

            if (modalEnterMinigameButton != null) modalEnterMinigameButton.gameObject.SetActive(sceneReady);
            if (sandboxSimPanel != null) sandboxSimPanel.SetActive(!sceneReady);
            if (treatmentModal != null) treatmentModal.SetActive(true);
        }

        private void OnEnterMinigame()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LaunchNextMinigame();
            }
        }

        private void OnSimulateResult(ImpactTier tier, int score)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SimulateMinigameResultInHub(tier, score);
            }
            HideModals();
            RefreshView();
        }

        private void ShowCycleEndModal(CancerProfileSO profile)
        {
            if (endDialogueText != null) RtlTextMeshPro.SetPersianText(endDialogueText, profile.endCycleDialogue);
            if (endNoteText != null) RtlTextMeshPro.SetPersianText(endNoteText, profile.endCycleNote);
            if (cycleEndModal != null) cycleEndModal.SetActive(true);
        }

        private void HideModals()
        {
            if (treatmentModal != null) treatmentModal.SetActive(false);
            if (cycleEndModal != null) cycleEndModal.SetActive(false);
        }

        private void OnReturnMenu()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToMainMenu();
            }
        }

        private void OnQuitApp()
        {
            Application.Quit();
        }
    }
}
