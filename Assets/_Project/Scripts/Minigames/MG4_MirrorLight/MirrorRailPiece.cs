using UnityEngine;

namespace CancerGame.Minigames.MG4
{
    /// <summary>
    /// Mirror with two unmistakable, non-overlapping handles:
    /// 1) Center BLUE handle (↕) stays strictly vertical — drag UP/DOWN to slide along its rail.
    /// 2) Orbiting YELLOW handle (↻) on a dashed circular ring — drag AROUND the mirror to rotate direction.
    /// </summary>
    public class MirrorRailPiece : MonoBehaviour
    {
        public int railIndex;
        public float minY = -3.05f;
        public float maxY = 2.65f;
        public float angleSnapDegrees = 10f;
        public float orbitRadius = 0.62f;

        private Transform _mirrorBody;
        private Transform _rotateArmRoot;
        private Transform _yellowRotateHandle;
        private Transform _blueMoveHandle;
        private SpriteRenderer _bodyRenderer;
        private SpriteRenderer _blueRenderer;
        private SpriteRenderer _yellowRenderer;
        private SpriteRenderer _orbitRingRenderer;

        public float AngleDegrees { get; private set; }

        public Vector2 BlueHandleWorldPos =>
            _blueMoveHandle != null ? (Vector2)_blueMoveHandle.position : (Vector2)transform.position;

        public Vector2 YellowHandleWorldPos =>
            _yellowRotateHandle != null ? (Vector2)_yellowRotateHandle.position : (Vector2)transform.position;

        public void Init(
            int index, float railX, float startY, float startAngleDeg,
            Sprite barSprite, Sprite blueMoveSprite, Sprite yellowRotateSprite, Sprite orbitRingSprite, Sprite rectSprite)
        {
            railIndex = index;
            transform.position = new Vector3(railX, Mathf.Clamp(startY, minY, maxY), 0f);

            // 1. Subtle dashed circular orbit ring (does not rotate) clearly communicating yellow handle's orbit
            var ringObj = new GameObject("OrbitRing");
            ringObj.transform.SetParent(transform, false);
            ringObj.transform.localScale = Vector3.one * (orbitRadius * 1.15f);
            _orbitRingRenderer = ringObj.AddComponent<SpriteRenderer>();
            _orbitRingRenderer.sprite = orbitRingSprite;
            _orbitRingRenderer.color = new Color(1f, 0.88f, 0.45f, 0.50f);
            _orbitRingRenderer.sortingOrder = 2;

            // 2. Mirror reflective bar (rotates with AngleDegrees)
            var bodyObj = new GameObject("MirrorBody");
            bodyObj.transform.SetParent(transform, false);
            _mirrorBody = bodyObj.transform;

            _bodyRenderer = bodyObj.AddComponent<SpriteRenderer>();
            _bodyRenderer.sprite = barSprite;
            _bodyRenderer.sortingOrder = 5;
            bodyObj.transform.localScale = new Vector3(0.86f, 0.46f, 1f);

            var col = bodyObj.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2.05f, 0.36f);
            var tagComp = bodyObj.AddComponent<MirrorColliderTag>();
            tagComp.owner = this;

            // 3. Rotating arm + Yellow orbit handle (rotates around mirror center)
            var armRoot = new GameObject("RotateArmRoot");
            armRoot.transform.SetParent(transform, false);
            _rotateArmRoot = armRoot.transform;

            var armLine = new GameObject("RotateArmShaft");
            armLine.transform.SetParent(_rotateArmRoot, false);
            armLine.transform.localPosition = new Vector3(0f, orbitRadius * 0.5f, 0f);
            armLine.transform.localScale = new Vector3(0.05f, orbitRadius * 0.85f, 1f);
            var armSr = armLine.AddComponent<SpriteRenderer>();
            armSr.sprite = rectSprite;
            armSr.color = new Color(1f, 0.85f, 0.36f, 0.72f);
            armSr.sortingOrder = 6;

            var yellowObj = new GameObject("YellowRotateHandle");
            yellowObj.transform.SetParent(_rotateArmRoot, false);
            yellowObj.transform.localPosition = new Vector3(0f, orbitRadius, 0f);
            yellowObj.transform.localScale = Vector3.one * 0.36f;
            _yellowRotateHandle = yellowObj.transform;

            _yellowRenderer = yellowObj.AddComponent<SpriteRenderer>();
            _yellowRenderer.sprite = yellowRotateSprite;
            _yellowRenderer.sortingOrder = 9;

            // 4. Center Blue vertical slide handle (stays strictly upright so ↕ always aligns with vertical rail!)
            var blueObj = new GameObject("BlueMoveHandle");
            blueObj.transform.SetParent(transform, false);
            blueObj.transform.localPosition = Vector3.zero;
            blueObj.transform.localScale = Vector3.one * 0.34f;
            _blueMoveHandle = blueObj.transform;

            _blueRenderer = blueObj.AddComponent<SpriteRenderer>();
            _blueRenderer.sprite = blueMoveSprite;
            _blueRenderer.sortingOrder = 8;

            SetAngle(startAngleDeg);
        }

        public void SetVerticalPosition(float worldY)
        {
            Vector3 p = transform.position;
            p.y = Mathf.Clamp(worldY, minY, maxY);
            transform.position = p;
        }

        public void SetAngleFromPointer(Vector2 pointerWorldPos)
        {
            Vector2 dir = pointerWorldPos - (Vector2)transform.position;
            if (dir.sqrMagnitude < 0.01f) return;

            float rawAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            float snapped = Mathf.Round(rawAngle / angleSnapDegrees) * angleSnapDegrees;
            SetAngle(snapped);
        }

        public void SetAngle(float degrees)
        {
            AngleDegrees = Mathf.Repeat(degrees + 180f, 360f) - 180f;
            if (_mirrorBody != null)
                _mirrorBody.localRotation = Quaternion.Euler(0f, 0f, AngleDegrees);
            if (_rotateArmRoot != null)
                _rotateArmRoot.localRotation = Quaternion.Euler(0f, 0f, AngleDegrees);
            // Keep yellow rotation icon upright for visual clarity
            if (_yellowRotateHandle != null)
                _yellowRotateHandle.rotation = Quaternion.identity;
        }

        public void SetHighlight(bool movingBlue, bool rotatingYellow)
        {
            if (_blueMoveHandle != null)
                _blueMoveHandle.localScale = Vector3.one * (movingBlue ? 0.42f : 0.34f);
            if (_yellowRotateHandle != null)
                _yellowRotateHandle.localScale = Vector3.one * (rotatingYellow ? 0.44f : 0.36f);
            if (_orbitRingRenderer != null)
                _orbitRingRenderer.color = rotatingYellow
                    ? new Color(1f, 0.90f, 0.40f, 0.95f)
                    : new Color(1f, 0.88f, 0.45f, 0.48f);
            if (_bodyRenderer != null)
                _bodyRenderer.color = (movingBlue || rotatingYellow)
                    ? new Color(0.88f, 0.98f, 1f, 1f)
                    : Color.white;
        }
    }

    public class MirrorColliderTag : MonoBehaviour
    {
        public MirrorRailPiece owner;
    }
}
