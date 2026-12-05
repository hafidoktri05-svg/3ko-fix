using UnityEngine;

namespace ThreeKO
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(CharacterStats))]
    public class PlayerController3KO : MonoBehaviour
    {
        [Header("Referensi")]
        public GenshinOrbitCamera orbitCamera;
        public VirtualJoystick joystick;
        public SkillSystem3KO skillSystem;
        public Transform modelRoot;

        [Header("Pergerakan Ala Genshin Impact")]
        public float walkSpeed = 5.8f;
        public float sprintSpeed = 9.4f;
        public float jumpHeight = 1.65f;
        public float gravity = -22f;
        public float turnSpeed = 14f;

        [Header("Auto-Battle 3KO")]
        public bool autoBattleEnabled = false;
        public float autoSearchRadius = 28f;

        private CharacterController _cc;
        private CharacterStats _stats;
        private Animator _animator;
        private Vector3 _velocity;
        private bool _isSprinting = false;
        private float _sprintBurstTimer = 0f;
        private Transform _lockedTarget;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _stats = GetComponent<CharacterStats>();
            if (modelRoot != null) _animator = modelRoot.GetComponentInChildren<Animator>();
        }

        public void TriggerSprintDash()
        {
            _sprintBurstTimer = 1.3f;
            _isSprinting = true;
        }

        public void TriggerJump()
        {
            if (_cc.isGrounded && !_stats.IsDead)
            {
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (_animator != null) _animator.SetTrigger("Jump");
            }
        }

        public void ToggleAutoBattle()
        {
            autoBattleEnabled = !autoBattleEnabled;
            FloatingText3D.Spawn(transform.position + Vector3.up * 2.5f,
                autoBattleEnabled ? "AUTO-BATTLE ON" : "AUTO-BATTLE OFF",
                autoBattleEnabled ? new Color(0.3f, 1f, 0.5f) : Color.gray);
        }

        public Transform GetCurrentTarget()
        {
            if (_lockedTarget != null)
            {
                CharacterStats targetStats = _lockedTarget.GetComponent<CharacterStats>();
                if (targetStats != null && !targetStats.IsDead &&
                    Vector3.Distance(transform.position, _lockedTarget.position) <= autoSearchRadius)
                {
                    return _lockedTarget;
                }
            }
            _lockedTarget = FindNearestHostile(autoSearchRadius);
            return _lockedTarget;
        }

        public Transform FindNearestHostile(float maxDist)
        {
            CharacterStats[] allUnits = FindObjectsOfType<CharacterStats>();
            Transform best = null;
            float bestSqr = maxDist * maxDist;

            foreach (var u in allUnits)
            {
                if (u == _stats || u.teamId == _stats.teamId || u.IsDead) continue;
                float dSqr = (u.transform.position - transform.position).sqrMagnitude;
                if (dSqr < bestSqr)
                {
                    bestSqr = dSqr;
                    best = u.transform;
                }
            }
            return best;
        }

        private void Update()
        {
            if (_stats.IsDead) return;

            if (_sprintBurstTimer > 0f)
            {
                _sprintBurstTimer -= Time.deltaTime;
                if (_sprintBurstTimer <= 0f) _isSprinting = false;
            }

            Vector2 input = GetMovementInput();
            Vector3 moveDir = Vector3.zero;

            if (input.sqrMagnitude > 0.02f)
            {
                Vector3 camFwd = orbitCamera != null ? orbitCamera.GetFlatForward() : Vector3.forward;
                Vector3 camRight = orbitCamera != null ? orbitCamera.GetFlatRight() : Vector3.right;
                moveDir = (camFwd * input.y + camRight * input.x).normalized;
            }
            else if (autoBattleEnabled)
            {
                moveDir = RunAutoBattleLogic();
            }

            float currentSpeed = _isSprinting ? sprintSpeed : walkSpeed;
            if (moveDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSpeed);
                _cc.Move(moveDir * currentSpeed * Time.deltaTime);
            }

            if (_cc.isGrounded && _velocity.y < 0f) _velocity.y = -2f;

            _velocity.y += gravity * Time.deltaTime;
            _cc.Move(_velocity * Time.deltaTime);

            if (_animator != null)
            {
                _animator.SetFloat("Speed", moveDir.magnitude * (_isSprinting ? 2f : 1f));
                _animator.SetBool("IsGrounded", _cc.isGrounded);
            }
        }

        private Vector2 GetMovementInput()
        {
            Vector2 v = joystick != null ? joystick.Direction : Vector2.zero;
            if (v.sqrMagnitude < 0.01f)
            {
                float h = Input.GetAxisRaw("Horizontal");
                float z = Input.GetAxisRaw("Vertical");
                v = new Vector2(h, z);
                if (v.sqrMagnitude > 1f) v.Normalize();

                if (Input.GetKeyDown(KeyCode.Space)) TriggerJump();
                if (Input.GetKey(KeyCode.LeftShift)) _isSprinting = true;
                else if (_sprintBurstTimer <= 0f) _isSprinting = false;
            }
            return v;
        }

        private Vector3 RunAutoBattleLogic()
        {
            Transform enemy = GetCurrentTarget();
            if (enemy == null) return Vector3.zero;

            Vector3 toEnemy = enemy.position - transform.position;
            toEnemy.y = 0f;
            float dist = toEnemy.magnitude;

            bool isRanged = _stats.currentJob == JobType.Sorcerer || _stats.currentJob == JobType.Strategist;
            float desiredRange = isRanged ? 8.5f : 2.9f;

            if (dist > desiredRange) return toEnemy.normalized;

            if (toEnemy.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toEnemy.normalized), Time.deltaTime * 12f);

            if (skillSystem != null) skillSystem.TryAutoCastSkill(enemy);
            return Vector3.zero;
        }

        public void FaceTarget(Transform target)
        {
            if (target == null) return;
            Vector3 dir = target.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir.normalized);
        }
    }
}
