using UnityEngine;
using UnityEngine.AI;

namespace ThreeKO
{
    public enum SoldierOrder
    {
        Follow = 0,
        Attack = 1,
        Defend = 2
    }

    [RequireComponent(typeof(CharacterStats))]
    public class SoldierAI : MonoBehaviour
    {
        public Transform commander;
        public Vector3 formationOffset = new Vector3(-2.2f, 0f, -2.0f);
        public SoldierOrder currentOrder = SoldierOrder.Attack;
        public float moveSpeed = 5.6f;
        public float attackRange = 2.6f;
        public float detectRadius = 15f;
        public float attackCooldown = 1.25f;
        public float autoReviveSeconds = 60f;

        private CharacterStats _stats;
        private NavMeshAgent _agent;
        private float _attackTimer = 0f;
        private float _reviveTimer = 0f;
        private bool _waitingRevive = false;
        private Renderer[] _renderers;

        private void Awake()
        {
            _stats = GetComponent<CharacterStats>();
            _agent = GetComponent<NavMeshAgent>();
            _renderers = GetComponentsInChildren<Renderer>();
            _stats.OnDeath += HandleDeath;
        }

        private void OnDestroy()
        {
            if (_stats != null) _stats.OnDeath -= HandleDeath;
        }

        public void SetOrder(SoldierOrder order) => currentOrder = order;

        private void HandleDeath()
        {
            _waitingRevive = true;
            _reviveTimer = autoReviveSeconds;
            SetVisualActive(false);
            FloatingText3D.Spawn(transform.position + Vector3.up * 2f, "Prajurit Gugur (Revive 60d)", new Color(1f, 0.6f, 0.2f));
        }

        private void SetVisualActive(bool active)
        {
            foreach (var r in _renderers) if (r != null) r.enabled = active;
        }

        private void Update()
        {
            if (_waitingRevive)
            {
                _reviveTimer -= Time.deltaTime;
                if (_reviveTimer <= 0f)
                {
                    _waitingRevive = false;
                    Vector3 spawnPos = commander != null ? commander.TransformPoint(formationOffset) : transform.position;
                    _stats.ReviveFull(spawnPos);
                    SetVisualActive(true);
                    FloatingText3D.Spawn(transform.position + Vector3.up * 2.2f, "Prajurit Bangkit!", new Color(0.3f, 1f, 0.6f));
                }
                return;
            }

            if (commander == null || _stats.IsDead) return;
            if (_attackTimer > 0f) _attackTimer -= Time.deltaTime;

            Vector3 formationTarget = commander.TransformPoint(formationOffset);
            float distToCommander = Vector3.Distance(transform.position, commander.position);

            if (currentOrder == SoldierOrder.Follow || distToCommander > 20f)
            {
                MoveToward(formationTarget, 0.8f);
                return;
            }

            float searchDist = currentOrder == SoldierOrder.Defend ? 7.5f : detectRadius;
            CharacterStats enemy = FindNearestEnemy(commander.position, searchDist);

            if (enemy != null)
            {
                float d = Vector3.Distance(transform.position, enemy.transform.position);
                if (d > attackRange)
                {
                    MoveToward(enemy.transform.position, attackRange * 0.8f);
                }
                else
                {
                    Face(enemy.transform.position);
                    if (_attackTimer <= 0f)
                    {
                        enemy.TakeDamage(_stats.attackPower, _stats);
                        SkillVfxSpawner.Instance.SpawnSkillEffect(SkillEffectType.MeleeSlash, transform.position, enemy.transform.position, 1.5f, new Color(0.85f, 0.9f, 1f));
                        _attackTimer = attackCooldown;
                    }
                }
            }
            else
            {
                MoveToward(formationTarget, 0.9f);
            }
        }

        private void MoveToward(Vector3 destination, float stopDistance)
        {
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.stoppingDistance = stopDistance;
                _agent.speed = moveSpeed;
                _agent.SetDestination(destination);
            }
            else
            {
                Vector3 dir = destination - transform.position;
                dir.y = 0f;
                if (dir.magnitude > stopDistance)
                {
                    transform.position += dir.normalized * moveSpeed * Time.deltaTime;
                    Face(destination);
                }
            }
        }

        private void Face(Vector3 point)
        {
            Vector3 dir = point - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), Time.deltaTime * 10f);
        }

        private CharacterStats FindNearestEnemy(Vector3 anchor, float radius)
        {
            CharacterStats[] allUnits = FindObjectsOfType<CharacterStats>();
            CharacterStats best = null;
            float bestSqr = radius * radius;
            foreach (var u in allUnits)
            {
                if (u.teamId == _stats.teamId || u.IsDead) continue;
                float dSqr = (u.transform.position - anchor).sqrMagnitude;
                if (dSqr < bestSqr)
                {
                    bestSqr = dSqr;
                    best = u;
                }
            }
            return best;
        }
    }
}
