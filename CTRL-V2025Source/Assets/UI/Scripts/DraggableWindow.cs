using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Scripts
{
    /// <summary>
    /// Makes a UI window draggable like old Windows PC windows.
    /// Attach this to a GameObject with a Graphic component (the drag surface).
    /// It moves the specified windowToMove RectTransform when dragged.
    /// </summary>
    public class DraggableWindow : MonoBehaviour,
        IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Window Settings")]
        [Tooltip("The RectTransform to move when dragging. If null, moves this GameObject.")]
        public RectTransform windowToMove;

        [Header("Bounds Settings")]
        [Tooltip("RectTransform representing the visible window for screen clamping. " +
                 "Use when windowToMove is larger than the visible window " +
                 "(e.g. a full-screen container with a smaller window inside). " +
                 "If null, defaults to this GameObject's RectTransform.")]
        public RectTransform visualBounds;

        [Tooltip("Allow the window to be dragged outside screen bounds.")]
        public bool allowOutOfBounds;

        private Vector2 _dragOffset;
        private bool _isDragging;

        // Offset from windowToMove's pivot to visualBounds' pivot in windowToMove local space.
        private Vector2 _visualBoundsLocalOffset;

        private void Awake()
        {
            if (windowToMove == null)
                windowToMove = GetComponent<RectTransform>();

            if (visualBounds == null)
                visualBounds = GetComponent<RectTransform>();

            CacheVisualBoundsOffset();
        }

        /// <summary>
        /// Caches the constant offset between windowToMove and visualBounds
        /// so the clamping math stays simple during drags.
        /// </summary>
        private void CacheVisualBoundsOffset()
        {
            _visualBoundsLocalOffset = visualBounds != windowToMove
                ? (Vector2)windowToMove.InverseTransformPoint(visualBounds.position)
                : Vector2.zero;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Bring window to front among its siblings
            windowToMove.SetAsLastSibling();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;

            _isDragging = true;

            // Store the offset between the pointer and the window position
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                windowToMove.parent as RectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint
            );

            _dragOffset = (Vector2)windowToMove.localPosition - localPoint;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging) return;

            var parentRect = windowToMove.parent as RectTransform;
            if (parentRect == null) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 localPoint))
            {
                var newPos = (Vector3)(localPoint + _dragOffset);

                if (!allowOutOfBounds)
                    newPos = ClampToScreen(newPos);

                windowToMove.localPosition = newPos;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _isDragging = false;
        }

        /// <summary>
        /// Clamps the position so the visible window (visualBounds) stays inside
        /// the parent rect. Uses the smaller visualBounds rect instead of the
        /// full windowToMove rect, which fixes the case where windowToMove is
        /// stretched to fill the screen.
        /// </summary>
        private Vector3 ClampToScreen(Vector3 position)
        {
            var parentRect = windowToMove.parent as RectTransform;
            if (parentRect == null) return position;

            // Visual window edges in parent space at the proposed position
            Vector2 visMin = (Vector2)position + _visualBoundsLocalOffset + visualBounds.rect.min;
            Vector2 visMax = (Vector2)position + _visualBoundsLocalOffset + visualBounds.rect.max;

            Rect parentBounds = parentRect.rect;

            // Push back if the visual window exceeds the parent boundaries
            if (visMin.x < parentBounds.xMin)
                position.x += parentBounds.xMin - visMin.x;
            else if (visMax.x > parentBounds.xMax)
                position.x += parentBounds.xMax - visMax.x;

            if (visMin.y < parentBounds.yMin)
                position.y += parentBounds.yMin - visMin.y;
            else if (visMax.y > parentBounds.yMax)
                position.y += parentBounds.yMax - visMax.y;

            return position;
        }
    }
}
