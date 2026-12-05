using System;
using UnityEngine;

namespace ThreeKO
{
    public class CharacterStats : MonoBehaviour
    {
        [Header("Identitas")]
        public string unitName = "Jenderal";
        public bool isPlayer = false;
        public int teamId = 0; // 0 = Player/Wei, 1 = Enemy
        public JobType currentJob = JobType.Warrior;

        [Header("Level, Tempa & Inventori")]
        public int level = 1;
        public float currentExp = 0f;
        public float expToNextLevel = 100f;
        public int gold = 600;
        public int weaponForgeLevel = 0; // +0 s/d +10 khas 3KO
        public int hpPotions = 5;
        public int mpPotions = 5;

        [Header("Atribut 3K Online")]
        public int str = 20;
        public int intel = 10;
        public int agi = 14;
        public int vit = 18;
        public int cha = 12;

        [Header("Status Tempur")]
        public float maxHp = 600f;
        public float currentHp = 600f;
        public float maxMp = 200f;
        public float currentMp = 200f;
        public float attackPower = 48f;
        public float defense = 14f;
        public float mpRegenPerSec = 8f;
        public float hpRegenPerSec = 4f;

        private float _buffTimer = 0f;
        private float _buffMultiplier = 1f;

        public bool IsDead => currentHp <= 0f;
        public event Action OnStatsChanged;
        public event Action OnDeath;

        private void Start()
        {
            if (isPlayer)
            {
                SaveSystem3KO.LoadProgress(this);
                ApplyJob(currentJob, true);
            }
            else
            {
                currentHp = Mathf.Clamp(currentHp, 1f, maxHp);
                currentMp = Mathf.Clamp(currentMp, 0f, maxMp);
            }
        }

        private void Update()
        {
            if (IsDead) return;

            if (currentMp < maxMp)
                currentMp = Mathf.Min(maxMp, currentMp + mpRegenPerSec * Time.deltaTime);

            if (currentHp < maxHp && isPlayer)
                currentHp = Mathf.Min(maxHp, currentHp + hpRegenPerSec * Time.deltaTime);

            if (_buffTimer > 0f)
            {
                _buffTimer -= Time.deltaTime;
                if (_buffTimer <= 0f)
                {
                    _buffMultiplier = 1f;
                    RecalculateDerivedStats(false);
                }
            }
        }

        public void ApplyJob(JobType job, bool refillVitals)
        {
            currentJob = job;
            JobDefinition def = JobDatabase.GetJob(job);
            str = def.baseStr + (level - 1) * 3;
            intel = def.baseInt + (level - 1) * 3;
            agi = def.baseAgi + (level - 1) * 2;
            vit = def.baseVit + (level - 1) * 3;
            cha = def.baseCha + (level - 1) * 2;

            RecalculateDerivedStats(refillVitals);

            WeaponVisualSwitcher switcher = GetComponent<WeaponVisualSwitcher>();
            if (switcher != null) switcher.UpdateWeaponVisual(currentJob, weaponForgeLevel);

            OnStatsChanged?.Invoke();
        }

        public void RecalculateDerivedStats(bool refillVitals)
        {
            maxHp = 380f + vit * 20f + (level - 1) * 45f;
            maxMp = 140f + intel * 12f + (level - 1) * 20f;

            float mainStat = (currentJob == JobType.Sorcerer || currentJob == JobType.Strategist) ? intel : str;
            float forgeBonus = weaponForgeLevel * 12f;
            attackPower = (24f + mainStat * 2.4f + agi * 0.6f + forgeBonus) * _buffMultiplier;
            defense = (8f + vit * 0.8f + weaponForgeLevel * 1.5f) * _buffMultiplier;

            if (refillVitals)
            {
                currentHp = maxHp;
                currentMp = maxMp;
            }
            else
            {
                currentHp = Mathf.Min(currentHp, maxHp);
                currentMp = Mathf.Min(currentMp, maxMp);
            }

            OnStatsChanged?.Invoke();
        }

        public bool TryForgeWeapon(out string resultMsg)
        {
            if (weaponForgeLevel >= 10)
            {
                resultMsg = "Senjata sudah maksimal (+10)!";
                return false;
            }

            int cost = 120 + weaponForgeLevel * 85;
            if (gold < cost)
            {
                resultMsg = $"Gold kurang! Butuh {cost}G untuk tempa +{weaponForgeLevel + 1}.";
                return false;
            }

            gold -= cost;
            float successChance = Mathf.Clamp(0.95f - weaponForgeLevel * 0.06f, 0.35f, 0.95f);
            bool success = UnityEngine.Random.value <= successChance;

            if (success)
            {
                weaponForgeLevel++;
                RecalculateDerivedStats(false);
                WeaponVisualSwitcher switcher = GetComponent<WeaponVisualSwitcher>();
                if (switcher != null) switcher.UpdateWeaponVisual(currentJob, weaponForgeLevel);
                resultMsg = $"TEMPA BERHASIL! Senjata menjadi +{weaponForgeLevel}!";
                FloatingText3D.Spawn(transform.position + Vector3.up * 2.6f, $"FORGE +{weaponForgeLevel} SUKSES!", new Color(1f, 0.85f, 0.15f));
            }
            else
            {
                resultMsg = $"Tempa gagal (-{cost}G), senjata tetap aman di +{weaponForgeLevel}.";
                FloatingText3D.Spawn(transform.position + Vector3.up * 2.5f, "Tempa Gagal", new Color(1f, 0.45f, 0.3f));
            }

            SaveSystem3KO.SaveProgress(this);
            OnStatsChanged?.Invoke();
            return success;
        }

