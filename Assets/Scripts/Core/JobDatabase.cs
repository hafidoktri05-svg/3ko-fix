using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThreeKO
{
    public enum JobType
    {
        Warrior = 0,
        Hero = 1,
        Strategist = 2,
        Sorcerer = 3,
        Fighter = 4
    }

    public enum SkillEffectType
    {
        MeleeSlash,
        PiercingThrust,
        AreaWhirlwind,
        FireMeteor,
        LightningStrike,
        HealAura,
        BuffWarCry,
        QiWave
    }

    [Serializable]
    public class SkillData
    {
        public string skillName;
        public string shortLabel;
        public float damageMultiplier;
        public float mpCost;
        public float cooldown;
        public float range;
        public float aoeRadius;
        public bool isHeal;
        public bool isBuff;
        public SkillEffectType effectType;
        public Color effectColor;
    }

    [Serializable]
    public class JobDefinition
    {
        public JobType jobType;
        public string displayName;
        public string weaponName;
        public int baseStr;
        public int baseInt;
        public int baseAgi;
        public int baseVit;
        public int baseCha;
        public int maxSoldiers;
        public Color armorAccent;
        public List<SkillData> skills = new List<SkillData>();
    }

    public static class JobDatabase
    {
        private static Dictionary<JobType, JobDefinition> _jobs;

        public static JobDefinition GetJob(JobType type)
        {
            if (_jobs == null) BuildDatabase();
            return _jobs[type];
        }

        private static void BuildDatabase()
        {
            _jobs = new Dictionary<JobType, JobDefinition>();

            _jobs[JobType.Warrior] = new JobDefinition
            {
                jobType = JobType.Warrior,
                displayName = "Warrior",
                weaponName = "Heavy Glaive",
                baseStr = 24, baseInt = 8, baseAgi = 14, baseVit = 22, baseCha = 10,
                maxSoldiers = 2,
                armorAccent = new Color(0.68f, 0.16f, 0.14f),
                skills = new List<SkillData>
                {
                    new SkillData { skillName = "Shatter Strike", shortLabel = "S1", damageMultiplier = 1.6f, mpCost = 10, cooldown = 3.0f, range = 3.8f, aoeRadius = 2.4f, effectType = SkillEffectType.MeleeSlash, effectColor = new Color(1f, 0.55f, 0.15f) },
                    new SkillData { skillName = "Dragon Sweep", shortLabel = "S2", damageMultiplier = 2.1f, mpCost = 18, cooldown = 5.5f, range = 3.5f, aoeRadius = 4.4f, effectType = SkillEffectType.AreaWhirlwind, effectColor = new Color(0.95f, 0.25f, 0.15f) },
                    new SkillData { skillName = "Spear Thrust", shortLabel = "S3", damageMultiplier = 2.4f, mpCost = 22, cooldown = 6.5f, range = 5.5f, aoeRadius = 2.2f, effectType = SkillEffectType.PiercingThrust, effectColor = new Color(1f, 0.8f, 0.25f) },
                    new SkillData { skillName = "Iron Will", shortLabel = "S4", damageMultiplier = 0f, mpCost = 20, cooldown = 12.0f, range = 0f, aoeRadius = 6f, isBuff = true, effectType = SkillEffectType.BuffWarCry, effectColor = new Color(1f, 0.85f, 0.3f) },
                    new SkillData { skillName = "Earth Breaker", shortLabel = "S5", damageMultiplier = 3.1f, mpCost = 35, cooldown = 10.0f, range = 4.5f, aoeRadius = 5.4f, effectType = SkillEffectType.AreaWhirlwind, effectColor = new Color(0.9f, 0.35f, 0.1f) },
                    new SkillData { skillName = "Overlord Fury", shortLabel = "ULT", damageMultiplier = 4.5f, mpCost = 55, cooldown = 18.0f, range = 5.0f, aoeRadius = 6.8f, effectType = SkillEffectType.FireMeteor, effectColor = new Color(1f, 0.2f, 0.1f) }
                }
            };

            _jobs[JobType.Hero] = new JobDefinition
            {
                jobType = JobType.Hero,
                displayName = "Hero",
                weaponName = "Imperial Sword",
                baseStr = 18, baseInt = 14, baseAgi = 18, baseVit = 17, baseCha = 20,
                maxSoldiers = 4,
                armorAccent = new Color(0.18f, 0.42f, 0.68f),
                skills = new List<SkillData>
                {
                    new SkillData { skillName = "Twin Slash", shortLabel = "S1", damageMultiplier = 1.5f, mpCost = 10, cooldown = 2.8f, range = 4.0f, aoeRadius = 2.4f, effectType = SkillEffectType.MeleeSlash, effectColor = new Color(0.35f, 0.75f, 1f) },
                    new SkillData { skillName = "Piercing Arrow", shortLabel = "S2", damageMultiplier = 2.0f, mpCost = 16, cooldown = 4.5f, range = 11.0f, aoeRadius = 2.2f, effectType = SkillEffectType.PiercingThrust, effectColor = new Color(0.95f, 0.9f, 0.45f) },
                    new SkillData { skillName = "Rally Troops", shortLabel = "S3", damageMultiplier = 0f, mpCost = 22, cooldown = 11.0f, range = 0f, aoeRadius = 10f, isBuff = true, effectType = SkillEffectType.BuffWarCry, effectColor = new Color(0.3f, 0.85f, 1f) },
                    new SkillData { skillName = "Field Medicine", shortLabel = "S4", damageMultiplier = 1.8f, mpCost = 24, cooldown = 9.0f, range = 0f, aoeRadius = 9f, isHeal = true, effectType = SkillEffectType.HealAura, effectColor = new Color(0.25f, 0.95f, 0.55f) },
                    new SkillData { skillName = "Sky Volley", shortLabel = "S5", damageMultiplier = 2.8f, mpCost = 32, cooldown = 9.5f, range = 10.0f, aoeRadius = 5.5f, effectType = SkillEffectType.LightningStrike, effectColor = new Color(0.5f, 0.85f, 1f) },
                    new SkillData { skillName = "Sovereign Decree", shortLabel = "ULT", damageMultiplier = 4.0f, mpCost = 50, cooldown = 16.0f, range = 8.0f, aoeRadius = 7.0f, effectType = SkillEffectType.AreaWhirlwind, effectColor = new Color(1f, 0.82f, 0.2f) }
                }
            };

            _jobs[JobType.Strategist] = new JobDefinition
            {
                jobType = JobType.Strategist,
                displayName = "Strategist",
                weaponName = "Feather Fan",
                baseStr = 10, baseInt = 22, baseAgi = 12, baseVit = 14, baseCha = 26,
                maxSoldiers = 6,
                armorAccent = new Color(0.18f, 0.58f, 0.42f),
                skills = new List<SkillData>
                {
                    new SkillData { skillName = "Wind Blade", shortLabel = "S1", damageMultiplier = 1.5f, mpCost = 12, cooldown = 2.6f, range = 10.5f, aoeRadius = 2.5f, effectType = SkillEffectType.QiWave, effectColor = new Color(0.35f, 0.95f, 0.75f) },
                    new SkillData { skillName = "Army Heal", shortLabel = "S2", damageMultiplier = 2.5f, mpCost = 22, cooldown = 6.0f, range = 0f, aoeRadius = 12f, isHeal = true, effectType = SkillEffectType.HealAura, effectColor = new Color(0.2f, 1f, 0.5f) },
                    new SkillData { skillName = "Fire Stratagem", shortLabel = "S3", damageMultiplier = 2.3f, mpCost = 24, cooldown = 6.5f, range = 11.0f, aoeRadius = 4.5f, effectType = SkillEffectType.FireMeteor, effectColor = new Color(1f, 0.45f, 0.1f) },
                    new SkillData { skillName = "Eight Trigrams", shortLabel = "S4", damageMultiplier = 0f, mpCost = 25, cooldown = 13.0f, range = 0f, aoeRadius = 12f, isBuff = true, effectType = SkillEffectType.BuffWarCry, effectColor = new Color(0.4f, 1f, 0.85f) },
                    new SkillData { skillName = "Thunder Ambush", shortLabel = "S5", damageMultiplier = 3.0f, mpCost = 34, cooldown = 9.0f, range = 11.5f, aoeRadius = 5.0f, effectType = SkillEffectType.LightningStrike, effectColor = new Color(0.45f, 0.75f, 1f) },
                    new SkillData { skillName = "Red Cliff Inferno", shortLabel = "ULT", damageMultiplier = 4.2f, mpCost = 55, cooldown = 17.0f, range = 12.0f, aoeRadius = 7.5f, effectType = SkillEffectType.FireMeteor, effectColor = new Color(1f, 0.3f, 0.05f) }
                }
            };

            _jobs[JobType.Sorcerer] = new JobDefinition
            {
                jobType = JobType.Sorcerer,
                displayName = "Sorcerer",
                weaponName = "Taoist Sword",
                baseStr = 9, baseInt = 28, baseAgi = 13, baseVit = 12, baseCha = 16,
                maxSoldiers = 3,
                armorAccent = new Color(0.48f, 0.22f, 0.65f),
                skills = new List<SkillData>
                {
                    new SkillData { skillName = "Flame Bolt", shortLabel = "S1", damageMultiplier = 1.8f, mpCost = 14, cooldown = 2.4f, range = 12.0f, aoeRadius = 2.6f, effectType = SkillEffectType.FireMeteor, effectColor = new Color(1f, 0.4f, 0.1f) },
                    new SkillData { skillName = "Sky Lightning", shortLabel = "S2", damageMultiplier = 2.5f, mpCost = 22, cooldown = 5.0f, range = 12.5f, aoeRadius = 4.2f, effectType = SkillEffectType.LightningStrike, effectColor = new Color(0.65f, 0.45f, 1f) },
                    new SkillData { skillName = "Soul Barrier", shortLabel = "S3", damageMultiplier = 0f, mpCost = 20, cooldown = 12.0f, range = 0f, aoeRadius = 6f, isBuff = true, effectType = SkillEffectType.BuffWarCry, effectColor = new Color(0.75f, 0.4f, 1f) },
                    new SkillData { skillName = "Vitality Charm", shortLabel = "S4", damageMultiplier = 2.0f, mpCost = 22, cooldown = 8.5f, range = 0f, aoeRadius = 8f, isHeal = true, effectType = SkillEffectType.HealAura, effectColor = new Color(0.35f, 0.95f, 0.7f) },
                    new SkillData { skillName = "Meteor Rain", shortLabel = "S5", damageMultiplier = 3.4f, mpCost = 38, cooldown = 9.5f, range = 12.5f, aoeRadius = 6.0f, effectType = SkillEffectType.FireMeteor, effectColor = new Color(1f, 0.25f, 0.15f) },
                    new SkillData { skillName = "Heavenly Wrath", shortLabel = "ULT", damageMultiplier = 5.0f, mpCost = 60, cooldown = 18.0f, range = 13.0f, aoeRadius = 8.0f, effectType = SkillEffectType.LightningStrike, effectColor = new Color(0.85f, 0.55f, 1f) }
                }
            };

            _jobs[JobType.Fighter] = new JobDefinition
            {
                jobType = JobType.Fighter,
                displayName = "Fighter",
                weaponName = "Iron Gauntlets",
                baseStr = 21, baseInt = 10, baseAgi = 25, baseVit = 18, baseCha = 10,
                maxSoldiers = 2,
                armorAccent = new Color(0.78f, 0.56f, 0.14f),
                skills = new List<SkillData>
                {
                    new SkillData { skillName = "Tiger Palm", shortLabel = "S1", damageMultiplier = 1.65f, mpCost = 10, cooldown = 2.2f, range = 3.2f, aoeRadius = 2.2f, effectType = SkillEffectType.QiWave, effectColor = new Color(1f, 0.78f, 0.2f) },
                    new SkillData { skillName = "Cyclone Kick", shortLabel = "S2", damageMultiplier = 2.2f, mpCost = 18, cooldown = 4.8f, range = 3.4f, aoeRadius = 4.0f, effectType = SkillEffectType.AreaWhirlwind, effectColor = new Color(1f, 0.65f, 0.15f) },
                    new SkillData { skillName = "Dragon Dash", shortLabel = "S3", damageMultiplier = 2.5f, mpCost = 20, cooldown = 5.8f, range = 6.0f, aoeRadius = 2.5f, effectType = SkillEffectType.PiercingThrust, effectColor = new Color(1f, 0.9f, 0.35f) },
                    new SkillData { skillName = "Inner Focus", shortLabel = "S4", damageMultiplier = 0f, mpCost = 18, cooldown = 11.0f, range = 0f, aoeRadius = 5f, isBuff = true, effectType = SkillEffectType.BuffWarCry, effectColor = new Color(1f, 0.82f, 0.25f) },
                    new SkillData { skillName = "Sonic Qi Burst", shortLabel = "S5", damageMultiplier = 3.1f, mpCost = 32, cooldown = 8.5f, range = 6.5f, aoeRadius = 4.8f, effectType = SkillEffectType.QiWave, effectColor = new Color(1f, 0.55f, 0.1f) },
                    new SkillData { skillName = "Nine Heavens Fist", shortLabel = "ULT", damageMultiplier = 4.6f, mpCost = 52, cooldown = 16.5f, range = 5.0f, aoeRadius = 6.0f, effectType = SkillEffectType.AreaWhirlwind, effectColor = new Color(1f, 0.35f, 0.1f) }
                }
            };
        }
    }
}
