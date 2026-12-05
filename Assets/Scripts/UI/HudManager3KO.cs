using UnityEngine;
using UnityEngine.UI;

namespace ThreeKO
{
    public class HudManager3KO : MonoBehaviour
    {
        public GameManager3KO gameManager;
        public CharacterStats playerStats;
        public PlayerController3KO playerController;
        public SkillSystem3KO skillSystem;
        public ClanStatueObjective warStatue;

        public Text infoHeaderText;
        public Image hpFill;
        public Image mpFill;
        public Image expFill;
        public Text warStatusText;
        public Text bannerText;
        public Text hpPotLabel;
        public Text mpPotLabel;
        public Text forgeBtnLabel;

        public Button basicAttackButton;
        public Button sprintButton;
        public Button jumpButton;
        public Button switchJobButton;
        public Button autoBattleButton;
        public Button forgeWeaponButton;
        public Button hpPotButton;
        public Button mpPotButton;
        public Button soldierAttackButton;
        public Button soldierDefendButton;
        public Button soldierFollowButton;

        public Button[] skillButtons = new Button[6];
        public Text[] skillButtonLabels = new Text[6];
        public Image[] skillCooldownOverlays = new Image[6];

        private float _bannerTimer = 0f;

        private void Start()
        {
            BindAllButtons();
            RefreshJobLabels();
        }

        private void BindAllButtons()
        {
            if (basicAttackButton != null && skillSystem != null)
                basicAttackButton.onClick.AddListener(() => skillSystem.CastBasicAttack());

            if (sprintButton != null && playerController != null)
                sprintButton.onClick.AddListener(() => playerController.TriggerSprintDash());

            if (jumpButton != null && playerController != null)
                jumpButton.onClick.AddListener(() => playerController.TriggerJump());

            if (switchJobButton != null && gameManager != null)
                switchJobButton.onClick.AddListener(() => gameManager.CycleJob());

            if (autoBattleButton != null && playerController != null)
                autoBattleButton.onClick.AddListener(() => playerController.ToggleAutoBattle());

            if (forgeWeaponButton != null && gameManager != null)
                forgeWeaponButton.onClick.AddListener(() => gameManager.ForgeWeapon());

            if (hpPotButton != null && playerStats != null)
                hpPotButton.onClick.AddListener(() => playerStats.UseHpPotion());

            if (mpPotButton != null && playerStats != null)
                mpPotButton.onClick.AddListener(() => playerStats.UseMpPotion());

            if (soldierAttackButton != null && gameManager != null)
                soldierAttackButton.onClick.AddListener(() => gameManager.CommandAllSoldiers(SoldierOrder.Attack));

            if (soldierDefendButton != null && gameManager != null)
                soldierDefendButton.onClick.AddListener(() => gameManager.CommandAllSoldiers(SoldierOrder.Defend));

            if (soldierFollowButton != null && gameManager != null)
                soldierFollowButton.onClick.AddListener(() => gameManager.CommandAllSoldiers(SoldierOrder.Follow));

            if (skillButtons != null && skillSystem != null)
            {
                for (int i = 0; i < skillButtons.Length; i++)
                {
                    int idx = i;
                    if (skillButtons[idx] != null)
                        skillButtons[idx].onClick.AddListener(() => skillSystem.CastSkill(idx));
                }
            }
        }

        private void Update()
        {
            if (playerStats != null)
            {
                if (hpFill != null) hpFill.fillAmount = Mathf.Clamp01(playerStats.currentHp / Mathf.Max(1f, playerStats.maxHp));
                if (mpFill != null) mpFill.fillAmount = Mathf.Clamp01(playerStats.currentMp / Mathf.Max(1f, playerStats.maxMp));
                if (expFill != null) expFill.fillAmount = Mathf.Clamp01(playerStats.currentExp / Mathf.Max(1f, playerStats.expToNextLevel));

                if (infoHeaderText != null)
                {
                    string autoTag = (playerController != null && playerController.autoBattleEnabled) ? " [AUTO]" : "";
                    infoHeaderText.text = $"Lv.{playerStats.level} {JobDatabase.GetJob(playerStats.currentJob).displayName} (+{playerStats.weaponForgeLevel}){autoTag} | {playerStats.gold}G\n" +
                                          $"HP {Mathf.RoundToInt(playerStats.currentHp)}/{Mathf.RoundToInt(playerStats.maxHp)}   MP {Mathf.RoundToInt(playerStats.currentMp)}/{Mathf.RoundToInt(playerStats.maxMp)}";
                }

                if (hpPotLabel != null) hpPotLabel.text = $"HP Pot\n({playerStats.hpPotions})";
                if (mpPotLabel != null) mpPotLabel.text = $"MP Pot\n({playerStats.mpPotions})";
                if (forgeBtnLabel != null) forgeBtnLabel.text = $"Tempa +{playerStats.weaponForgeLevel}";
            }

            if (skillSystem != null)
            {
                for (int i = 0; i < 6; i++)
                {
                    if (skillCooldownOverlays != null && i < skillCooldownOverlays.Length && skillCooldownOverlays[i] != null)
                        skillCooldownOverlays[i].fillAmount = skillSystem.GetCooldownNormalized(i);
                }
            }

            if (warStatue != null && warStatusText != null)
            {
                CharacterStats st = warStatue.GetComponent<CharacterStats>();
                int hpPct = st != null ? Mathf.RoundToInt(100f * st.currentHp / Mathf.Max(1f, st.maxHp)) : 0;
                warStatusText.text = warStatue.isCaptured
                    ? $"TOTAL WAR: {warStatue.cityName} [DIKUASAI]"
                    : $"TOTAL WAR: Patung {warStatue.cityName} ({hpPct}%)";
            }

            if (_bannerTimer > 0f)
            {
                _bannerTimer -= Time.deltaTime;
                if (_bannerTimer <= 0f && bannerText != null) bannerText.text = "";
            }
        }

        public void RefreshJobLabels()
        {
            if (playerStats == null || skillButtonLabels == null) return;
            JobDefinition def = JobDatabase.GetJob(playerStats.currentJob);
            for (int i = 0; i < skillButtonLabels.Length && i < def.skills.Count; i++)
            {
                if (skillButtonLabels[i] != null)
                    skillButtonLabels[i].text = $"{def.skills[i].shortLabel}\n{def.skills[i].skillName.Split(' ')[0]}";
            }
        }

        public void ShowWarBanner(string msg)
        {
            if (bannerText != null)
            {
                bannerText.text = msg;
                _bannerTimer = 4.5f;
            }
        }
    }
}
