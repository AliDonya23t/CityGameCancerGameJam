using UnityEngine;

namespace CancerGame.Minigames.MG1
{
    public enum PillEntityKind
    {
        CancerCell,
        HealthyCell,
        FuelCapsule
    }

    public class PillMovingEntity : MonoBehaviour
    {
        public PillEntityKind kind;
        public float speed = 3.2f;
        public float swayAmplitude = 0.25f;
        public float swayFrequency = 2.0f;

        private float _baseX;
        private float _phase;
        private SpriteRenderer _sr;
        private Color _origColor;
        private float _flashTimer;

        public void Init(PillEntityKind entityKind, float moveSpeed, float swayAmp)
        {
            kind = entityKind;
            speed = moveSpeed;
            swayAmplitude = swayAmp;
            _baseX = transform.position.x;
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _origColor = _sr.color;
        }

        public void FlashHit()
        {
            _flashTimer = 0.14f;
            if (_sr != null) _sr.color = new Color(1f, 0.85f, 0.5f, 1f);
        }

        private void Update()
        {
            Vector3 pos = transform.position;
            pos.y -= speed * Time.deltaTime;
            if (swayAmplitude > 0.001f)
            {
                pos.x = _baseX + Mathf.Sin(Time.time * swayFrequency + _phase) * swayAmplitude;
            }
            transform.position = pos;

            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.deltaTime;
                if (_flashTimer <= 0f && _sr != null)
                    _sr.color = _origColor;
            }

            if (pos.y < -6.2f)
            {
                Destroy(gameObject);
            }
        }
    }
}
