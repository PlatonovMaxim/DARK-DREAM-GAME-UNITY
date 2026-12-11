using System;
using System.Collections;
using UnityEngine;

[SelectionBase]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    public event EventHandler OnPlayerDeath;

    [Header("Движение и атака")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private int maxHealth = 50;          // 50 HP для боя
    [SerializeField] private float damageRecoveryTime = 0.5f;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private int attackDamage = 1;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;

    public Vector2 LookDirection { get; private set; } = Vector2.right;

    private int _currentHealth;
    private bool _canTakeDamage = true;
    private bool _isAlive = true;
    private bool _isAttacking = false;

    // Геттеры для боя
    public int MaxHealth => maxHealth;
    public int CurrentHealth => _currentHealth;

    private void Awake()
    {
        Instance = this;
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _currentHealth = maxHealth;
    }

    private void Update()
    {
        if (!_isAlive) return;

        float rawX = Input.GetAxisRaw("Horizontal");
        float rawY = Input.GetAxisRaw("Vertical");

        // запираем диагональ
        if (Mathf.Abs(rawX) > 0.1f && Mathf.Abs(rawY) > 0.1f)
        {
            rawY = 0f;
        }

        _moveInput = new Vector2(rawX, rawY);

        // направление взгляда
        if (_moveInput.sqrMagnitude > 0.1f)
        {
            if (Mathf.Abs(_moveInput.x) > 0.1f)
                LookDirection = new Vector2(Mathf.Sign(_moveInput.x), 0f);
            else if (Mathf.Abs(_moveInput.y) > 0.1f)
                LookDirection = new Vector2(0f, Mathf.Sign(_moveInput.y));
        }

        // "атака" по пробелу — только для анимации, без нанесения урона
        bool isStanding = _moveInput.sqrMagnitude <= 0.1f;
        if (Input.GetKeyDown(KeyCode.Space) && isStanding && !_isAttacking)
        {
            PlayAttackOnlyAnimation();
        }
    }

    private void FixedUpdate()
    {
        if (!_isAlive || _isAttacking) return;

        _rb.MovePosition(_rb.position + _moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    private void PlayAttackOnlyAnimation()
    {
        _isAttacking = true;

        // тут больше не ищем EnemyEntity и не наносим урон
        StartCoroutine(AttackCooldown(0.35f));
        TriggerAttackAnimation();
    }

    private IEnumerator AttackCooldown(float time)
    {
        yield return new WaitForSeconds(time);
        _isAttacking = false;
    }

    private void TriggerAttackAnimation()
    {
        var swordVisual = transform.Find("Sword/SwordVisual")?.GetComponent<SwordVisualAnimator>();
        if (swordVisual != null)
            swordVisual.PlayAttack();

        var visualAnimator = transform.Find("Visual")?.GetComponent<PlayerAnimator>();
        if (visualAnimator != null)
            visualAnimator.PlayAttackAnimation();
    }

    public float GetSpeed() => _moveInput.magnitude;
    public bool IsAlive() => _isAlive;

    public void TakeDamage(int amount)
    {
        if (!_canTakeDamage || !_isAlive) return;

        _currentHealth = Mathf.Max(0, _currentHealth - amount);
        _canTakeDamage = false;
        StartCoroutine(DamageRecovery());

        if (_currentHealth <= 0)
            Die();
    }

    private IEnumerator DamageRecovery()
    {
        yield return new WaitForSeconds(damageRecoveryTime);
        _canTakeDamage = true;
    }

    private void Die()
    {
        _isAlive = false;
        OnPlayerDeath?.Invoke(this, EventArgs.Empty);
    }

    //private void OnDrawGizmosSelected()
    //{
       // Gizmos.color = Color.red;
     //   Gizmos.DrawWireSphere(transform.position, attackRadius);
   // }
}