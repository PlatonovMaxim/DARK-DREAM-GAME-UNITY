using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CoinPickup : MonoBehaviour
{
    [Header("Coin")]
    [SerializeField] private int value = 1;

    [Tooltip("Уникальный id монеты. Должен быть разным у каждой монеты на карте (coin_01, coin_02...).")]
    [SerializeField] private string coinId = "coin_01";

    private string CoinKey => $"coin_{coinId}";

    private void Awake()
    {
        // Если уже собрана — удаляем сразу при загрузке сцены
        if (BattleData.HasFlag(CoinKey))
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameSession.Instance != null)
            GameSession.Instance.AddCoins(value);

        // Помечаем как собранную (до перезапуска игры)
        BattleData.SetFlag(CoinKey);

        Destroy(gameObject);
    }
}