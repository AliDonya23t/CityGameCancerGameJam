using System.Collections.Generic;
using CancerGame.Core;
using CancerGame.Input;
using CancerGame.Localization;
using CancerGame.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Minigames.MG1
{
    /// <summary>
    /// MG1: Vertical River-Raid-inspired Pill minigame inside a blood vessel / lumen.
    /// Features horizontal touch drag steering, auto-fire, fuel drain + capsules, 2 hearts,
    /// and cancer-cell scoring (+10 each; Weak <150, Medium 150-299, Max 300+).
    /// </summary>
    public class PillRiverManager : MonoBehaviour
    {
        [Header("Sprites")]
        [SerializeField] private Sprite pillSprite;
        [SerializeField] private Sprite cancerCellSprite;
        [SerializeField] private Sprite healthyCellSprite;
        [SerializeField] private Sprite fuelCapsuleSprite;
        [SerializeField] private Sprite circleSprite;
        [SerializeField] private Sprite wallSprite;

        [Header("HUD References")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text heartsText;
        [SerializeField] private Image fuelFillBar;
        [SerializeField] private MinigameTutorialOverlay tutorialOverlay;
        [SerializeField] private GameObject resultOverlay;
        [SerializeField] private TMP_Text resultTitleText;
        [SerializeField] private TMP_Text resultDetailText;
        [SerializeField] private Button resultContinueButton;

        [Header("Gameplay Tuning")]
        [SerializeField] private float scrollSpeed = 3.3f;
        [SerializeField] private float fireInterval = 0.24f;
        [SerializeField] private float fuelDrainPerSecond = 5.0f;
        [SerializeField] private float fuelPickupAmount = 25f;
        [SerializeField] private float maxDurationSeconds = 50f;
        [SerializeField] private float invulnerabilityDuration = 1.2f;

        private Camera _cam;
        private GameObject _playerObj;
        private SpriteRenderer _playerSr;

        private readonly List<Transform> _leftWalls = new List<Transform>();
        private readonly List<Transform> _rightWalls = new List<Transform>();
        private const int WallSliceCount = 14;
        private float _wallSliceHeight;
        private float _worldHalfWidth = 2.8f;
        private float _distanceScrolled;

        private int _score;
        private int _hearts = 2;
        private float _fuel = 100f;
        private float _elapsed;
        private float _fireTimer;
        private float _spawnTimer;
        private float _fuelSpawnTimer = 4.2f;
        private float _invulnTimer;
        private bool _waitingForTutorial = true;
        private bool _isFinished;
        private bool _isColonMode;
        private float _targetPlayerX;

        private static readonly TutorialSlide[] FallbackSlides =
        {
            new TutorialSlide { title = "آشنایی با مینی‌گیم قرص", body = "مثل یک قرص وارد رگ یا بافت می‌شوی تا سلول‌های سرطانی باقی‌مانده را پاک‌سازی کنی." },
            new TutorialSlide { title = "کنترل و سوخت", body = "با کشیدن انگشت یا ماوس به چپ و راست حرکت کن؛ شلیک خودکار است. کپسول‌های زرد سوخت را جمع کن." },
            new TutorialSlide { title = "جان و امتیاز", body = "۲ جان داری؛ از دیواره و سلول سبز پرهیز کن. هر سلول سرطانی ۱۰ امتیاز دارد (۱۵۰ متوسط، ۳۰۰+ حداکثری)." }
        };

        public void WireReferences(
            Sprite pill, Sprite cancer, Sprite healthy, Sprite fuel, Sprite circle, Sprite wall,
            TMP_Text scoreTxt, TMP_Text heartsTxt, Image fuelFill,
            MinigameTutorialOverlay tutOverlay,
            GameObject resOverlay, TMP_Text resTitle, TMP_Text resDetail, Button resBtn)
        {
            pillSprite = pill;
            cancerCellSprite = cancer;
            healthyCellSprite = healthy;
            fuelCapsuleSprite = fuel;
            circleSprite = circle;
            wallSprite = wall;
            scoreText = scoreTxt;
            heartsText = heartsTxt;
            fuelFillBar = fuelFill;
            tutorialOverlay = tutOverlay;
            resultOverlay = resOverlay;
            resultTitleText = resTitle;
            resultDetailText = resDetail;
            resultContinueButton = resBtn;
        }

        private void Start()
        {
            _cam = Camera.main;
            if (_cam != null)
            {
                _worldHalfWidth = Mathf.Max(2.4f, _cam.orthographicSize * _cam.aspect);
            }

            _isColonMode = GameManager.Instance != null
                && GameManager.Instance.State.activeCancer != null
                && GameManager.Instance.State.activeCancer.cancerType == CancerType.Colon;

            if (resultOverlay != null) resultOverlay.SetActive(false);
            if (resultContinueButton != null) resultContinueButton.onClick.AddListener(OnContinueAfterResult);

            BuildWalls();
            SpawnPlayer();
            UpdateHud();

            if (tutorialOverlay != null)
            {
                _waitingForTutorial = true;
                tutorialOverlay.Show(MinigameId.MG1_Pill, FallbackSlides, () => _waitingForTutorial = false);
            }
            else
            {
                _waitingForTutorial = false;
            }
        }

        private void BuildWalls()
        {
            _wallSliceHeight = 12f / (WallSliceCount - 2);
            Color wallColor = _isColonMode
                ? new Color(0.48f, 0.24f, 0.24f, 1f)
                : new Color(0.42f, 0.16f, 0.22f, 1f);

            for (int i = 0; i < WallSliceCount; i++)
            {
                float y = -6f + i * _wallSliceHeight;
                Transform lw = CreateWallPiece($"LeftWall_{i}", wallColor);
                Transform rw = CreateWallPiece($"RightWall_{i}", wallColor);
                PositionWallPair(lw, rw, y, i * 0.45f);
                _leftWalls.Add(lw);
                _rightWalls.Add(rw);
            }
        }

        private Transform CreateWallPiece(string objName, Color col)
        {
            var obj = new GameObject(objName);
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = wallSprite != null ? wallSprite : circleSprite;
            sr.color = col;
            sr.sortingOrder = 1;
            return obj.transform;
        }

        private void GetCorridorAtPhase(float phase, out float center, out float halfCorridor)
        {
            float baseHalf = _isColonMode ? 1.85f : 1.65f;
            float widthWave = Mathf.Sin(phase * 0.65f) * 0.25f;
            halfCorridor = Mathf.Clamp(baseHalf + widthWave, 1.30f, Mathf.Min(2.15f, _worldHalfWidth - 0.35f));
            float maxShift = Mathf.Clamp(_worldHalfWidth - halfCorridor - 0.35f, 0.20f, 0.75f);
            center = Mathf.Sin(phase * 0.42f) * maxShift;
        }

        private void PositionWallPair(Transform lw, Transform rw, float y, float phase)
        {
            GetCorridorAtPhase(phase, out float center, out float halfCorridor);
            float leftEdge = center - halfCorridor;
            float rightEdge = center + halfCorridor;

            float wallVisualWidth = 10f;
            lw.position = new Vector3(leftEdge - wallVisualWidth * 0.5f, y, 0f);
            lw.localScale = new Vector3(wallVisualWidth, _wallSliceHeight * 1.12f, 1f);

            rw.position = new Vector3(rightEdge + wallVisualWidth * 0.5f, y, 0f);
            rw.localScale = new Vector3(wallVisualWidth, _wallSliceHeight * 1.12f, 1f);
        }

        private void SpawnPlayer()
        {
            float startY = -3.1f;
            float startPhase = (startY + 6f) * 0.45f / _wallSliceHeight;
            GetCorridorAtPhase(startPhase, out float startCenter, out _);
            _targetPlayerX = startCenter;
            _invulnTimer = 0.8f;

            _playerObj = new GameObject("PlayerPill");
            _playerObj.transform.position = new Vector3(startCenter, startY, 0f);
            _playerObj.transform.localScale = new Vector3(0.45f, 0.45f, 1f);

            _playerSr = _playerObj.AddComponent<SpriteRenderer>();
            _playerSr.sprite = pillSprite;
            _playerSr.sortingOrder = 5;

            var col = _playerObj.AddComponent<CapsuleCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.7f, 1.1f);

            var rb = _playerObj.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;

            var relay = _playerObj.AddComponent<PillPlayerTriggerRelay>();
            relay.Init(this);
        }

        private void Update()
        {
            if (_isFinished || _waitingForTutorial) return;

            float dt = Time.deltaTime;
            _elapsed += dt;
            _distanceScrolled += scrollSpeed * dt;

            // Fuel drain
            _fuel = Mathf.Max(0f, _fuel - fuelDrainPerSecond * dt);
            if (_fuel <= 0f || _elapsed >= maxDurationSeconds)
            {
                FinishMinigame();
                return;
            }

            // Player horizontal drag steering (New Input System Pointer)
            if (PointerInputHelper.IsPressed)
            {
                Vector3 wp = PointerInputHelper.GetWorldPosition(_cam);
                _targetPlayerX = Mathf.Clamp(wp.x, -_worldHalfWidth + 0.35f, _worldHalfWidth - 0.35f);
            }

            Vector3 pPos = _playerObj.transform.position;
            pPos.x = Mathf.Lerp(pPos.x, _targetPlayerX, 15f * dt);
            _playerObj.transform.position = pPos;

            // Check corridor wall collision gently
            float playerPhase = (_distanceScrolled + (pPos.y + 6f)) * 0.45f / _wallSliceHeight;
            GetCorridorAtPhase(playerPhase, out float corrCenter, out float corrHalf);
            if (Mathf.Abs(pPos.x - corrCenter) > corrHalf - 0.24f)
            {
                TakeHit(corrCenter);
            }

            // Invulnerability blink
            if (_invulnTimer > 0f)
            {
                _invulnTimer -= dt;
                if (_playerSr != null)
                {
                    float alpha = (_invulnTimer > 0f && Mathf.FloorToInt(_invulnTimer * 12f) % 2 == 0) ? 0.35f : 1f;
                    _playerSr.color = new Color(1f, 1f, 1f, alpha);
                }
            }

            // Scroll walls
            ScrollWalls(dt);

            // Auto-fire upward
            _fireTimer -= dt;
            if (_fireTimer <= 0f)
            {
                _fireTimer = fireInterval;
                FireBullet();
            }

            // Spawn cancer & healthy cells
            _spawnTimer -= dt;
            if (_spawnTimer <= 0f)
            {
                _spawnTimer = Random.Range(0.55f, 0.85f);
                SpawnWaveEntity();
            }

            // Spawn fuel capsules periodically
            _fuelSpawnTimer -= dt;
            if (_fuelSpawnTimer <= 0f)
            {
                _fuelSpawnTimer = Random.Range(4.8f, 6.2f);
                SpawnFuelCapsule();
            }

            UpdateHud();
        }

        private void ScrollWalls(float dt)
        {
            float topMostY = -6f;
            for (int i = 0; i < WallSliceCount; i++)
            {
                if (_leftWalls[i].position.y > topMostY)
                    topMostY = _leftWalls[i].position.y;
            }

            for (int i = 0; i < WallSliceCount; i++)
            {
                Vector3 lp = _leftWalls[i].position;
                Vector3 rp = _rightWalls[i].position;
                lp.y -= scrollSpeed * dt;
                rp.y -= scrollSpeed * dt;

                if (lp.y < -6.5f)
                {
                    topMostY += _wallSliceHeight;
                    float phase = (_distanceScrolled + (topMostY + 6f)) * 0.45f / _wallSliceHeight;
                    PositionWallPair(_leftWalls[i], _rightWalls[i], topMostY, phase);
                }
                else
                {
                    _leftWalls[i].position = lp;
                    _rightWalls[i].position = rp;
                }
            }
        }

        private void FireBullet()
        {
            var bulletObj = new GameObject("PillBullet");
            bulletObj.transform.position = _playerObj.transform.position + new Vector3(0f, 0.55f, 0f);
            float scale = _isColonMode ? 0.24f : 0.18f;
            bulletObj.transform.localScale = new Vector3(scale, scale * 1.6f, 1f);

            var sr = bulletObj.AddComponent<SpriteRenderer>();
            sr.sprite = circleSprite;
            sr.color = new Color(0.62f, 0.94f, 1f, 1f);
            sr.sortingOrder = 4;

            var col = bulletObj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;

            var rb = bulletObj.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;

            var bullet = bulletObj.AddComponent<PillBullet>();
            bullet.Init(this, 12.5f);
        }

        private void SpawnWaveEntity()
        {
            float topY = 5.6f;
            float phase = (_distanceScrolled + (topY + 6f)) * 0.45f / _wallSliceHeight;
            GetCorridorAtPhase(phase, out float center, out float halfCorridor);

            float safeSpan = Mathf.Max(0.4f, halfCorridor - 0.55f);
            float x = center + Random.Range(-safeSpan, safeSpan);
            bool isCancer = Random.value < 0.72f;

            SpawnEntity(isCancer ? PillEntityKind.CancerCell : PillEntityKind.HealthyCell, x, topY);
        }

        private void SpawnFuelCapsule()
        {
            float topY = 5.6f;
            float phase = (_distanceScrolled + (topY + 6f)) * 0.45f / _wallSliceHeight;
            GetCorridorAtPhase(phase, out float center, out float halfCorridor);
            float x = center + Random.Range(-halfCorridor * 0.45f, halfCorridor * 0.45f);
            SpawnEntity(PillEntityKind.FuelCapsule, x, topY);
        }

        private void SpawnEntity(PillEntityKind kind, float x, float y)
        {
            var obj = new GameObject(kind.ToString());
            obj.transform.position = new Vector3(x, y, 0f);

            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 3;

            float scale = 0.52f;
            float sway = 0f;
            switch (kind)
            {
                case PillEntityKind.CancerCell:
                    sr.sprite = cancerCellSprite;
                    scale = 0.55f;
                    sway = 0.22f;
                    break;
                case PillEntityKind.HealthyCell:
                    sr.sprite = healthyCellSprite;
                    scale = 0.48f;
                    sway = 0.10f;
                    break;
                case PillEntityKind.FuelCapsule:
                    sr.sprite = fuelCapsuleSprite;
                    scale = 0.50f;
                    break;
            }
            obj.transform.localScale = new Vector3(scale, scale, 1f);

            var col = obj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.42f;

            var entity = obj.AddComponent<PillMovingEntity>();
            entity.Init(kind, scrollSpeed * 0.92f, sway);
        }

        public void OnCancerCellDestroyed(PillMovingEntity entity)
        {
            if (_isFinished || entity == null) return;
            _score += 10;
            Destroy(entity.gameObject);
            UpdateHud();
        }

        public void OnPlayerTouchedEntity(PillMovingEntity entity)
        {
            if (_isFinished || entity == null) return;

            if (entity.kind == PillEntityKind.FuelCapsule)
            {
                _fuel = Mathf.Min(100f, _fuel + fuelPickupAmount);
                Destroy(entity.gameObject);
                UpdateHud();
            }
            else if (entity.kind == PillEntityKind.CancerCell)
            {
                // Direct pill contact absorbs the cancer cell
                _score += 10;
                Destroy(entity.gameObject);
                UpdateHud();
            }
            else if (entity.kind == PillEntityKind.HealthyCell)
            {
                Destroy(entity.gameObject);
                TakeHit(0f);
            }
        }

        private void TakeHit(float recenterX)
        {
            if (_invulnTimer > 0f || _isFinished) return;

            _hearts--;
            _invulnTimer = invulnerabilityDuration;
            _targetPlayerX = recenterX;
            UpdateHud();

            if (_hearts <= 0)
            {
                FinishMinigame();
            }
        }

        private void UpdateHud()
        {
            if (scoreText != null)
                RtlTextMeshPro.SetPersianText(scoreText, $"امتیاز: {_score}");

            if (heartsText != null)
                RtlTextMeshPro.SetPersianText(heartsText, $"جان: {Mathf.Max(0, _hearts)}");

            if (fuelFillBar != null)
            {
                fuelFillBar.fillAmount = Mathf.Clamp01(_fuel / 100f);
                fuelFillBar.color = _fuel > 30f
                    ? new Color(0.95f, 0.74f, 0.22f, 1f)
                    : new Color(0.88f, 0.34f, 0.28f, 1f);
            }
        }

        private void FinishMinigame()
        {
            if (_isFinished) return;
            _isFinished = true;

            ImpactTier tier = MinigameScoring.EvaluateMG1(_score);
            string tierLabel = MinigameScoring.GetTierPersianLabel(tier);

            if (resultTitleText != null)
                RtlTextMeshPro.SetPersianText(resultTitleText, "پایان دوره‌ی قرص");
            if (resultDetailText != null)
                RtlTextMeshPro.SetPersianText(resultDetailText, $"امتیاز نهایی: {_score}\nنتیجه‌ی درمان: {tierLabel}");
            if (resultOverlay != null)
                resultOverlay.SetActive(true);
        }

        private void OnContinueAfterResult()
        {
            ImpactTier tier = MinigameScoring.EvaluateMG1(_score);
            if (GameManager.Instance != null && GameManager.Instance.State.activeCancer != null)
            {
                GameManager.Instance.CompleteMinigame(MinigameId.MG1_Pill, _score, tier);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    public class PillPlayerTriggerRelay : MonoBehaviour
    {
        private PillRiverManager _mgr;
        public void Init(PillRiverManager mgr) => _mgr = mgr;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var entity = other.GetComponent<PillMovingEntity>();
            if (entity != null)
            {
                _mgr?.OnPlayerTouchedEntity(entity);
            }
        }
    }
}
