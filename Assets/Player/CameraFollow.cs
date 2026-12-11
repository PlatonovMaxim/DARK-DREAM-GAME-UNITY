using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Цель")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10f);

    [Header("Границы камеры")]
    [SerializeField] private Collider2D boundsCollider;

    private Camera _camera;
    private float _halfHeight;
    private float _halfWidth;

    private void Start()
    {
        _camera = GetComponent<Camera>();

        // Размер камеры в юнитах
        _halfHeight = _camera.orthographicSize;
        _halfWidth = _halfHeight * _camera.aspect;

        // Автопоиск игрока
        if (target == null && Player.Instance != null)
            target = Player.Instance.transform;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Позиция = позиция игрока + смещение
        Vector3 desiredPosition = target.position + offset;

        // Ограничение по границам
        if (boundsCollider != null)
        {
            Bounds bounds = boundsCollider.bounds;

            // Clamp X
            float minX = bounds.min.x + _halfWidth;
            float maxX = bounds.max.x - _halfWidth;

            // Clamp Y
            float minY = bounds.min.y + _halfHeight;
            float maxY = bounds.max.y - _halfHeight;

            // Если карта меньше камеры — центрируем
            if (minX > maxX)
                desiredPosition.x = bounds.center.x;
            else
                desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);

            if (minY > maxY)
                desiredPosition.y = bounds.center.y;
            else
                desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }

        // Резкое следование (без Lerp = без размытия)
        transform.position = desiredPosition;
    }

    // Рисуем границы в редакторе
    private void OnDrawGizmosSelected()
    {
        if (boundsCollider == null) return;

        // Жёлтый — границы коллайдера
        Gizmos.color = Color.yellow;
        Bounds b = boundsCollider.bounds;
        Gizmos.DrawWireCube(b.center, b.size);

        // Зелёный — реальная зона камеры (с учётом её размера)
        if (_camera != null)
        {
            Gizmos.color = Color.green;
            float camWidth = _halfWidth * 2;
            float camHeight = _halfHeight * 2;
            Vector3 camSize = new Vector3(
                b.size.x - camWidth,
                b.size.y - camHeight,
                0
            );
            if (camSize.x > 0 && camSize.y > 0)
                Gizmos.DrawWireCube(b.center, camSize);
        }
    }
}