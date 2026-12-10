using System.Collections.Generic;
using CancerGame.Core;
using CancerGame.Localization;
using CancerGame.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Minigames.MG3
{
    /// <summary>
    /// MG3: 30-Cell Sorting (10 White, 10 Smooth Red, 10 Bubbly Cancer Red) into 3 jars.
    /// Time-based score: 0s -> 36,000, 3600s -> 100.
    /// Tiers: <=35s Max, 35..75s Medium, >75s Weak.
    /// </summary>
    public class CellSortManager : MonoBehaviour
    {
        [Header("Sprites")]
        [SerializeField] private Sprite whiteCellSprite;
        [SerializeField] private Sprite healthyRedSprite;
        [SerializeField] private Sprite cancerBubblySprite;

        [Header("Arena & Jars")]
        [SerializeField] private Canvas rootCanvas;
        [SerializeField] private RectTransform cellSpawnContainer;
        [SerializeField] private RectTransform[] jarRects = new RectTransform[3];
        [SerializeField] private TMP_Text[] jarCountTexts = new TMP_Text[3];

        [Header("HUD")]
        [SerializeField] private TMP_Text remainingText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text liveScoreText;

        [Header("Tutorial & Result Modal")]
        [SerializeField] private MinigameTutorialOverlay tutorialOverlay;
        [SerializeField] private GameObject resultOverlay;
        [SerializeField] private TMP_Text resultTitleText;
        [SerializeField] private TMP_Text resultDetailText;
        [SerializeField] private Button resultContinueButton;

        private const int CellsPerCategory = 10;
        private const int TotalCells = CellsPerCategory * 3;

        private readonly int[] _sortedPerJar = new int[3];
        private readonly float[] _jarShakeTimers = new float[3];
        private readonly Vector2[] _jarBasePositions = new Vector2[3];

        private int _remaining = TotalCells;
        private float _elapsed;
        public bool IsWaitingForTutorial { get; private set; } = true;
        public bool IsFinished { get; private set; }

        private static readonly TutorialSlide[] FallbackSlides =
        {
            new TutorialSlide { title = "آشنایی با دارودرمانی ۲", body = "در این مرحله ۳۰ سلول مختلف در سینی وجود دارد که باید آن‌ها را در ۳ شیشه‌ی پایین تفکیک کنی." },
            new TutorialSlide { title = "شناخت ۳ نوع سلول", body = "گلبول سفید، گلبول قرمز سالم (صاف) و سلول سرطانی حباب‌دار؛ هر سلول را با انگشت یا ماوس به شیشه‌ی هم‌شکل خودش بکش." },
            new TutorialSlide { title = "امتیاز بر اساس سرعت", body = "شیشه‌ی اشتباه باخت ندارد و سلول برمی‌گردد؛ زیر ۳۵ ثانیه تأثیر حداکثری و ۳۵ تا ۷۵ ثانیه متوسط است." }
        };

        public void WireReferences(
            Sprite whiteSp, Sprite redSp, Sprite cancerSp,
            Canvas canvas, RectTransform spawnArea, RectTransform[] jars, TMP_Text[] jarCounts,
            TMP_Text remTxt, TMP_Text timeTxt, TMP_Text scoreTxt,
            MinigameTutorialOverlay tutOverlay,
            GameObject resOverlay, TMP_Text resTitle, TMP_Text resDetail, Button resBtn)
        {
            whiteCellSprite = whiteSp;
            healthyRedSprite = redSp;
            cancerBubblySprite = cancerSp;
            rootCanvas = canvas;
            cellSpawnContainer = spawnArea;
            jarRects = jars;
            jarCountTexts = jarCounts;
            remainingText = remTxt;
            timerText = timeTxt;
            liveScoreText = scoreTxt;
            tutorialOverlay = tutOverlay;
            resultOverlay = resOverlay;
            resultTitleText = resTitle;
            resultDetailText = resDetail;
            resultContinueButton = resBtn;
        }

        private void Start()
        {
            if (resultOverlay != null) resultOverlay.SetActive(false);
            if (resultContinueButton != null) resultContinueButton.onClick.AddListener(OnContinueAfterResult);

            for (int i = 0; i < 3; i++)
            {
                if (jarRects != null && i < jarRects.Length && jarRects[i] != null)
                    _jarBasePositions[i] = jarRects[i].anchoredPosition;
            }

            SpawnThirtyCells();
            UpdateHud();
            UpdateJarLabels();

            if (tutorialOverlay != null)
            {
                IsWaitingForTutorial = true;
                tutorialOverlay.Show(MinigameId.MG3_CellSort, FallbackSlides, () => IsWaitingForTutorial = false);
            }
            else
            {
                IsWaitingForTutorial = false;
            }
        }

        private void SpawnThirtyCells()
        {
            if (cellSpawnContainer == null) return;

            // Build shuffled list of 30 categories (10 each)
            var categories = new List<SortCellCategory>(TotalCells);
            for (int i = 0; i < CellsPerCategory; i++)
            {
                categories.Add(SortCellCategory.WhiteBlood);
                categories.Add(SortCellCategory.HealthyRed);
                categories.Add(SortCellCategory.CancerBubbly);
            }
            for (int i = categories.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (categories[i], categories[j]) = (categories[j], categories[i]);
            }

            // Place in 5 cols x 6 rows with organic jitter inside the container so every cell is clearly grabbable
            Rect r = cellSpawnContainer.rect;
            float width = Mathf.Max(700f, r.width);
            float height = Mathf.Max(800f, r.height);

            const int cols = 5;
            const int rows = 6;
            float padX = 95f;
            float padY = 95f;
            float usableW = Mathf.Max(200f, width - padX * 2f);
            float usableH = Mathf.Max(200f, height - padY * 2f);

            for (int idx = 0; idx < TotalCells; idx++)
            {
                int col = idx % cols;
                int row = idx / cols;

                float nx = (cols > 1) ? (col / (float)(cols - 1)) : 0.5f;
                float ny = (rows > 1) ? (row / (float)(rows - 1)) : 0.5f;

                float x = -usableW * 0.5f + nx * usableW + Random.Range(-32f, 32f);
                float y = usableH * 0.5f - ny * usableH + Random.Range(-28f, 28f);

                SortCellCategory cat = categories[idx];
                CreateCellUi(idx, cat, new Vector2(x, y));
            }
        }

        private void CreateCellUi(int index, SortCellCategory cat, Vector2 pos)
        {
            var obj = new GameObject($"Cell_{index}_{cat}", typeof(RectTransform), typeof(Image), typeof(DraggableSortCell));
            obj.transform.SetParent(cellSpawnContainer, false);

            var rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(118f, 118f);

            var img = obj.GetComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = true;
            switch (cat)
            {
                case SortCellCategory.WhiteBlood: img.sprite = whiteCellSprite; break;
                case SortCellCategory.HealthyRed: img.sprite = healthyRedSprite; break;
                case SortCellCategory.CancerBubbly: img.sprite = cancerBubblySprite; break;
            }

            var drag = obj.GetComponent<DraggableSortCell>();
            drag.Init(this, cat, pos, rootCanvas);
        }

        private void Update()
        {
            // Jar feedback shake animation
            for (int i = 0; i < 3; i++)
            {
                if (_jarShakeTimers[i] > 0f && jarRects[i] != null)
                {
                    _jarShakeTimers[i] -= Time.deltaTime;
                    float offset = _jarShakeTimers[i] > 0f ? Mathf.Sin(_jarShakeTimers[i] * 55f) * 14f : 0f;
                    jarRects[i].anchoredPosition = _jarBasePositions[i] + new Vector2(offset, 0f);
                }
            }

            if (IsFinished || IsWaitingForTutorial) return;

            _elapsed += Time.deltaTime;
            UpdateHud();
        }

        public bool TryDropCell(DraggableSortCell cell, Vector2 screenPos, Camera eventCamera)
        {
            if (IsFinished || IsWaitingForTutorial || cell == null) return false;

            for (int i = 0; i < 3; i++)
            {
                if (jarRects[i] == null) continue;
                if (RectTransformUtility.RectangleContainsScreenPoint(jarRects[i], screenPos, eventCamera))
                {
                    if ((int)cell.category == i)
                    {
                        _sortedPerJar[i]++;
                        _remaining--;
                        Destroy(cell.gameObject);
                        UpdateJarLabels();
                        UpdateHud();

                        if (_remaining <= 0)
                        {
                            FinishMinigame();
                        }
                        return true;
                    }
                    else
                    {
                        // Wrong jar -> gentle shake, cell bounces back (no game over)
                        _jarShakeTimers[i] = 0.24f;
                        return false;
                    }
                }
            }

            return false;
        }

        private void UpdateJarLabels()
        {
            for (int i = 0; i < 3; i++)
            {
                if (jarCountTexts != null && i < jarCountTexts.Length && jarCountTexts[i] != null)
                {
                    RtlTextMeshPro.SetPersianText(jarCountTexts[i], $"{_sortedPerJar[i]} از {CellsPerCategory}");
                }
            }
        }

        private void UpdateHud()
        {
            if (remainingText != null)
                RtlTextMeshPro.SetPersianText(remainingText, $"باقیمانده: {_remaining}");

            if (timerText != null)
            {
                int mins = Mathf.FloorToInt(_elapsed / 60f);
                int secs = Mathf.FloorToInt(_elapsed % 60f);
                RtlTextMeshPro.SetPersianText(timerText, $"زمان: {mins:00}:{secs:00}");
            }

            if (liveScoreText != null)
            {
                int projected = MinigameScoring.CalculateMG3Score(_elapsed);
                RtlTextMeshPro.SetPersianText(liveScoreText, $"امتیاز فعلی: {projected}");
            }
        }

        private void FinishMinigame()
        {
            if (IsFinished) return;
            IsFinished = true;

            int finalScore = MinigameScoring.CalculateMG3Score(_elapsed);
            ImpactTier tier = MinigameScoring.EvaluateMG3(_elapsed);
            string tierLabel = MinigameScoring.GetTierPersianLabel(tier);

            if (resultTitleText != null)
                RtlTextMeshPro.SetPersianText(resultTitleText, "پایان تفکیک سلولی (دارودرمانی ۲)");
            if (resultDetailText != null)
                RtlTextMeshPro.SetPersianText(resultDetailText, $"زمان اتمام: {_elapsed:0.0} ثانیه\nامتیاز نهایی: {finalScore} | {tierLabel}");
            if (resultOverlay != null)
                resultOverlay.SetActive(true);
        }

        private void OnContinueAfterResult()
        {
            int finalScore = MinigameScoring.CalculateMG3Score(_elapsed);
            ImpactTier tier = MinigameScoring.EvaluateMG3(_elapsed);
            if (GameManager.Instance != null && GameManager.Instance.State.activeCancer != null)
            {
                GameManager.Instance.CompleteMinigame(MinigameId.MG3_CellSort, finalScore, tier);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
