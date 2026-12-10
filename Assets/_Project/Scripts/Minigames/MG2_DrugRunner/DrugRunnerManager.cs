using System.Collections.Generic;
using CancerGame.Core;
using CancerGame.Input;
using CancerGame.Localization;
using CancerGame.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Minigames.MG2
{
    /// <summary>
    /// MG2: Endless 3-Lane Drug Runner with continuously escalating speed.
    /// Swipe left/right or tap left/right half to switch lanes.
    /// Thresholds: <30 obstacles Weak, 30..59 Medium, 60+ Max.
    /// </summary>
    public class DrugRunnerManager : MonoBehaviour
    {
        [Header("Sprites")]
        [SerializeField] private Sprite playerSprite;
        [SerializeField] private Sprite obstacleSprite;
        [SerializeField] private Sprite roundedRectSprite;

        [Header("HUD")]
        [SerializeField] private TMP_Text obstaclesText;
        [SerializeField] private TMP_Text speedText;
        [SerializeField] private TMP_Text tierProgressText;
        [SerializeField] private MinigameTutorialOverlay tutorialOverlay;
        [SerializeField] private GameObject resultOverlay;
        [SerializeField] private TMP_Text resultTitleText;
        [SerializeField] private TMP_Text resultDetailText;
        [SerializeField] private Button resultContinueButton;

        [Header("Tuning")]
        [SerializeField] private float baseSpeed = 5.0f;
        [SerializeField] private float laneSwitchDuration = 0.11f;
        [SerializeField] private float playerY = -3.1f;

        private readonly float[] _laneX = { -1.55f, 0f, 1.55f };
        private readonly List<RunnerObstacleRow> _rows = new List<RunnerObstacleRow>();
        private readonly List<Transform> _dashLines = new List<Transform>();

        private Transform _playerTransform;
        private int _currentLane = 1;
        private float _laneAnimStartX;
        private float _laneAnimTimer = 1f;

        private int _obstaclesPassed;
        private float _currentSpeed;
        private float _distanceSinceLastRow;
        private bool _waitingForTutorial = true;
        private bool _isFinished;

        private static readonly TutorialSlide[] FallbackSlides =
        {
            new TutorialSlide { title = "آشنایی با دارودرمانی ۱", body = "در ۳ مسیر موازی به جلو حرکت کن و از میان موانع عبور کن؛ سرعت به مرور بیشتر می‌شود." },
            new TutorialSlide { title = "نحوه‌ی تغییر مسیر", body = "روی موبایل با کشیدن یا لمس چپ و راست، و روی ویندوز با کلیک یا کلیدهای جهت‌نما لاین عوض کن." },
            new TutorialSlide { title = "حد نصاب امتیاز", body = "رد کردن ۳۰ مانع حد نصاب متوسط و ۶۰ مانع به بالا تأثیر حداکثری درمان است." }
        };

        // Touch swipe/tap tracking
        private bool _pointerDown;
        private Vector2 _pointerDownPos;
        private bool _swipeConsumed;
        private const float SwipeThresholdPx = 38f;

        public void WireReferences(
            Sprite playerSp, Sprite obstacleSp, Sprite rectSp,
            TMP_Text obsTxt, TMP_Text spdTxt, TMP_Text progTxt,
            MinigameTutorialOverlay tutOverlay,
            GameObject resOverlay, TMP_Text resTitle, TMP_Text resDetail, Button resBtn)
        {
            playerSprite = playerSp;
            obstacleSprite = obstacleSp;
            roundedRectSprite = rectSp;
            obstaclesText = obsTxt;
            speedText = spdTxt;
            tierProgressText = progTxt;
            tutorialOverlay = tutOverlay;
            resultOverlay = resOverlay;
            resultTitleText = resTitle;
            resultDetailText = resDetail;
            resultContinueButton = resBtn;
        }

        private void Start()
        {
            _currentSpeed = baseSpeed;
            if (resultOverlay != null) resultOverlay.SetActive(false);
            if (resultContinueButton != null) resultContinueButton.onClick.AddListener(OnContinueAfterResult);

            BuildLaneVisuals();
            BuildPlayer();
            UpdateHud();
            SpawnObstacleRow(5.8f);

            if (tutorialOverlay != null)
            {
                _waitingForTutorial = true;
                tutorialOverlay.Show(MinigameId.MG2_DrugRunner, FallbackSlides, () => _waitingForTutorial = false);
            }
            else
            {
                _waitingForTutorial = false;
            }
        }

        private void BuildLaneVisuals()
        {
            Color trackColor = new Color(0.14f, 0.22f, 0.30f, 1f);
            Color dividerColor = new Color(0.35f, 0.56f, 0.72f, 0.45f);

            for (int i = 0; i < 3; i++)
            {
                var laneBg = new GameObject($"LaneBg_{i}");
                laneBg.transform.position = new Vector3(_laneX[i], 0f, 0f);
                laneBg.transform.localScale = new Vector3(1.36f, 11.5f, 1f);
                var sr = laneBg.AddComponent<SpriteRenderer>();
                sr.sprite = roundedRectSprite;
                sr.color = trackColor;
                sr.sortingOrder = 0;
            }

            // Scrolling dashed lane dividers between lane 0-1 and 1-2
            float[] divX = { -0.775f, 0.775f };
            for (int d = 0; d < divX.Length; d++)
            {
                for (int k = 0; k < 8; k++)
                {
                    var dash = new GameObject($"Dash_{d}_{k}");
                    dash.transform.position = new Vector3(divX[d], -5.5f + k * 1.6f, 0f);
                    dash.transform.localScale = new Vector3(0.06f, 0.65f, 1f);
                    var sr = dash.AddComponent<SpriteRenderer>();
                    sr.sprite = roundedRectSprite;
                    sr.color = dividerColor;
                    sr.sortingOrder = 1;
                    _dashLines.Add(dash.transform);
                }
            }
        }

        private void BuildPlayer()
        {
            var obj = new GameObject("DrugCarrier");
            obj.transform.position = new Vector3(_laneX[_currentLane], playerY, 0f);
            obj.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = playerSprite;
            sr.color = new Color(0.58f, 0.94f, 1f, 1f);
            sr.sortingOrder = 5;
            _playerTransform = obj.transform;
            _laneAnimStartX = _laneX[_currentLane];
        }

        private void Update()
        {
            if (_isFinished || _waitingForTutorial) return;

            float dt = Time.deltaTime;
            HandleInput();
            UpdatePlayerLaneAnimation(dt);
            UpdateSpeed();
            ScrollDashLines(dt);
            UpdateRows(dt);
        }

        private void HandleInput()
        {
            // Touch / Mouse pointer input via New Input System
            if (PointerInputHelper.WasPressedThisFrame)
            {
                _pointerDown = true;
                _swipeConsumed = false;
                _pointerDownPos = PointerInputHelper.ScreenPosition;
            }
            else if (_pointerDown && PointerInputHelper.IsPressed && !_swipeConsumed)
            {
                Vector2 delta = PointerInputHelper.ScreenPosition - _pointerDownPos;
                if (Mathf.Abs(delta.x) >= SwipeThresholdPx)
                {
                    ShiftLane(delta.x > 0f ? 1 : -1);
                    _swipeConsumed = true;
                }
            }
            else if (_pointerDown && PointerInputHelper.WasReleasedThisFrame)
            {
                if (!_swipeConsumed)
                {
                    // Clean tap on left or right half of portrait screen
                    float tapX = PointerInputHelper.ScreenPosition.x;
                    ShiftLane(tapX < Screen.width * 0.5f ? -1 : 1);
                }
                _pointerDown = false;
            }

            // Optional keyboard support in Unity Editor
            if (Keyboard.current != null)
            {
                if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)
                    ShiftLane(-1);
                else if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
                    ShiftLane(1);
            }
        }

        private void ShiftLane(int delta)
        {
            int nextLane = Mathf.Clamp(_currentLane + delta, 0, 2);
            if (nextLane == _currentLane) return;

            _laneAnimStartX = _playerTransform.position.x;
            _currentLane = nextLane;
            _laneAnimTimer = 0f;
        }

        private void UpdatePlayerLaneAnimation(float dt)
        {
            if (_laneAnimTimer < laneSwitchDuration)
            {
                _laneAnimTimer += dt;
                float t = Mathf.Clamp01(_laneAnimTimer / laneSwitchDuration);
                float smooth = t * t * (3f - 2f * t);
                Vector3 pos = _playerTransform.position;
                pos.x = Mathf.Lerp(_laneAnimStartX, _laneX[_currentLane], smooth);
                _playerTransform.position = pos;
            }
        }

        private void UpdateSpeed()
        {
            if (_obstaclesPassed <= 50)
            {
                _currentSpeed = baseSpeed + _obstaclesPassed * 0.12f;
            }
            else
            {
                _currentSpeed = (baseSpeed + 50f * 0.12f) + (_obstaclesPassed - 50) * 0.24f;
            }
        }

        private void ScrollDashLines(float dt)
        {
            for (int i = 0; i < _dashLines.Count; i++)
            {
                Vector3 p = _dashLines[i].position;
                p.y -= _currentSpeed * dt;
                if (p.y < -6.2f) p.y += 12.8f;
                _dashLines[i].position = p;
            }
        }

        private void UpdateRows(float dt)
        {
            _distanceSinceLastRow += _currentSpeed * dt;
            float spacing = Mathf.Clamp(_currentSpeed * 0.44f, 2.7f, 4.6f);
            if (_distanceSinceLastRow >= spacing)
            {
                _distanceSinceLastRow = 0f;
                SpawnObstacleRow(5.9f);
            }

            for (int i = _rows.Count - 1; i >= 0; i--)
            {
                RunnerObstacleRow row = _rows[i];
                row.MoveDown(_currentSpeed, dt);

                float dy = Mathf.Abs(row.transform.position.y - playerY);
                if (dy < 0.56f && row.blockedLanes[_currentLane])
                {
                    // Verify player visual X is actually overlapping the blocked lane
                    if (Mathf.Abs(_playerTransform.position.x - _laneX[_currentLane]) < 0.58f)
                    {
                        FinishMinigame();
                        return;
                    }
                }

                if (!row.scored && row.transform.position.y < playerY - 0.60f)
                {
                    row.scored = true;
                    _obstaclesPassed++;
                    UpdateHud();
                }

                if (row.transform.position.y < -6.5f)
                {
                    Destroy(row.gameObject);
                    _rows.RemoveAt(i);
                }
            }
        }

        private void SpawnObstacleRow(float y)
        {
            var rowObj = new GameObject($"ObstacleRow_{_obstaclesPassed}");
            rowObj.transform.position = new Vector3(0f, y, 0f);
            var row = rowObj.AddComponent<RunnerObstacleRow>();

            // Guarantee at least 1 safe lane! Block 1 or 2 lanes.
            int blockCount = (_obstaclesPassed >= 8 && Random.value < 0.65f) ? 2 : 1;
            int safeLane = Random.Range(0, 3);

            if (blockCount == 2)
            {
                for (int l = 0; l < 3; l++)
                    row.blockedLanes[l] = (l != safeLane);
            }
            else
            {
                int blocked = (safeLane + Random.Range(1, 3)) % 3;
                row.blockedLanes[blocked] = true;
            }

            for (int l = 0; l < 3; l++)
            {
                if (!row.blockedLanes[l]) continue;
                var obs = new GameObject($"Obstacle_{l}");
                obs.transform.SetParent(rowObj.transform, false);
                obs.transform.localPosition = new Vector3(_laneX[l], 0f, 0f);
                obs.transform.localScale = new Vector3(0.68f, 0.68f, 1f);
                var sr = obs.AddComponent<SpriteRenderer>();
                sr.sprite = obstacleSprite;
                sr.sortingOrder = 4;
            }

            _rows.Add(row);
        }

        private void UpdateHud()
        {
            if (obstaclesText != null)
                RtlTextMeshPro.SetPersianText(obstaclesText, $"موانع ردشده: {_obstaclesPassed}");

            if (speedText != null)
                RtlTextMeshPro.SetPersianText(speedText, $"سرعت: {_currentSpeed:0.0}");

            if (tierProgressText != null)
            {
                string targetNote = _obstaclesPassed >= MinigameScoring.MG2_MaxThreshold
                    ? "حد حداکثری (۶۰+) تکمیل شد!"
                    : (_obstaclesPassed >= MinigameScoring.MG2_MediumThreshold
                        ? $"حد نصاب رد شد! هدف حداکثری: {MinigameScoring.MG2_MaxThreshold}"
                        : $"هدف حد نصاب: {MinigameScoring.MG2_MediumThreshold} مانع");
                RtlTextMeshPro.SetPersianText(tierProgressText, targetNote);
            }
        }

        private void FinishMinigame()
        {
            if (_isFinished) return;
            _isFinished = true;

            ImpactTier tier = MinigameScoring.EvaluateMG2(_obstaclesPassed);
            string tierLabel = MinigameScoring.GetTierPersianLabel(tier);
            int displayScore = _obstaclesPassed * 10;

            if (resultTitleText != null)
                RtlTextMeshPro.SetPersianText(resultTitleText, "پایان دارودرمانی ۱");
            if (resultDetailText != null)
                RtlTextMeshPro.SetPersianText(resultDetailText, $"موانع ردشده: {_obstaclesPassed} (امتیاز: {displayScore})\nنتیجه‌ی درمان: {tierLabel}");
            if (resultOverlay != null)
                resultOverlay.SetActive(true);
        }

        private void OnContinueAfterResult()
        {
            ImpactTier tier = MinigameScoring.EvaluateMG2(_obstaclesPassed);
            int displayScore = _obstaclesPassed * 10;
            if (GameManager.Instance != null && GameManager.Instance.State.activeCancer != null)
            {
                GameManager.Instance.CompleteMinigame(MinigameId.MG2_DrugRunner, displayScore, tier);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
