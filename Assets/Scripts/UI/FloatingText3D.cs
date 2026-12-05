using UnityEngine;

namespace ThreeKO
{
    public class FloatingText3D : MonoBehaviour
    {
        private float _life = 1.0f;
        private float _timer = 0f;
        private TextMesh _tm;

        public static void Spawn(Vector3 worldPos, string text, Color color)
        {
            GameObject go = new GameObject("FloatingText");
            go.transform.position = worldPos + new Vector3(Random.Range(-0.35f, 0.35f), 0f, Random.Range(-0.35f, 0.35f));

            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 36;
            tm.characterSize = 0.085f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;
            tm.fontStyle = FontStyle.Bold;

            FloatingText3D ft = go.AddComponent<FloatingText3D>();
            ft._tm = tm;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            transform.position += Vector3.up * 1.15f * Time.deltaTime;

            if (Camera.main != null)
                transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);

            if (_tm != null)
            {
                Color c = _tm.color;
                c.a = Mathf.Clamp01(1f - (_timer / _life));
                _tm.color = c;
            }

            if (_timer >= _life) Destroy(gameObject);
        }
    }
}
