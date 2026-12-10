using UnityEngine;

namespace CancerGame.Minigames.MG1
{
    public class PillBullet : MonoBehaviour
    {
        public float speed = 12f;
        public float maxY = 6.2f;
        private PillRiverManager _manager;

        public void Init(PillRiverManager manager, float bulletSpeed)
        {
            _manager = manager;
            speed = bulletSpeed;
        }

        private void Update()
        {
            transform.Translate(Vector3.up * (speed * Time.deltaTime), Space.World);
            if (transform.position.y > maxY)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var entity = other.GetComponent<PillMovingEntity>();
            if (entity == null) return;

            if (entity.kind == PillEntityKind.CancerCell)
            {
                _manager?.OnCancerCellDestroyed(entity);
                Destroy(gameObject);
            }
            else if (entity.kind == PillEntityKind.HealthyCell)
            {
                // Healthy cell absorbs the shot gently without destroying the player
                entity.FlashHit();
                Destroy(gameObject);
            }
        }
    }
}
