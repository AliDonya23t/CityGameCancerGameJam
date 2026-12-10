using System.Collections;
using System.Collections.Generic;
using CancerGame.Core;
using CancerGame.Localization;
using CancerGame.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Minigames.MG5
{
    /// <summary>
    /// MG5: 6x6 4-Arrow Converging Radiation Beam Memory Game.
    /// 6 stages: Stages 1-2 (1 cell), Stages 3-4 (2 cells), Stages 5-6 (4 cells).
    /// Mistakes: 0-1 Max (2x), 2-3 Medium, 4+ Weak.
    /// </summary>
    public class BeamGridManager : MonoBehaviour
    {
        public static readonly int[] StageTargetCounts = { 1, 1, 2, 2, 4, 4 };
        private static readonly float[] StageFlashDurations = { 0.90f, 0.90f, 0.85f, 0.85f, 0.80f, 0.80f };
        private const float GapBetweenFlashes = 0.25f;

        [Header("Grid & Arrows (6x6 + 24 Arrows)")]
        [SerializeField] private Button[] gridButtons = new Button[36];
        [SerializeField] private Image[] gridCellImages = new Image[36];
        [SerializeField] private Image[] topArrows = new Image[6];
        [SerializeField] private Image[] bottomArrows = new Image[6];
        [SerializeField] private Image[] leftArrows = new Image[6];
        [SerializeField] private Image[] rightArrows = new Image[6];

        [Header("HUD & Tutorial")]
        [SerializeField] private TMP_Text stageText;
        [SerializeField] private TMP_Text mistakesText;
        [SerializeField] private TMP_Text instructionText;
        [SerializeField] private MinigameTutorialOverlay tutorialOverlay;
        [SerializeField] private GameObject resultOverlay;
        [SerializeField] private TMP_Text resultTitleText;
        [SerializeField] private TMP_Text resultDetailText;
        [SerializeField] private Button resultContinueButton;

        private static readonly Color CellIdleColor = new Color(0.16f, 0.22f, 0.30f, 1f);
        private static readonly Color CellCorrectColor = new Color(0.22f, 0.76f, 0.48f, 1f);
        private static readonly Color CellWrongColor = new Color(0.90f, 0.38f, 0.30f, 1f);
        private static readonly Color ArrowOffColor = new Color(0.28f, 0.34f, 0.42f, 0.65f);
        private static readonly Color ArrowLitColor = new Color(1.00f, 0.84f, 0.24f, 1f);

        private static readonly TutorialSlide[] FallbackSlides =
        {
            new TutorialSlide { title = "آشنایی با پرتودرمانی ۲", body = "در این مینی‌گیم پرتوها از ۴ طرف جدول ۶×۶ به یک خانه همگرا می‌شوند تا تومور دقیق هدف گرفته شود." },
            new TutorialSlide { title = "به خاطر سپردن تقاطع‌ها", body = "در هر مرحله ۴ فلش اطراف جدول (بالا، پایین، چپ، راست) برای لحظه‌ای روشن می‌شوند؛ خانه‌ی محل تقاطع آن‌ها را به ترتیب لمس کن." },
            new TutorialSlide { title = "۶ مرحله و دقت بالا", body = "تعداد خانه‌ها از ۱ به ۲ و ۴ می‌رسد. ۰ تا ۱ اشتباه تأثیر حداکثری، ۲ تا ۳ اشتباه متوسط و ۴+ ضعیف است." }
        };

        private int _currentStageIndex;
        private int _mistakes;
        private int _consecutiveStageMistakes;
        private readonly List<Vector2Int> _currentSequence = new List<Vector2Int>();
        private int _playerStepIndex;
        private bool _acceptingInput;
        private bool _isFinished;

        public void WireReferences(
            Button[] buttons, Image[] cellImgs,
            Image[] topA, Image[] botA, Image[] leftA, Image[] rightA,
            TMP_Text stgTxt, TMP_Text misTxt, TMP_Text instTxt,
            MinigameTutorialOverlay tutOverlay,
            GameObject resOverlay, TMP_Text resTitle, TMP_Text resDetail, Button resBtn)
        {
            gridButtons = buttons;
            gridCellImages = cellImgs;
            topArrows = topA;
            bottomArrows = botA;
            leftArrows = leftA;
            rightArrows = rightA;
            stageText = stgTxt;
            mistakesText = misTxt;
            instructionText = instTxt;
            tutorialOverlay = tutOverlay;
            resultOverlay = resOverlay;
            resultTitleText = resTitle;
            resultDetailText = resDetail;
            resultContinueButton = resBtn;
        }

        public static List<Vector2Int> GenerateStageSequence(int stageIndex, System.Random rng = null)
        {
            int idx = Mathf.Clamp(stageIndex, 0, StageTargetCounts.Length - 1);
            int count = StageTargetCounts[idx];
            var list = new List<Vector2Int>(count);
            var used = new HashSet<int>();

            while (list.Count < count)
            {
                int r = rng != null ? rng.Next(0, 6) : Random.Range(0, 6);
                int c = rng != null ? rng.Next(0, 6) : Random.Range(0, 6);
                int key = r * 6 + c;
                if (used.Add(key))
                {
                    list.Add(new Vector2Int(r, c));
                }
            }
            return list;
        }

        private void Start()
        {
            if (resultOverlay != null) resultOverlay.SetActive(false);
            if (resultContinueButton != null) resultContinueButton.onClick.AddListener(OnContinueAfterResult);

            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 6; c++)
                {
                    int row = r;
                    int col = c;
                    int flat = r * 6 + c;
                    if (gridButtons != null && flat < gridButtons.Length && gridButtons[flat] != null)
                    {
                        gridButtons[flat].onClick.AddListener(() => OnCellClicked(row, col));
                    }
                }
            }

            ResetAllVisuals();
            UpdateHud();

            if (tutorialOverlay != null)
            {
                tutorialOverlay.Show(MinigameId.MG5_BeamGrid, FallbackSlides, () => StartStage(0));
            }
            else
            {
                StartStage(0);
            }
        }

        private void StartStage(int stageIdx)
        {
            _currentStageIndex = stageIdx;
            _playerStepIndex = 0;
            _consecutiveStageMistakes = 0;
            _currentSequence.Clear();
            _currentSequence.AddRange(GenerateStageSequence(stageIdx));

            UpdateHud();
            StartCoroutine(PlaySequenceRoutine());
        }

        private IEnumerator PlaySequenceRoutine()
        {
            _acceptingInput = false;
            ResetAllVisuals();

            if (instructionText != null)
                RtlTextMeshPro.SetPersianText(instructionText, "به ۴ فلش روشن‌شده دقت کن و تقاطعشان را به خاطر بسپار...");

            yield return new WaitForSeconds(0.55f);

            float flashDur = StageFlashDurations[_currentStageIndex];
            for (int i = 0; i < _currentSequence.Count; i++)
            {
                Vector2Int cell = _currentSequence[i];
                SetArrowsLit(cell.x, cell.y, true);
                yield return new WaitForSeconds(flashDur);
                SetArrowsLit(cell.x, cell.y, false);
                yield return new WaitForSeconds(GapBetweenFlashes);
            }

            _acceptingInput = true;
            if (instructionText != null)
            {
                int count = _currentSequence.Count;
                string prompt = count == 1
                    ? "نوبت توئه! خانه‌ی محل تقاطع را لمس کن"
                    : $"نوبت توئه! هر {count} خانه را به ترتیب لمس کن";
                RtlTextMeshPro.SetPersianText(instructionText, prompt);
            }
        }

        private void OnCellClicked(int row, int col)
        {
            if (!_acceptingInput || _isFinished) return;
            if (_playerStepIndex >= _currentSequence.Count) return;

            Vector2Int expected = _currentSequence[_playerStepIndex];
            int flat = row * 6 + col;

            if (row == expected.x && col == expected.y)
            {
                _consecutiveStageMistakes = 0;
                if (gridCellImages[flat] != null) gridCellImages[flat].color = CellCorrectColor;
                _playerStepIndex++;

                if (_playerStepIndex >= _currentSequence.Count)
                {
                    _acceptingInput = false;
                    StartCoroutine(AdvanceStageRoutine());
                }
            }
            else
            {
                _mistakes++;
                _consecutiveStageMistakes++;
                UpdateHud();
                StartCoroutine(FlashWrongCellRoutine(flat));

                if (_consecutiveStageMistakes >= 2)
                {
                    // Replay current stage pattern automatically so player never gets stuck
                    _consecutiveStageMistakes = 0;
                    _playerStepIndex = 0;
                    StartCoroutine(PlaySequenceRoutine());
                }
            }
        }

        private IEnumerator FlashWrongCellRoutine(int flatIdx)
        {
            if (gridCellImages[flatIdx] != null)
            {
                gridCellImages[flatIdx].color = CellWrongColor;
                yield return new WaitForSeconds(0.28f);
                if (gridCellImages[flatIdx] != null && gridCellImages[flatIdx].color == CellWrongColor)
                    gridCellImages[flatIdx].color = CellIdleColor;
            }
        }

        private IEnumerator AdvanceStageRoutine()
        {
            if (instructionText != null)
                RtlTextMeshPro.SetPersianText(instructionText, "آفرین! پرتوها دقیق همگرا شدند");

            yield return new WaitForSeconds(0.55f);

            if (_currentStageIndex + 1 < StageTargetCounts.Length)
            {
                StartStage(_currentStageIndex + 1);
            }
            else
            {
                FinishMinigame();
            }
        }

        private void SetArrowsLit(int row, int col, bool lit)
        {
            Color c = lit ? ArrowLitColor : ArrowOffColor;
            if (topArrows != null && col < topArrows.Length && topArrows[col] != null) topArrows[col].color = c;
            if (bottomArrows != null && col < bottomArrows.Length && bottomArrows[col] != null) bottomArrows[col].color = c;
            if (leftArrows != null && row < leftArrows.Length && leftArrows[row] != null) leftArrows[row].color = c;
            if (rightArrows != null && row < rightArrows.Length && rightArrows[row] != null) rightArrows[row].color = c;
        }

        private void ResetAllVisuals()
        {
            if (gridCellImages != null)
            {
                for (int i = 0; i < gridCellImages.Length; i++)
                    if (gridCellImages[i] != null) gridCellImages[i].color = CellIdleColor;
            }

            for (int i = 0; i < 6; i++)
            {
                if (topArrows != null && topArrows[i] != null) topArrows[i].color = ArrowOffColor;
                if (bottomArrows != null && bottomArrows[i] != null) bottomArrows[i].color = ArrowOffColor;
                if (leftArrows != null && leftArrows[i] != null) leftArrows[i].color = ArrowOffColor;
                if (rightArrows != null && rightArrows[i] != null) rightArrows[i].color = ArrowOffColor;
            }
        }

        private void UpdateHud()
        {
            if (stageText != null)
                RtlTextMeshPro.SetPersianText(stageText, $"مرحله {_currentStageIndex + 1} از {StageTargetCounts.Length}");

            if (mistakesText != null)
                RtlTextMeshPro.SetPersianText(mistakesText, $"اشتباهات: {_mistakes}");
        }

        private void FinishMinigame()
        {
            if (_isFinished) return;
            _isFinished = true;
            _acceptingInput = false;

            int score = MinigameScoring.CalculateMG5Score(_mistakes);
            ImpactTier tier = MinigameScoring.EvaluateMG5(_mistakes);
            string tierLabel = MinigameScoring.GetTierPersianLabel(tier);

            if (resultTitleText != null)
                RtlTextMeshPro.SetPersianText(resultTitleText, "پایان پرتودرمانی ۲");
            if (resultDetailText != null)
                RtlTextMeshPro.SetPersianText(resultDetailText, $"تعداد اشتباهات: {_mistakes}\nامتیاز: {score} | {tierLabel}");
            if (resultOverlay != null)
                resultOverlay.SetActive(true);
        }

        private void OnContinueAfterResult()
        {
            int score = MinigameScoring.CalculateMG5Score(_mistakes);
            ImpactTier tier = MinigameScoring.EvaluateMG5(_mistakes);
            if (GameManager.Instance != null && GameManager.Instance.State.activeCancer != null)
            {
                GameManager.Instance.CompleteMinigame(MinigameId.MG5_BeamGrid, score, tier);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
