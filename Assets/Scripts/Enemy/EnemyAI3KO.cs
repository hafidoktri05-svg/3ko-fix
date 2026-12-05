using UnityEngine;
using UnityEngine.AI;

namespace ThreeKO
{
    [RequireComponent(typeof(CharacterStats))]
    public class EnemyAI3KO : MonoBehaviour
    {
        public bool isBoss = false;
        public float moveSpeed = 3.8f;
        public float aggroRadius = 14f;
        public float leashRadius = 24f;
        public float attackRange = 2.8f;
        public float attackCooldown = 1.6f;
        public float expReward = 45f;
        public int goldReward = 40;
        public float respawnSeconds = 12f;

        private CharacterStats _stats;
        private NavMeshAgent _agent;
        private Vector3 _spawnOrigin;
        private float _attackTimer = 0f;
        private float _respawnTimer = 0f;
        private bool _isRespawning = false;
        private Renderer[] _renderers;
        private Collider[] _colliders;

        private void Awake()
        {
            _stats = GetComponent<CharacterStats>();
            _agent = GetComponent<NavMeshAgent>();
            _renderers = GetComponentsInChildren<Renderer>();
            _colliders = GetComponentsInChildren<Collider>();
            _spawnOrigin = transform.position;
            _stats.OnDeath += HandleDeath;
        }

        private void OnDestroy()
        {
            if (_stats != null) _stats.OnDeath -= HandleDeath;
        }

        private void HandleDeath()
        {
            _isRespawning = true;
            _respawnTimer = isBoss ? respawnSeconds * 2.5f : respawnSeconds;
            SetActiveState(false);

            if (GameManager3KO.Instance != null && GameManager3KO.Instance.playerStats != null)
            {
                GameManager3KO.Instance.playerStats.GainExpAndGold(expReward, goldReward);
                FloatingText3D.Spawn(transform.position + Vector3.up * 2.5f, $"+{expReward} EXP | +{goldReward}G", new Color(1f, 0.85f, 0.2f));
            }
        }

        private void SetActiveState(bool state)
        {
            foreach (var r in _renderers) if (r != null) r.enabled = state;
            foreach (var c in _colliders) if (c != null) c.enabled = state;
        }

        private void Update()
        {
            if (_isRespawning)
            {
                _respawnTimer -= Time.deltaTime;
                if (_respawnTimer <= 0f)
                {
                    _isRespawning = false;
                    _stats.ReviveFull(_spawnOrigin);
                    SetActiveState(true);
                }
                return;
            }

            if (_stats.IsDead) return;
            if (_attackTimer > 0f) _attackTimer -= Time.deltaTime;

            if (Vector3.Distance(transform.position, _spawnOrigin) > leashRadius)
            {
                MoveToward(_spawnOrigin, 1.0f);
                return;
            }

            CharacterStats target = FindNearestTarget();
            if (target != null)
            {
                float dist = Vector3.Distance(transform.position, target.transform.position);
                if (dist > attackRange)
                {
                    MoveToward(target.transform.position, attackRange * 0.85f);
                }
                else
                {
                    Face(target.transform.position);
                    if (_attackTimer <= 0f)
                    {
                        float dmg = isBoss ? _stats.attackPower * 1.45f : _stats.attackPower;
                        target.TakeDamage(dmg, _stats);
                        if (isBoss)
                            SkillVfxSpawner.Instance.SpawnSkillEffect(SkillEffectType.AreaWhirlwind, transform.position, target.transform.position, 3.2f, new Color(0.95f, 0.15f, 0.15f));
                        _attackTimer = attackCooldown;
                    }
                }
            }
            else if (Vector3.Distance(transform.position, _spawnOrigin) > 1.5f)
            {
                MoveToward(_spawnOrigin, 0.8f);
            }
        }

        private void MoveToward(Vector3 destination, float stopDist)
        {
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.stoppingDistance = stopDist;
                _agent.speed = moveSpeed;
                _agent.SetDestination(destination);
            }
            else
            {
                Vector3 dir = destination - transform.position;
                dir.y = 0f;
                if (dir.magnitude > stopDist)
                {
                    transform.position += dir.normalized * moveSpeed * Time.deltaTime;
                    Face(destination);
                }
            }
        }

        private void Face(Vector3 pos)
        {
            Vector3 dir = pos - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), Time.deltaTime * 8f);
        }

        private CharacterStats FindNearestTarget()
        {
            CharacterStats[] all = FindObjectsOfType<CharacterStats>();
            CharacterStats best = null;
            float bestSqr = aggroRadius * aggroRadius;
            foreach (var u in all)
            {
                if (u.teamId == _stats.teamId || u.IsDead) continue;
                if (u.GetComponent<ClanStatueObjective>() != null) continue;
                float dSqr = (u.transform.position - transform.position).sqrMagnitude;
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
