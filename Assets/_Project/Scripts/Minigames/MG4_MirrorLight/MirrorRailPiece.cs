using UnityEngine;

namespace CancerGame.Minigames.MG4
{
    /// <summary>
    /// A mirror constrained to slide vertically along its assigned rail (X fixed, Y clamped),
    /// with a draggable rotation handle so the player can rotate its reflective face via Drag & Drop.
    /// </summary>
    public class MirrorRailPiece : MonoBehaviour
    {
        public int railIndex;
        public float minY = -3.1f;
        public float maxY = 2.7f;
        public float angleSnapDegrees = 15f;

        [SerializeField] private Transform mirrorBody;
        [SerializeField] private Transform rotateHandle;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private SpriteRenderer handleRenderer;

        public float AngleDegrees { get; private set; }

        public Vector2 ReflectiveNormal
        {
            get
            {
                float rad = (AngleDegrees + 90f) * Mathf.Deg2Rad;
                return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;
            }
        }

        public Vector2 HandleWorldPosition =>
            rotateHandle != null ? (Vector2)rotateHandle.position : (Vector2)transform.position;

        public void Init(int index, float railX, float startY, float startAngleDeg, Sprite barSprite, Sprite circleSprite)
        {
            railIndex = index;
            transform.position = new Vector3(railX, Mathf.Clamp(startY, minY, maxY), 0f);

            // Mirror reflective bar visual + thin BoxCollider2D for Raycast
            var bodyObj = new GameObject("MirrorBody");
            bodyObj.transform.SetParent(transform, false);
            mirrorBody = bodyObj.transform;

            bodyRenderer = bodyObj.AddComponent<SpriteRenderer>();
            bodyRenderer.sprite = barSprite;
            bodyRenderer.sortingOrder = 5;
            bodyObj.transform.localScale = new Vector3(0.76f, 0.45f, 1f);

            var col = bodyObj.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2.0f, 0.35f);
            bodyObj.tag = "Untagged";

            var tagComp = bodyObj.AddComponent<MirrorColliderTag>();
            tagComp.owner = this;

            // Draggable rotation knob slightly offset along mirror normal
            var knobObj = new GameObject("RotateHandle");
            knobObj.transform.SetParent(mirrorBody, false);
            knobObj.transform.localPosition = new Vector3(0f, 0.92f, 0f);
            knobObj.transform.localScale = new Vector3(0.42f, 0.68f, 1f);
            rotateHandle = knobObj.transform;

            handleRenderer = knobObj.AddComponent<SpriteRenderer>();
            handleRenderer.sprite = circleSprite;
            handleRenderer.color = new Color(0.96f, 0.80f, 0.30f, 1f);
            handleRenderer.sortingOrder = 6;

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

        public void StepRotate(float deltaDegrees)
        {
            SetAngle(AngleDegrees + deltaDegrees);
        }

        public void SetAngle(float degrees)
        {
            AngleDegrees = Mathf.Repeat(degrees + 180f, 360f) - 180f;
            if (mirrorBody != null)
            {
                mirrorBody.localRotation = Quaternion.Euler(0f, 0f, AngleDegrees);
            }
        }

        public void SetHighlight(bool active)
        {
            if (bodyRenderer != null)
                bodyRenderer.color = active ? new Color(0.85f, 0.98f, 1f, 1f) : Color.white;
            if (handleRenderer != null)
                handleRenderer.color = active ? new Color(1f, 0.92f, 0.45f, 1f) : new Color(0.96f, 0.80f, 0.30f, 1f);
        }
    }

    public class MirrorColliderTag : MonoBehaviour
    {
        public MirrorRailPiece owner;
    }
}
