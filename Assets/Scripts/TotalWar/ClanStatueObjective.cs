using UnityEngine;

namespace ThreeKO
{
    [RequireComponent(typeof(CharacterStats))]
    public class ClanStatueObjective : MonoBehaviour
    {
        public string cityName = "Gerbang Hu Lao";
        public string owningFaction = "Pasukan Dong Zhuo";
        public bool isCaptured = false;

        private CharacterStats _stats;

        private void Awake()
        {
            _stats = GetComponent<CharacterStats>();
            _stats.OnDeath += OnStatueDestroyed;
        }

        private void OnDestroy()
        {
            if (_stats != null) _stats.OnDeath -= OnStatueDestroyed;
        }

        private void OnStatueDestroyed()
        {
            if (isCaptured) return;
            isCaptured = true;
            owningFaction = "CLAN ANDA (WEI)";
            FloatingText3D.Spawn(transform.position + Vector3.up * 4.5f, $"{cityName} BERHASIL DIREBUT!", new Color(1f, 0.85f, 0.15f));

            if (GameManager3KO.Instance != null)
                GameManager3KO.Instance.NotifyCityCaptured(cityName);
        }
    }
}
