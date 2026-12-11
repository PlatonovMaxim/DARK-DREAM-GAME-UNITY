using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CircleCollider2D))]
public class EnemyBattleTrigger : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] private int enemyMaxHP = 50;
    [SerializeField] private EnemyType enemyType = EnemyType.Basic;

    [Header("Reward")]
    [SerializeField] private int coinsReward = 5;

    [Tooltip("”никальный id врага (enemy_01, enemy_02...).")]
    [SerializeField] private string enemyId = "enemy_01";

    [Header("Battle Activation Radius")]
    [Min(0.1f)]
    [SerializeField] private float activationRadius = 1.5f;

    private bool _battleStarted = false;
    private string KillFlagKey => $"killed_{enemyId}";

    private void Awake()
    {
        // ƒ≈Ѕј√: смотрим что происходит
        Debug.Log($"[{gameObject.name}] Awake. enemyId={enemyId}, KillFlagKey={KillFlagKey}");
        Debug.Log($"[{gameObject.name}] IsEnemyKilled({KillFlagKey}) = {BattleData.IsEnemyKilled(KillFlagKey)}");
        Debug.Log($"[{gameObject.name}] PendingEnemyKillKey = {BattleData.PendingEnemyKillKey}");

        if (BattleData.IsEnemyKilled(KillFlagKey))
        {
            Debug.Log($"[{gameObject.name}] ”ƒјЋяё—№ потому что убит!");
            Destroy(gameObject);
            return;
        }

        Debug.Log($"[{gameObject.name}] ќстаюсь живым");
        ApplyRadius();
    }

    private void Reset() => ApplyRadius();
    private void OnValidate() => ApplyRadius();

    private void ApplyRadius()
    {
        var col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = Mathf.Max(0.1f, activationRadius);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_battleStarted) return;
        if (!other.CompareTag("Player")) return;
        if (Time.time < BattleData.BlockEnemyTriggersUntil) return;

        _battleStarted = true;

        Debug.Log($"[{gameObject.name}] Ќачинаю бой! KillFlagKey={KillFlagKey}");

        BattleData.HasReturnPosition = true;
        BattleData.ReturnPlayerPosition = other.transform.position;

        if (Player.Instance != null)
        {
            BattleData.PlayerMaxHP = Player.Instance.MaxHealth;
            BattleData.PlayerCurrentHP = Player.Instance.CurrentHealth;
        }
        else
        {
            BattleData.PlayerMaxHP = 50;
            BattleData.PlayerCurrentHP = 50;
        }

        BattleData.EnemyMaxHP = enemyMaxHP;
        BattleData.EnemyCurrentHP = enemyMaxHP;
        BattleData.EnemyId = enemyId;
        BattleData.CurrentEnemyType = enemyType;
        BattleData.CoinsReward = coinsReward;
        BattleData.PendingEnemyKillKey = KillFlagKey;

        Debug.Log($"[{gameObject.name}] —охранил PendingEnemyKillKey={BattleData.PendingEnemyKillKey}");

        if (ScreenFader.Instance != null)
            ScreenFader.Instance.FadeToScene("BattleScene");
        else
            SceneManager.LoadScene("BattleScene");
    }

    private void OnDrawGizmosSelected()
    {
        switch (enemyType)
        {
            case EnemyType.Basic:
                Gizmos.color = Color.magenta;
                break;
            case EnemyType.Elite:
                Gizmos.color = Color.yellow;
                break;
            case EnemyType.Boss:
                Gizmos.color = Color.red;
                break;
        }
        Gizmos.DrawWireSphere(transform.position, activationRadius);
    }
}