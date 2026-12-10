using System.Collections.Generic;
using CancerGame.Core;
using CancerGame.Input;
using CancerGame.Localization;
using CancerGame.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CancerGame.Minigames.MG4
{
    /// <summary>
    /// MG4: 5-Rail Vertical Mirror & Radiation Light Puzzle.
    /// Uses clear dual-handle controls: Blue handle (↕) slides vertically on rail,
    /// Yellow handle (↻) orbits around mirror to rotate angle.
    /// </summary>
    public class MirrorPuzzleManager : MonoBehaviour
    {
        [Header("Sprites")]
        [SerializeField] private Sprite mirrorBarSprite;
        [SerializeField] private Sprite circleSprite;
        [SerializeField] private Sprite roundedRectSprite;
        [SerializeField] private Sprite healthyBlockerSprite;
        [SerializeField] private Sprite cancerTargetSprite;
        [SerializeField] private Sprite emitterArrowSprite;
        [SerializeField] private Sprite blueMoveHandleSprite;
        [SerializeField] private Sprite yellowRotateHandleSprite;
        [SerializeField] private Sprite orbitRingSprite;

        [Header("HUD & Overlays")]
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private MinigameTutorialOverlay tutorialOverlay;
        [SerializeField] private GameObject resultOverlay;
        [SerializeField] private TMP_Text resultTitleText;
        [SerializeField] private TMP_Text resultDetailText;
        [SerializeField] private Button resultContinueButton;

        private const int MaxBounces = 10;
        private readonly float[] _railX = { -2.0f, -1.0f, 0.0f, 1.0f, 2.0f };
        private readonly List<MirrorRailPiece> _mirrors = new List<MirrorRailPiece>();

        private Camera _cam;
        private LineRenderer _beamLine;
        private Transform _emitterTransform;
        private Transform _targetTransform;
        private Transform _hitGlowTransform;
        private SpriteRenderer _hitGlowRenderer;

        private MirrorRailPiece _activeMirror;
        private bool _draggingRotation;
        private Vector2 _dragStartWorld;
        private float _dragStartMirrorY;

        private float _elapsed;
        private bool _waitingForTutorial = true;
        private bool _isFinished;
        private float _targetHoldTimer;

        private static readonly TutorialSlide[] FallbackSlides =
        {
            new TutorialSlide { title = "پازل ۵ آینه و نور", body = "پرتو را با کمک ۵ آینه از میان سلول‌های سبزِ سالم به سلول سرطانی پایین برسان." },
            new TutorialSlide { title = "دستگیره‌ی آبی و دستگیره‌ی زرد", body = "دستگیره‌ی آبی وسط آینه فقط آن را در ردیف خودش بالا و پایین می‌برد؛ دستگیره‌ی زرد روی دایره‌ی نقطه‌چین حول آینه می‌چرخد و جهت نور را تنظیم می‌کند." },
            new TutorialSlide { title = "قانون زمان و امتیاز", body = "هرچه سریع‌تر پرتو را به هدف برسانی امتیازت بالاتر است: زیر ۳۰ ثانیه حداکثری، ۳۰ تا ۷۰ ثانیه متوسط." }
        };

        public void WireReferences(
            Sprite mirrorBar, Sprite circle, Sprite rectSp,
            Sprite healthySp, Sprite cancerSp, Sprite arrowSp,
            Sprite blueHandle, Sprite yellowHandle, Sprite orbitRing,
            TMP_Text timeTxt, TMP_Text statTxt,
            MinigameTutorialOverlay tutOverlay,
            GameObject resOverlay, TMP_Text resTitle, TMP_Text resDetail, Button resBtn)
        {
            mirrorBarSprite = mirrorBar;
            circleSprite = circle;
            roundedRectSprite = rectSp;
            healthyBlockerSprite = healthySp;
            cancerTargetSprite = cancerSp;
            emitterArrowSprite = arrowSp;
            blueMoveHandleSprite = blueHandle;
            yellowRotateHandleSprite = yellowHandle;
            orbitRingSprite = orbitRing;
            timerText = timeTxt;
            statusText = statTxt;
            tutorialOverlay = tutOverlay;
            resultOverlay = resOverlay;
            resultTitleText = resTitle;
            resultDetailText = resDetail;
            resultContinueButton = resBtn;
        }

        private void Start()
        {
            _cam = Camera.main;
            if (resultOverlay != null) resultOverlay.SetActive(false);
            if (resultContinueButton != null) resultContinueButton.onClick.AddListener(OnContinueAfterResult);

            BuildPuzzleArena();
            BuildBeamRenderer();
            TraceAndRenderBeam();
            UpdateHud();

            if (tutorialOverlay != null)
            {
                _waitingForTutorial = true;
                tutorialOverlay.Show(MinigameId.MG4_Mirror, FallbackSlides, () => _waitingForTutorial = false);
            }
            else
            {
                _waitingForTutorial = false;
            }
        }

        private void BuildPuzzleArena()
        {
            Color railColor = new Color(0.28f, 0.36f, 0.46f, 0.48f);
            for (int i = 0; i < 5; i++)
            {
                var rail = new GameObject($"Rail_{i}");
                rail.transform.position = new Vector3(_railX[i], -0.2f, 0f);
                rail.transform.localScale = new Vector3(0.06f, 6.2f, 1f);
                var sr = rail.AddComponent<SpriteRenderer>();
                sr.sprite = roundedRectSprite;
                sr.color = railColor;
                sr.sortingOrder = 0;
            }

            var emObj = new GameObject("RadiationEmitter");
            emObj.transform.position = new Vector3(0f, 3.55f, 0f);
            emObj.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
            emObj.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
            var emSr = emObj.AddComponent<SpriteRenderer>();
            emSr.sprite = emitterArrowSprite;
            emSr.color = new Color(1f, 0.84f, 0.30f, 1f);
            emSr.sortingOrder = 4;
            _emitterTransform = emObj.transform;

            var tgtObj = new GameObject("CancerTarget");
            tgtObj.transform.position = new Vector3(1.0f, -3.75f, 0f);
            tgtObj.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
            var tgtSr = tgtObj.AddComponent<SpriteRenderer>();
            tgtSr.sprite = cancerTargetSprite;
            tgtSr.sortingOrder = 4;
            var tgtCol = tgtObj.AddComponent<CircleCollider2D>();
            tgtCol.radius = 0.48f;
            tgtObj.AddComponent<RadiationTargetTag>();
            _targetTransform = tgtObj.transform;

            Vector2[] blockerPositions =
            {
                new Vector2( 0.0f,  0.40f),
                new Vector2( 1.0f,  1.60f),
                new Vector2( 1.0f, -1.65f),
                new Vector2(-1.0f,  0.50f),
                new Vector2(-1.0f, -2.00f),
            };

            for (int i = 0; i < blockerPositions.Length; i++)
            {
                var blk = new GameObject($"HealthyBlocker_{i}");
                blk.transform.position = new Vector3(blockerPositions[i].x, blockerPositions[i].y, 0f);
                blk.transform.localScale = new Vector3(0.60f, 0.60f, 1f);
                var sr = blk.AddComponent<SpriteRenderer>();
                sr.sprite = healthyBlockerSprite;
                sr.sortingOrder = 3;
                var col = blk.AddComponent<CircleCollider2D>();
                col.radius = 0.45f;
                blk.AddComponent<HealthyBlockerTag>();
            }

            float[] startY = { 0.8f, -0.7f, 1.9f, -2.5f, -0.9f };
            float[] startAngles = { -30f, 30f, 50f, -40f, 30f };

            for (int i = 0; i < 5; i++)
            {
                var mObj = new GameObject($"MirrorRail_{i}");
                var piece = mObj.AddComponent<MirrorRailPiece>();
                piece.Init(
                    i, _railX[i], startY[i], startAngles[i],
                    mirrorBarSprite, blueMoveHandleSprite, yellowRotateHandleSprite, orbitRingSprite, roundedRectSprite);
                _mirrors.Add(piece);
            }

            var glowObj = new GameObject("BeamHitGlow");
            glowObj.transform.localScale = new Vector3(0.32f, 0.32f, 1f);
            _hitGlowRenderer = glowObj.AddComponent<SpriteRenderer>();
            _hitGlowRenderer.sprite = circleSprite;
            _hitGlowRenderer.color = new Color(1f, 0.85f, 0.35f, 0.85f);
            _hitGlowRenderer.sortingOrder = 7;
            _hitGlowTransform = glowObj.transform;
        }

        private void BuildBeamRenderer()
        {
            var lineObj = new GameObject("RadiationBeam");
            _beamLine = lineObj.AddComponent<LineRenderer>();
            _beamLine.useWorldSpace = true;
            _beamLine.startWidth = 0.09f;
            _beamLine.endWidth = 0.07f;
            _beamLine.numCapVertices = 4;
            _beamLine.numCornerVertices = 4;
            _beamLine.sortingOrder = 6;
            _beamLine.material = new Material(Shader.Find("Sprites/Default"));
            _beamLine.startColor = new Color(1f, 0.90f, 0.38f, 0.95f);
            _beamLine.endColor = new Color(1f, 0.68f, 0.22f, 0.90f);
        }

        private void Update()
        {
            if (_isFinished || _waitingForTutorial) return;

            _elapsed += Time.deltaTime;
            HandleDualHandleInput();
            bool hitTarget = TraceAndRenderBeam();

            if (hitTarget)
            {
                _targetHoldTimer += Time.deltaTime;
                if (statusText != null)
                    RtlTextMeshPro.SetPersianText(statusText, "پرتو روی تومور قفل شد!");
                if (_targetHoldTimer >= 0.35f)
                {
                    FinishMinigame();
                    return;
                }
            }
            else
            {
                _targetHoldTimer = 0f;
            }

            UpdateHud();
        }

        private void HandleDualHandleInput()
        {
            if (PointerInputHelper.WasPressedThisFrame)
            {
                Vector2 wp = PointerInputHelper.GetWorldPosition(_cam);
                _activeMirror = null;
                _draggingRotation = false;
                _dragStartWorld = wp;

                // Compare exact distance to each Yellow Rotate Handle vs Blue Move Handle
                float bestDist = 0.56f;
                foreach (var m in _mirrors)
                {
                    float yellowDist = Vector2.Distance(wp, m.YellowHandleWorldPos);
                    if (yellowDist < bestDist)
                    {
                        bestDist = yellowDist;
                        _activeMirror = m;
                        _draggingRotation = true;
                    }

                    float blueDist = Vector2.Distance(wp, m.BlueHandleWorldPos);
                    if (blueDist < bestDist)
                    {
                        bestDist = blueDist;
                        _activeMirror = m;
                        _draggingRotation = false;
                    }
                }

                if (_activeMirror != null)
                {
                    _dragStartMirrorY = _activeMirror.transform.position.y;
                    _activeMirror.SetHighlight(!_draggingRotation, _draggingRotation);
                }
            }
            else if (_activeMirror != null && PointerInputHelper.IsPressed)
            {
                Vector2 wp = PointerInputHelper.GetWorldPosition(_cam);
                if (_draggingRotation)
                {
                    _activeMirror.SetAngleFromPointer(wp);
                }
                else
                {
                    float deltaY = wp.y - _dragStartWorld.y;
                    _activeMirror.SetVerticalPosition(_dragStartMirrorY + deltaY);
                }
            }
            else if (_activeMirror != null && PointerInputHelper.WasReleasedThisFrame)
            {
                _activeMirror.SetHighlight(false, false);
                _activeMirror = null;
                _draggingRotation = false;
            }
        }

        private bool TraceAndRenderBeam()
        {
            Physics2D.SyncTransforms();
            var points = new List<Vector3>(MaxBounces + 2);
            Vector2 origin = (Vector2)_emitterTransform.position + Vector2.down * 0.30f;
            Vector2 dir = Vector2.down;
            points.Add(new Vector3(origin.x, origin.y, 0f));

            bool hitCancer = false;
            bool hitHealthy = false;
            Collider2D ignoreCollider = null;

            for (int bounce = 0; bounce < MaxBounces; bounce++)
            {
                RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, 14f);
                RaycastHit2D nearest = default;
                bool found = false;

                for (int h = 0; h < hits.Length; h++)
                {
                    if (hits[h].collider == null) continue;
                    if (hits[h].collider == ignoreCollider) continue;
                    if (hits[h].distance < 0.03f) continue;

                    if (!found || hits[h].distance < nearest.distance)
                    {
                        nearest = hits[h];
                        found = true;
                    }
                }

                if (!found)
                {
                    Vector2 endPt = origin + dir * 12f;
                    points.Add(new Vector3(endPt.x, endPt.y, 0f));
                    _hitGlowTransform.position = new Vector3(endPt.x, endPt.y, 0f);
                    break;
                }

                points.Add(new Vector3(nearest.point.x, nearest.point.y, 0f));
                _hitGlowTransform.position = new Vector3(nearest.point.x, nearest.point.y, 0f);

                if (nearest.collider.GetComponent<RadiationTargetTag>() != null)
                {
                    hitCancer = true;
                    break;
                }

                if (nearest.collider.GetComponent<HealthyBlockerTag>() != null)
                {
                    hitHealthy = true;
                    break;
                }

                var mirrorTag = nearest.collider.GetComponent<MirrorColliderTag>();
                if (mirrorTag != null && mirrorTag.owner != null)
                {
                    // Use exact analytic mirror surface normal (avoids thin box-edge corner artifacts)
                    float rad = mirrorTag.owner.AngleDegrees * Mathf.Deg2Rad;
                    Vector2 normal = new Vector2(-Mathf.Sin(rad), Mathf.Cos(rad));
                    if (Vector2.Dot(dir, normal) > 0f) normal = -normal;
                    dir = Vector2.Reflect(dir, normal).normalized;
                    origin = nearest.point + dir * 0.03f;
                    ignoreCollider = nearest.collider;
                }
                else
                {
                    break;
                }
            }

            _beamLine.positionCount = points.Count;
            _beamLine.SetPositions(points.ToArray());

            if (_hitGlowRenderer != null)
            {
                _hitGlowRenderer.color = hitCancer
                    ? new Color(0.35f, 0.98f, 0.55f, 1f)
                    : (hitHealthy ? new Color(0.98f, 0.45f, 0.25f, 0.95f) : new Color(1f, 0.88f, 0.45f, 0.65f));
            }

            if (!hitCancer && statusText != null)
            {
                RtlTextMeshPro.SetPersianText(statusText, hitHealthy
                    ? "پرتو به بافت سالم برخورد کرد؛ مسیر را عوض کن"
                    : "دستگیره‌ی آبی: بالا و پایین در ردیف | دستگیره‌ی زرد: چرخش جهت آینه");
            }

            return hitCancer;
        }

        private void UpdateHud()
        {
            if (timerText != null)
            {
                int mins = Mathf.FloorToInt(_elapsed / 60f);
                int secs = Mathf.FloorToInt(_elapsed % 60f);
                RtlTextMeshPro.SetPersianText(timerText, $"زمان: {mins:00}:{secs:00}");
            }
        }

        private void FinishMinigame()
        {
            if (_isFinished) return;
            _isFinished = true;

            int score = MinigameScoring.CalculateMG4Score(_elapsed);
            ImpactTier tier = MinigameScoring.EvaluateMG4(_elapsed);
            string tierLabel = MinigameScoring.GetTierPersianLabel(tier);

            if (resultTitleText != null)
                RtlTextMeshPro.SetPersianText(resultTitleText, "پرتو به تومور رسید!");
            if (resultDetailText != null)
                RtlTextMeshPro.SetPersianText(resultDetailText, $"زمان حل: {_elapsed:0.0} ثانیه\nامتیاز: {score} | {tierLabel}");
            if (resultOverlay != null)
                resultOverlay.SetActive(true);
        }

        private void OnContinueAfterResult()
        {
            int score = MinigameScoring.CalculateMG4Score(_elapsed);
            ImpactTier tier = MinigameScoring.EvaluateMG4(_elapsed);
            if (GameManager.Instance != null && GameManager.Instance.State.activeCancer != null)
            {
                GameManager.Instance.CompleteMinigame(MinigameId.MG4_Mirror, score, tier);
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    public class RadiationTargetTag : MonoBehaviour { }
    public class HealthyBlockerTag : MonoBehaviour { }
}
