using UnityEngine;
using UnityEngine.EventSystems;

namespace ThreeKO
{
    public class TouchCameraZone : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public GenshinOrbitCamera orbitCamera;
        private int _activePointerId = -99;
        private Vector2 _lastPos;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -99) return;
            _activePointerId = eventData.pointerId;
            _lastPos = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId || orbitCamera == null) return;
            Vector2 delta = eventData.position - _lastPos;
            _lastPos = eventData.position;
            orbitCamera.AddLookDelta(delta);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            _activePointerId = -99;
        }
    }
}