        public void UseHpPotion()
        {
            if (IsDead) return;
            if (hpPotions <= 0)
            {
                if (gold >= 50)
                {
                    gold -= 50;
                    hpPotions += 3;
                    FloatingText3D.Spawn(transform.position + Vector3.up * 2.5f, "Beli 3 HP Pot (-50G)", new Color(1f, 0.7f, 0.3f));
                }
                else
                {
                    FloatingText3D.Spawn(transform.position + Vector3.up * 2.4f, "HP Pot & Gold Habis!", Color.red);
                    return;
                }
            }
            hpPotions--;
            Heal(maxHp * 0.45f);
            SaveSystem3KO.SaveProgress(this);
        }

        public void UseMpPotion()
        {
            if (IsDead) return;
            if (mpPotions <= 0)
            {
                if (gold >= 50)
                {
                    gold -= 50;
                    mpPotions += 3;
                    FloatingText3D.Spawn(transform.position + Vector3.up * 2.5f, "Beli 3 MP Pot (-50G)", new Color(0.4f, 0.8f, 1f));
                }
                else
                {
                    FloatingText3D.Spawn(transform.position + Vector3.up * 2.4f, "MP Pot & Gold Habis!", Color.cyan);
                    return;
                }
            }
            mpPotions--;
            currentMp = Mathf.Min(maxMp, currentMp + maxMp * 0.5f);
            FloatingText3D.Spawn(transform.position + Vector3.up * 2.2f, $"+{Mathf.RoundToInt(maxMp * 0.5f)} MP", new Color(0.35f, 0.75f, 1f));
            SaveSystem3KO.SaveProgress(this);
            OnStatsChanged?.Invoke();
        }

        public void ApplyTemporaryBuff(float multiplier, float duration)
        {
            _buffMultiplier = Mathf.Max(_buffMultiplier, multiplier);
            _buffTimer = Mathf.Max(_buffTimer, duration);
            RecalculateDerivedStats(false);
            FloatingText3D.Spawn(transform.position + Vector3.up * 2.3f, "BUFF ATK/DEF!", new Color(1f, 0.88f, 0.25f));
        }

        public bool ConsumeMp(float amount)
        {
            if (currentMp < amount) return false;
            currentMp -= amount;
            OnStatsChanged?.Invoke();
            return true;
        }

        public void TakeDamage(float rawDamage, CharacterStats attacker = null)
        {
            if (IsDead) return;

            float mitigated = Mathf.Max(5f, rawDamage - defense * 0.45f);
            bool isCrit = UnityEngine.Random.value < 0.16f;
            if (isCrit) mitigated *= 1.5f;

            currentHp = Mathf.Max(0f, currentHp - mitigated);

            Color txtColor = isPlayer ? new Color(1f, 0.25f, 0.25f) : (isCrit ? new Color(1f, 0.82f, 0.1f) : Color.white);
            string label = isCrit ? $"CRIT -{Mathf.RoundToInt(mitigated)}" : $"-{Mathf.RoundToInt(mitigated)}";
            FloatingText3D.Spawn(transform.position + Vector3.up * 2.1f, label, txtColor);

            OnStatsChanged?.Invoke();

            if (currentHp <= 0f) OnDeath?.Invoke();
        }

        public void Heal(float amount)
        {
            if (IsDead) return;
            currentHp = Mathf.Min(maxHp, currentHp + amount);
            FloatingText3D.Spawn(transform.position + Vector3.up * 2.2f, $"+{Mathf.RoundToInt(amount)} HP", new Color(0.25f, 1f, 0.45f));
            OnStatsChanged?.Invoke();
        }

        public void GainExpAndGold(float expGain, int goldGain)
        {
            currentExp += expGain;
            gold += goldGain;

            while (currentExp >= expToNextLevel)
            {
                currentExp -= expToNextLevel;
                level++;
                expToNextLevel = Mathf.Round(expToNextLevel * 1.35f);
                ApplyJob(currentJob, true);
                FloatingText3D.Spawn(transform.position + Vector3.up * 2.8f, $"LEVEL UP! Lv.{level}", new Color(1f, 0.9f, 0.2f));
            }

            if (isPlayer) SaveSystem3KO.SaveProgress(this);
            OnStatsChanged?.Invoke();
        }

        public void ReviveFull(Vector3 respawnPos)
        {
            CharacterController cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            transform.position = respawnPos;
            if (cc != null) cc.enabled = true;

            currentHp = maxHp;
            currentMp = maxMp;
            OnStatsChanged?.Invoke();
        }
    }
}
