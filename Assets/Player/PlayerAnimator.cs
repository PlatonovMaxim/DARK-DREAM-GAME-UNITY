using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator _animator;

    // Параметры аниматора
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int Horizontal = Animator.StringToHash("Horizontal");
    private static readonly int Vertical = Animator.StringToHash("Vertical");
    private static readonly int Attack = Animator.StringToHash("attack");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Player.Instance == null || !Player.Instance.IsAlive())
        {
            _animator.SetFloat(Speed, 0f);
            return;
        }

        // Скорость: 0 если стоим, 1 если есть движение
        float speed = Player.Instance.GetSpeed();
        _animator.SetFloat(Speed, speed);

        // Направление для Blend Tree (4‑направленное)
        Vector2 lookDir = Player.Instance.LookDirection;
        _animator.SetFloat(Horizontal, lookDir.x);
        _animator.SetFloat(Vertical, lookDir.y);
    }

    // Вызывается из Player.cs, чтобы воспроизвести замах рукой
    public void PlayAttackAnimation()
    {
        _animator.SetTrigger(Attack);
    }
}