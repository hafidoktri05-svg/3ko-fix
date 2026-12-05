using UnityEngine;

namespace ThreeKO
{
    public static class SaveSystem3KO
    {
        private const string KeySaved = "3KO_HasSave";

        public static void SaveProgress(CharacterStats stats)
        {
            if (stats == null) return;
            PlayerPrefs.SetInt(KeySaved, 1);
            PlayerPrefs.SetInt("3KO_Job", (int)stats.currentJob);
            PlayerPrefs.SetInt("3KO_Level", stats.level);
            PlayerPrefs.SetFloat("3KO_Exp", stats.currentExp);
            PlayerPrefs.SetFloat("3KO_ExpNext", stats.expToNextLevel);
            PlayerPrefs.SetInt("3KO_Gold", stats.gold);
            PlayerPrefs.SetInt("3KO_Forge", stats.weaponForgeLevel);
            PlayerPrefs.SetInt("3KO_HpPot", stats.hpPotions);
            PlayerPrefs.SetInt("3KO_MpPot", stats.mpPotions);
            PlayerPrefs.Save();
        }

        public static void LoadProgress(CharacterStats stats)
        {
            if (stats == null || PlayerPrefs.GetInt(KeySaved, 0) == 0) return;
            stats.level = Mathf.Max(1, PlayerPrefs.GetInt("3KO_Level", 1));
            stats.currentExp = PlayerPrefs.GetFloat("3KO_Exp", 0f);
            stats.expToNextLevel = Mathf.Max(100f, PlayerPrefs.GetFloat("3KO_ExpNext", 100f));
            stats.gold = PlayerPrefs.GetInt("3KO_Gold", 500);
            stats.weaponForgeLevel = Mathf.Clamp(PlayerPrefs.GetInt("3KO_Forge", 0), 0, 10);
            stats.hpPotions = PlayerPrefs.GetInt("3KO_HpPot", 5);
            stats.mpPotions = PlayerPrefs.GetInt("3KO_MpPot", 5);
            JobType savedJob = (JobType)Mathf.Clamp(PlayerPrefs.GetInt("3KO_Job", 0), 0, 4);
            stats.ApplyJob(savedJob, true);
        }
    }
}
