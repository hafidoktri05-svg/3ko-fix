using UnityEngine;

namespace ThreeKO
{
    [RequireComponent(typeof(CharacterStats))]
    [RequireComponent(typeof(PlayerController3KO))]
    public class SkillSystem3KO : MonoBehaviour
    {
        public float basicAttackCooldown = 0.62f;
        public float basicAttackRange = 3.8f;

        private CharacterStats _stats;
        private PlayerController3KO _controller;
        private float[] _cooldownTimers = new float[6];
        private float _basicTimer = 0f;

        private void Awake()
        {
            _stats = GetComponent<CharacterStats>();
            _controller = GetComponent<PlayerController3KO>();
        }

        private void Update()
        {
            if (_basicTimer > 0f) _basicTimer -= Time.deltaTime;
            for (int i = 0; i < _cooldownTimers.Length; i++)
            {
                if (_cooldownTimers[i] > 0f)
                    _cooldownTimers[i] = Mathf.Max(0f, _cooldownTimers[i] - Time.deltaTime);
            }

            if (Input.GetKeyDown(KeyCode.F)) CastBasicAttack();
            if (Input.GetKeyDown(KeyCode.Alpha1)) CastSkill(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) CastSkill(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) CastSkill(2);
            if (Input.GetKeyDown(KeyCode.Alpha4)) CastSkill(3);
            if (Input.GetKeyDown(KeyCode.Alpha5)) CastSkill(4);
            if (Input.GetKeyDown(KeyCode.Alpha6)) CastSkill(5);
        }

        public float GetCooldownNormalized(int index)
        {
            JobDefinition def = JobDatabase.GetJob(_stats.currentJob);
            if (index < 0 || index >= def.skills.Count) return 0f;
            float maxCd = Mathf.Max(0.1f, def.skills[index].cooldown);
            return Mathf.Clamp01(_cooldownTimers[index] / maxCd);
        }

        public void CastBasicAttack()
        {
            if (_stats.IsDead || _basicTimer > 0f) return;

            Transform target = _controller.GetCurrentTarget();
            _controller.FaceTarget(target);

            bool isRanged = _stats.currentJob == JobType.Sorcerer || _stats.currentJob == JobType.Strategist;
            float range = isRanged ? 10.5f : basicAttackRange;
            Vector3 hitCenter = (target != null && Vector3.Distance(transform.position, target.position) <= range)
                ? target.position
                : transform.position + transform.forward * 2.2f;

            SkillVfxSpawner.Instance.SpawnSkillEffect(
                isRanged ? SkillEffectType.QiWave : SkillEffectType.MeleeSlash,
                transform.position,
                hitCenter,
                2.2f,
                JobDatabase.GetJob(_stats.currentJob).armorAccent * 1.4f
            );

            DealAreaDamage(hitCenter, 2.6f, _stats.attackPower);
            _basicTimer = basicAttackCooldown;
        }

        public bool CastSkill(int slotIndex)
        {
            if (_stats.IsDead) return false;
            JobDefinition def = JobDatabase.GetJob(_stats.currentJob);
            if (slotIndex < 0 || slotIndex >= def.skills.Count) return false;
            if (_cooldownTimers[slotIndex] > 0f) return false;

            SkillData skill = def.skills[slotIndex];
            if (!_stats.ConsumeMp(skill.mpCost))
            {
                FloatingText3D.Spawn(transform.position + Vector3.up * 2.4f, "MP Tidak Cukup", new Color(0.4f, 0.7f, 1f));
                return false;
            }

            _cooldownTimers[slotIndex] = skill.cooldown;

            if (skill.isHeal)
            {
                float healAmt = _stats.maxHp * 0.25f + _stats.intel * skill.damageMultiplier * 2.2f;
                HealAlliesInRadius(transform.position, skill.aoeRadius, healAmt);
                SkillVfxSpawner.Instance.SpawnSkillEffect(skill.effectType, transform.position, transform.position, skill.aoeRadius, skill.effectColor);
                return true;
            }

            if (skill.isBuff)
            {
                BuffAlliesInRadius(transform.position, skill.aoeRadius, 1.32f, 10f);
                SkillVfxSpawner.Instance.SpawnSkillEffect(skill.effectType, transform.position, transform.position, skill.aoeRadius, skill.effectColor);
                return true;
            }

            Transform target = _controller.GetCurrentTarget();
            _controller.FaceTarget(target);

            Vector3 impactPos = transform.position + transform.forward * Mathf.Min(skill.range, 4.5f);
            if (target != null && Vector3.Distance(transform.position, target.position) <= skill.range + 2f)
                impactPos = target.position;

            SkillVfxSpawner.Instance.SpawnSkillEffect(skill.effectType, transform.position, impactPos, skill.aoeRadius, skill.effectColor);
            DealAreaDamage(impactPos, skill.aoeRadius, _stats.attackPower * skill.damageMultiplier);
            return true;
        }

        public void TryAutoCastSkill(Transform target)
        {
            JobDefinition def = JobDatabase.GetJob(_stats.currentJob);
            if (_stats.currentHp < _stats.maxHp * 0.55f)
            {
                for (int i = 0; i < def.skills.Count; i++)
                {
                    if (def.skills[i].isHeal && _cooldownTimers[i] <= 0f && _stats.currentMp >= def.skills[i].mpCost)
                    {
                        CastSkill(i);
                        return;
                    }
                }
            }

            for (int i = 0; i < def.skills.Count; i++)
            {
                SkillData s = def.skills[i];
                if (s.isHeal) continue;
                if (_cooldownTimers[i] <= 0f && _stats.currentMp >= s.mpCost)
                {
                    if (CastSkill(i)) return;
                }
            }

            CastBasicAttack();
        }

        private void DealAreaDamage(Vector3 center, float radius, float damage)
        {
            CharacterStats[] allUnits = FindObjectsOfType<CharacterStats>();
            foreach (var u in allUnits)
            {
                if (u == _stats || u.teamId == _stats.teamId || u.IsDead) continue;
                if (Vector3.Distance(center, u.transform.position) <= radius + 0.6f)
                    u.TakeDamage(damage, _stats);
            }
        }

        private void HealAlliesInRadius(Vector3 center, float radius, float amount)
        {
            CharacterStats[] allUnits = FindObjectsOfType<CharacterStats>();
            foreach (var u in allUnits)
            {
                if (u.teamId != _stats.teamId || u.IsDead) continue;
                if (Vector3.Distance(center, u.transform.position) <= radius)
                    u.Heal(amount);
            }
        }

        private void BuffAlliesInRadius(Vector3 center, float radius, float multiplier, float duration)
        {
            CharacterStats[] allUnits = FindObjectsOfType<CharacterStats>();
            foreach (var u in allUnits)
            {
                if (u.teamId != _stats.teamId || u.IsDead) continue;
                if (Vector3.Distance(center, u.transform.position) <= radius)
                    u.ApplyTemporaryBuff(multiplier, duration);
            }
        }
    }
}
