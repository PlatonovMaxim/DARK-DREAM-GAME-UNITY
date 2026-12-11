using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float floatUpSpeed = 80f;
    [SerializeField] private float lifetime = 0.8f;
    [SerializeField] private float xJitter = 25f;
    [SerializeField] private float fadeStart = 0.25f;

    private RectTransform _rt;
    private CanvasGroup _cg;
    private TMP_Text _text;
    private float _time;
    private Vector2 _vel;

    private void Awake()
    {
        _rt = GetComponent<RectTransform>();
        _text = GetComponent<TMP_Text>();
        _cg = GetComponent<CanvasGroup>();
        if (_cg == null) _cg = gameObject.AddComponent<CanvasGroup>();

        _vel = new Vector2(Random.Range(-xJitter, xJitter), floatUpSpeed);
    }

    public void Init(int amount, Color color, string prefix)
    {
        _text.text = $"{prefix}{amount}";
        _text.color = color;
    }

    private void Update()
    {
        _time += Time.unscaledDeltaTime;
        _rt.anchoredPosition += _vel * Time.unscaledDeltaTime;

        float fadeT = Mathf.InverseLerp(lifetime * fadeStart, lifetime, _time);
        _cg.alpha = 1f - fadeT;

        if (_time >= lifetime) Destroy(gameObject);
    }
}