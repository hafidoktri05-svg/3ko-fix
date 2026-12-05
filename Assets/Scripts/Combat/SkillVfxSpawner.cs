using System.Collections;
using UnityEngine;

namespace ThreeKO
{
    public class SkillVfxSpawner : MonoBehaviour
    {
        private static SkillVfxSpawner _instance;

        public static SkillVfxSpawner Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("SkillVfxSpawner");
                    _instance = go.AddComponent<SkillVfxSpawner>();
                }
                return _instance;
            }
        }

        private Material CreateSafeVfxMaterial(Color color)
        {
            Shader s = Shader.Find("Particles/Standard Unlit");
            if (s == null) s = Shader.Find("Sprites/Default");
            if (s == null) s = Shader.Find("Standard");

            Material m = new Material(s);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            return m;
        }

        public void SpawnSkillEffect(SkillEffectType type, Vector3 origin, Vector3 targetPos, float radius, Color color)
        {
            GameObject fx = new GameObject($"VFX_{type}");
            fx.transform.position = (type == SkillEffectType.FireMeteor || type == SkillEffectType.LightningStrike)
                ? targetPos + Vector3.up * 0.25f
                : origin + Vector3.up * 1.1f;

            ParticleSystem ps = fx.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.65f;
            main.startLifetime = 0.55f;
            main.startSpeed = (type == SkillEffectType.PiercingThrust || type == SkillEffectType.QiWave) ? 14f : 6.5f;
            main.startSize = Mathf.Clamp(radius * 0.22f, 0.35f, 1.4f);
            main.startColor = color;
            main.loop = false;
            main.stopAction = ParticleSystemStopAction.Destroy;

            var emission = ps.emission;
            emission.enabled = true;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.Clamp(radius * 12, 18, 60)) });

            var shape = ps.shape;
            if (type == SkillEffectType.AreaWhirlwind || type == SkillEffectType.HealAura || type == SkillEffectType.BuffWarCry)
            {
                shape.shapeType = ParticleSystemShapeType.Circle;
                shape.radius = Mathf.Max(1.2f, radius * 0.65f);
                fx.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            }
            else if (type == SkillEffectType.PiercingThrust || type == SkillEffectType.QiWave)
            {
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.angle = 12f;
                Vector3 dir = targetPos - origin;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f) fx.transform.rotation = Quaternion.LookRotation(dir.normalized);
            }
            else
            {
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.radius = Mathf.Max(0.8f, radius * 0.4f);
            }

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = CreateSafeVfxMaterial(color);

            Light flash = fx.AddComponent<Light>();
            flash.color = color;
            flash.intensity = 4.2f;
            flash.range = Mathf.Max(6f, radius * 2.2f);
            StartCoroutine(FadeLight(flash, 0.45f));

            ps.Play();
            Destroy(fx, 1.8f);
        }

        private IEnumerator FadeLight(Light l, float duration)
        {
            float t = 0f;
            float startIntensity = l.intensity;
            while (t < duration && l != null)
            {
                t += Time.deltaTime;
                l.intensity = Mathf.Lerp(startIntensity, 0f, t / duration);
                yield return null;
            }
        }
    }
}
