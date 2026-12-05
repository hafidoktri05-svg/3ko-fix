using UnityEngine;

namespace ThreeKO
{
    public class GenshinOrbitCamera : MonoBehaviour
    {
        [Header("Target Karakter")]
        public Transform target;
        public Vector3 targetOffset = new Vector3(0f, 1.65f, 0f);

        [Header("Pengaturan Orbit Ala Genshin Impact")]
        public float distance = 6.4f;
        public float minDistance = 2.8f;
        public float maxDistance = 10.5f;
        public float pitchMin = -16f;
        public float pitchMax = 60f;
        public float touchSensitivity = 0.24f;
        public float mouseSensitivity = 2.6f;
        public float followSmooth = 14f;
        public float collisionRadius = 0.28f;
        public LayerMask collisionMask = ~0;

        private float _yaw = 0f;
        private float _pitch = 18f;
        private float _currentDistance;

        private void Start()
        {
            _currentDistance = distance;
            if (target != null) _yaw = target.eulerAngles.y;
        }

        public void AddLookDelta(Vector2 deltaPixels)
        {
            _yaw += deltaPixels.x * touchSensitivity;
            _pitch -= deltaPixels.y * touchSensitivity;
            _pitch = Mathf.Clamp(_pitch, pitchMin, pitchMax);
        }

        public void AdjustZoom(float delta)
        {
            distance = Mathf.Clamp(distance - delta, minDistance, maxDistance);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            if (Input.GetMouseButton(1))
            {
                _yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
                _pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
                _pitch = Mathf.Clamp(_pitch, pitchMin, pitchMax);
            }
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f) AdjustZoom(scroll * 4f);

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pivot = target.position + targetOffset;
            Vector3 desiredDir = rotation * Vector3.back;

            float targetDist = distance;
            if (Physics.SphereCast(pivot, collisionRadius, desiredDir, out RaycastHit hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(target) && hit.transform != target)
                {
                    targetDist = Mathf.Clamp(hit.distance - 0.2f, minDistance * 0.6f, distance);
                }
            }

            _currentDistance = Mathf.Lerp(_currentDistance, targetDist, Time.deltaTime * followSmooth);
            Vector3 finalPos = pivot + desiredDir * _currentDistance;

            transform.position = Vector3.Lerp(transform.position, finalPos, Time.deltaTime * followSmooth);
            transform.LookAt(pivot);
        }

        public Vector3 GetFlatForward()
        {
            Vector3 fwd = transform.forward;
            fwd.y = 0f;
            return fwd.sqrMagnitude > 0.001f ? fwd.normalized : Vector3.forward;
        }

        public Vector3 GetFlatRight()
        {
            Vector3 right = transform.right;
            right.y = 0f;
            return right.sqrMagnitude > 0.001f ? right.normalized : Vector3.right;
        }
    }
}
