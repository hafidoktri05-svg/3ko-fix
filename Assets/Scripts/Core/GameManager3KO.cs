using System.Collections.Generic;
using UnityEngine;

namespace ThreeKO
{
    public class GameManager3KO : MonoBehaviour
    {
        public static GameManager3KO Instance { get; private set; }

        public CharacterStats playerStats;
        public PlayerController3KO playerController;
        public HudManager3KO hudManager;
        public ClanStatueObjective warStatue;
        public Vector3 playerRespawnPoint = new Vector3(0f, 1f, -24f);

        private List<SoldierAI> _soldiers = new List<SoldierAI>();

        private void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }

        private void Start()
        {
            RefreshSoldiers();
            if (playerStats != null) playerStats.OnDeath += HandlePlayerDeath;
            if (hudManager != null) hudManager.RefreshJobLabels();
        }

        private void OnDestroy()
        {
            if (playerStats != null) playerStats.OnDeath -= HandlePlayerDeath;
        }

        public void RefreshSoldiers()
        {
            _soldiers.Clear();
            _soldiers.AddRange(FindObjectsOfType<SoldierAI>());
        }

        public void CycleJob()
        {
            if (playerStats == null) return;
            int next = ((int)playerStats.currentJob + 1) % 5;
            playerStats.ApplyJob((JobType)next, true);
            SaveSystem3KO.SaveProgress(playerStats);
            FloatingText3D.Spawn(playerStats.transform.position + Vector3.up * 2.6f, $"Job: {JobDatabase.GetJob((JobType)next).displayName}", new Color(1f, 0.85f, 0.25f));
            if (hudManager != null) hudManager.RefreshJobLabels();
        }

        public void ForgeWeapon()
        {
            if (playerStats == null) return;
            playerStats.TryForgeWeapon(out string msg);
            if (hudManager != null) hudManager.ShowWarBanner(msg);
        }

        public void CommandAllSoldiers(SoldierOrder order)
        {
            RefreshSoldiers();
            foreach (var s in _soldiers)
            {
                if (s != null) s.SetOrder(order);
            }
            if (playerStats != null)
                FloatingText3D.Spawn(playerStats.transform.position + Vector3.up * 2.4f, $"Prajurit: {order}", new Color(0.45f, 0.85f, 1f));
        }

        public void NotifyCityCaptured(string cityName)
        {
            if (playerStats != null) playerStats.GainExpAndGold(500f, 1000);
            if (hudManager != null)
                hudManager.ShowWarBanner($"TOTAL WAR MENANG! {cityName} dikuasai (+1000 Gold)!");
        }

        private void HandlePlayerDeath()
        {
            Invoke(nameof(RespawnPlayer), 3.5f);
            if (hudManager != null)
                hudManager.ShowWarBanner("Karakter gugur! Bangkit kembali di Kota Luo Yang...");
        }

        private void RespawnPlayer()
        {
            if (playerStats != null) playerStats.ReviveFull(playerRespawnPoint);
        }
    }
}
