using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BattleCardView : MonoBehaviour, IPointerClickHandler
{
    [Header("ƒвижение")]
    public float raisedOffset = 170f;   // насколько вверх выезжает карта
    public float moveSpeed = 20f;       // скорость анимации движени€

    [Header("÷вета")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.white;
    public Color disabledColor = Color.white;

    // —обытие одного клика Ч BattleController решает, что делать (подн€ть/активировать)
    public System.Action OnClick;

    private RectTransform _rectTransform;
    private Image _image;

    private float _baseY;
    private float _targetY;

    private bool _isSelected = false;
    private bool _isDisabled = false;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _image = GetComponent<Image>();

        _baseY = _rectTransform.anchoredPosition.y;
        _targetY = _baseY;

        Debug.Log($"BattleCardView.Awake: {gameObject.name}, baseY = {_baseY}");
    }

    private void Update()
    {
        // ѕлавно т€нем карту к целевому Y
        Vector2 pos = _rectTransform.anchoredPosition;
        pos.y = Mathf.Lerp(pos.y, _targetY, Time.deltaTime * moveSpeed);
        _rectTransform.anchoredPosition = pos;
    }

    public void SetSelected(bool selected)
    {
        if (_isDisabled) return;

        _isSelected = selected;
        _targetY = _isSelected ? _baseY + raisedOffset : _baseY;
        UpdateColor();

        Debug.Log($"BattleCardView.SetSelected: {gameObject.name}, selected={_isSelected}, targetY={_targetY}");
    }

    public void SetDisabled(bool disabled)
    {
        _isDisabled = disabled;
        if (_isDisabled)
        {
            _isSelected = false;
            _targetY = _baseY;
        }
        UpdateColor();

        Debug.Log($"BattleCardView.SetDisabled: {gameObject.name}, disabled={_isDisabled}");
    }

    private void UpdateColor()
    {
        if (_image == null) return;

        if (_isDisabled)
            _image.color = disabledColor;
        else if (_isSelected)
            _image.color = selectedColor;
        else
            _image.color = normalColor;
    }

    public bool IsSelected => _isSelected;
    public bool IsDisabled => _isDisabled;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_isDisabled) return;

        Debug.Log($"BattleCardView.OnPointerClick: {gameObject.name}");
        OnClick?.Invoke();
    }
}