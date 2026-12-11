using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private Vector3 _baseScale;

    private void Awake()
    {
        _baseScale = transform.localScale;
    }

    private void Update()
    {
        if (Player.Instance == null) return;

        Vector2 lookDir = Player.Instance.LookDirection;

        // Горизонтальный разворот по LookDirection.x
        if (lookDir.x > 0.1f)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(_baseScale.x),
                _baseScale.y,
                _baseScale.z
            );
        }
        else if (lookDir.x < -0.1f)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(_baseScale.x),
                _baseScale.y,
                _baseScale.z
            );
        }
    }
}