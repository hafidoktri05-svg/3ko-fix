using UnityEngine;

namespace ThreeKO
{
    public class WeaponVisualSwitcher : MonoBehaviour
    {
        public Transform weaponShaft;
        public Transform weaponBlade;
        public Light forgeAuraLight;

        public void UpdateWeaponVisual(JobType job, int forgeLevel)
        {
            if (weaponShaft == null || weaponBlade == null) return;

            switch (job)
            {
                case JobType.Warrior: // Heavy Glaive
                    weaponShaft.localScale = new Vector3(0.06f, 1.15f, 0.06f);
                    weaponBlade.localScale = new Vector3(0.08f, 0.72f, 0.22f);
                    break;
                case JobType.Hero: // Imperial Sword
                    weaponShaft.localScale = new Vector3(0.05f, 0.55f, 0.05f);
                    weaponBlade.localScale = new Vector3(0.07f, 0.95f, 0.14f);
                    break;
                case JobType.Strategist: // Feather Fan
                    weaponShaft.localScale = new Vector3(0.04f, 0.45f, 0.04f);
                    weaponBlade.localScale = new Vector3(0.04f, 0.55f, 0.58f);
                    break;
                case JobType.Sorcerer: // Taoist Staff
                    weaponShaft.localScale = new Vector3(0.055f, 1.25f, 0.055f);
                    weaponBlade.localScale = new Vector3(0.26f, 0.26f, 0.26f);
                    break;
                case JobType.Fighter: // Iron Gauntlets
                    weaponShaft.localScale = new Vector3(0.18f, 0.22f, 0.18f);
                    weaponBlade.localScale = new Vector3(0.24f, 0.24f, 0.24f);
                    break;
            }

            if (forgeAuraLight != null)
            {
                if (forgeLevel >= 8)
                {
                    forgeAuraLight.enabled = true;
                    forgeAuraLight.color = new Color(1f, 0.25f, 0.12f); // Aura Merah +8..+10
                    forgeAuraLight.intensity = 3.2f;
                }
                else if (forgeLevel >= 4)
                {
                    forgeAuraLight.enabled = true;
                    forgeAuraLight.color = new Color(1f, 0.82f, 0.2f); // Aura Emas +4..+7
                    forgeAuraLight.intensity = 2.0f;
                }
                else if (forgeLevel >= 1)
                {
                    forgeAuraLight.enabled = true;
                    forgeAuraLight.color = new Color(0.4f, 0.78f, 1f); // Aura Biru +1..+3
                    forgeAuraLight.intensity = 1.2f;
                }
                else
                {
                    forgeAuraLight.enabled = false;
                }
            }
        }
    }
}
