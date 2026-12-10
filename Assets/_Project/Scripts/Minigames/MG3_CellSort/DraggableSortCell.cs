using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CancerGame.Minigames.MG3
{
    public class DraggableSortCell : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public SortCellCategory category;

        private CellSortManager _manager;
        private RectTransform _rect;
        private Canvas _rootCanvas;
        private Vector2 _homeAnchoredPos;
        private Vector2 _dragOffset;
        private bool _isDragging;
        private bool _returning;
        private float _bobPhase;
        private float _bobRadius;

        public void Init(CellSortManager manager, SortCellCategory cat, Vector2 homePos, Canvas rootCanvas)
        {
            _manager = manager;
            category = cat;
            _homeAnchoredPos = homePos;
            _rootCanvas = rootCanvas;
            _rect = GetComponent<RectTransform>();
            _rect.anchoredPosition = homePos;
            _bobPhase = Random.Range(0f, Mathf.PI * 2f);
            _bobRadius = Random.Range(3f, 6f);
        }

        private void Update()
        {
            if (_isDragging) return;

            if (_returning)
            {
                _rect.anchoredPosition = Vector2.Lerp(_rect.anchoredPosition, _homeAnchoredPos, 14f * Time.deltaTime);
                if (Vector2.Distance(_rect.anchoredPosition, _homeAnchoredPos) < 2f)
                {
                    _rect.anchoredPosition = _homeAnchoredPos;
                    _returning = false;
                }
            }
            else
            {
                float t = Time.time * 1.4f + _bobPhase;
                _rect.anchoredPosition = _homeAnchoredPos + new Vector2(Mathf.Cos(t) * _bobRadius, Mathf.Sin(t * 1.1f) * _bobRadius);
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_manager == null || _manager.IsFinished || _manager.IsWaitingForTutorial) return;
            _isDragging = true;
            _returning = false;
            transform.SetAsLastSibling();
            transform.localScale = Vector3.one * 1.22f;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _rect.parent as RectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPt))
            {
                _dragOffset = _rect.anchoredPosition - localPt;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _rect.parent as RectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPt))
            {
                _rect.anchoredPosition = localPt + _dragOffset;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_isDragging) return;
            _isDragging = false;
            transform.localScale = Vector3.one;

            bool accepted = _manager != null && _manager.TryDropCell(this, eventData.position, eventData.pressEventCamera);
            if (!accepted)
            {
                _returning = true;
            }
        }
    }
}
