using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class SwordVisualAnimator : MonoBehaviour
{
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    // Параметр атаки в Animator
    private static readonly int Attack = Animator.StringToHash("attack");

    [Header("Положение меча за спиной")]
    [Tooltip("Смещение меча, когда персонаж смотрит вправо")]
    [SerializeField] private Vector2 rightSideOffset = new(0.35f, -0.25f);
    [Tooltip("Смещение меча, когда персонаж смотрит влево")]
    [SerializeField] private Vector2 leftSideOffset = new(-0.35f, -0.25f);

    [Header("Угол наклона меча за спиной (в градусах)")]
    [SerializeField] private float rightRotationZ = 0f;
    [SerializeField] private float leftRotationZ = 0f;

    [Header("Порядок прорисовки")]
    [SerializeField] private int behindOrder = -1;  // за спиной
    [SerializeField] private int frontOrder = 5;    // поверх персонажа при атаке

    [Header("Параметры атаки")]
    [Tooltip("Сколько времени меч остаётся поверх персонажа после начала атаки")]
    [SerializeField] private float attackDisplayTime = 0.35f;

    private Vector3 _baseScale;
    private bool _lookRight = true;
    private bool _isAttacking = false;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _baseScale = transform.localScale;
        _spriteRenderer.sortingOrder = behindOrder;
    }

    private void Update()
    {
        if (Player.Instance == null || !Player.Instance.IsAlive())
            return;

        // Пока не идёт удар, обновляем положение/сторону меча за спиной
        if (!_isAttacking)
            UpdateIdleSwordPosition();
    }

    public void PlayAttack()
    {
        // Во время атаки меч поверх персонажа
        _spriteRenderer.sortingOrder = frontOrder;
        _isAttacking = true;
        _animator.SetTrigger(Attack);

        StopAllCoroutines();
        StartCoroutine(ReturnSwordBehind());
    }

    private IEnumerator ReturnSwordBehind()
    {
        // Через заданное время вернуть меч за спину
        yield return new WaitForSeconds(attackDisplayTime);
        _spriteRenderer.sortingOrder = behindOrder;
        _isAttacking = false;
    }

    private void UpdateIdleSwordPosition()
    {
        if (Player.Instance == null) return;

        Vector2 lookDir = Player.Instance.LookDirection;

        // Выбираем сторону по X, как у PlayerVisual
        bool lookRight = _lookRight;
        if (lookDir.x > 0.1f) lookRight = true;
        else if (lookDir.x < -0.1f) lookRight = false;
        // при чисто вертикальном взгляде оставляем предыдущую сторону

        if (lookRight != _lookRight)
            _lookRight = lookRight;

        Vector3 localPos = transform.localPosition;
        localPos.x = _lookRight ? rightSideOffset.x : leftSideOffset.x;
        localPos.y = _lookRight ? rightSideOffset.y : leftSideOffset.y;
        transform.localPosition = localPos;

        float rotationZ = _lookRight ? rightRotationZ : leftRotationZ;
        transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);

        transform.localScale = _baseScale;
    }
}