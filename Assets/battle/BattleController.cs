using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BattleController : MonoBehaviour
{
    [Header("UI Героя")]
    [SerializeField] private TMP_Text heroHPText;

    [Header("UI Врага")]
    [SerializeField] private TMP_Text enemyHPText;
    [SerializeField] private TMP_Text enemyTypeText; // НОВОЕ: показывает тип врага

    [Header("Кубик")]
    [SerializeField] private DiceRoller diceRoller;
    [SerializeField] private Button rollButton;

    [Header("Карты (кнопки)")]
    [SerializeField] private Button cardDamageBuffButton;
    [SerializeField] private Button cardCritButton;
    [SerializeField] private Button cardRiskButton;
    [SerializeField] private Button cardEnemyRerollButton;

    [Header("Визуал карт")]
    [SerializeField] private BattleCardView damageBuffView;
    [SerializeField] private BattleCardView critView;
    [SerializeField] private BattleCardView riskView;
    [SerializeField] private BattleCardView enemyRerollView;

    [Header("Хилка")]
    [SerializeField] private Button healButton;
    [SerializeField] private TMP_Text healCountText;
    [SerializeField] private int healAmount = 10;
    [SerializeField] private int startHealCharges = 1;

    [Header("Damage Popups")]
    [SerializeField] private DamagePopupSpawner popupSpawner;
    [SerializeField] private RectTransform heroDamageAnchor;
    [SerializeField] private RectTransform enemyDamageAnchor;
    [SerializeField] private Color playerDamageColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private Color enemyDamageColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private Color critColor = new Color(1f, 0.5f, 0f, 1f); // оранжевый для крита

    // Карты игрока
    private bool damageBuffActive = false;
    private bool critCardActive = false;
    private bool riskCardActive = false;
    private bool enemyRerollActive = false;
    private bool cardUsedThisTurn = false;

    private int currentHealCharges;

    private int baseDamagePerPoint = 1;
    private int damageBuffValue = 1;
    private float critMultiplier = 2f;
    private float riskLow = 0.7f;
    private float riskHigh = 1.5f;

    // ========== НОВОЕ: состояние врага ==========
    private EnemyType currentEnemyType;
    private bool enemyDamageBuffActive = false;   // враг активировал бафф урона
    private bool enemyCritNextAttack = false;     // враг активировал крит
    private bool enemyHealUsed = false;           // враг использовал хил

    // Параметры Elite врага
    private float eliteCritChance = 0.25f;        // 25% шанс крита
    private float eliteCritMultiplier = 1.5f;     // крит множитель
    private int eliteDamageBuffValue = 2;         // +2 к урону
    private int eliteHealAmount = 15;             // хил врага
    private float eliteHealThreshold = 0.3f;      // хилится когда HP < 30%

    // Параметры Boss врага (ещё круче)
    private float bossCritChance = 0.35f;
    private float bossCritMultiplier = 2f;
    private int bossDamageBuffValue = 3;
    private int bossHealAmount = 25;
    private float bossHealThreshold = 0.4f;
    // ============================================

    private enum BattleState { PlayerTurn, EnemyTurn, Busy }
    private BattleState _state;

    private enum CardType { DamageBuff, Crit, Risk, EnemyReroll }
    private CardType? selectedCard = null;

    private void Start()
    {
        BattleData.PlayerCurrentHP = Mathf.Clamp(BattleData.PlayerCurrentHP, 0, BattleData.PlayerMaxHP);
        BattleData.EnemyCurrentHP = Mathf.Clamp(BattleData.EnemyCurrentHP, 0, BattleData.EnemyMaxHP);

        // НОВОЕ: получаем тип врага
        currentEnemyType = BattleData.CurrentEnemyType;

        UpdateHPTexts();
        UpdateEnemyTypeUI();

        if (rollButton != null)
        {
            rollButton.onClick.RemoveAllListeners();
            rollButton.onClick.AddListener(OnRollDiceClicked);
        }

        if (cardDamageBuffButton != null) cardDamageBuffButton.onClick.RemoveAllListeners();
        if (cardCritButton != null) cardCritButton.onClick.RemoveAllListeners();
        if (cardRiskButton != null) cardRiskButton.onClick.RemoveAllListeners();
        if (cardEnemyRerollButton != null) cardEnemyRerollButton.onClick.RemoveAllListeners();

        currentHealCharges = startHealCharges;
        if (healButton != null)
        {
            healButton.onClick.RemoveAllListeners();
            healButton.onClick.AddListener(OnHealButtonClicked);
        }
        UpdateHealUI();

        if (damageBuffView != null) damageBuffView.OnClick = () => OnCardClick(CardType.DamageBuff, damageBuffView);
        if (critView != null) critView.OnClick = () => OnCardClick(CardType.Crit, critView);
        if (riskView != null) riskView.OnClick = () => OnCardClick(CardType.Risk, riskView);
        if (enemyRerollView != null) enemyRerollView.OnClick = () => OnCardClick(CardType.EnemyReroll, enemyRerollView);

        SetState(BattleState.PlayerTurn);
    }

    // НОВОЕ: показывает тип врага
    private void UpdateEnemyTypeUI()
    {
        if (enemyTypeText == null) return;

        switch (currentEnemyType)
        {
            case EnemyType.Basic:
                enemyTypeText.text = "Враг";
                enemyTypeText.color = Color.white;
                break;
            case EnemyType.Elite:
                enemyTypeText.text = "⚔ Элитный враг ⚔";
                enemyTypeText.color = Color.yellow;
                break;
            case EnemyType.Boss:
                enemyTypeText.text = "💀 БОСС 💀";
                enemyTypeText.color = Color.red;
                break;
        }
    }

    private void UpdateHPTexts()
    {
        if (heroHPText != null)
            heroHPText.text = $"{BattleData.PlayerCurrentHP}/{BattleData.PlayerMaxHP}";
        if (enemyHPText != null)
            enemyHPText.text = $"{BattleData.EnemyCurrentHP}/{BattleData.EnemyMaxHP}";
    }

    private void SetState(BattleState newState)
    {
        _state = newState;

        if (rollButton != null)
            rollButton.interactable = (_state == BattleState.PlayerTurn);

        if (_state == BattleState.PlayerTurn)
            cardUsedThisTurn = false;

        UpdateHealUI();
    }

    // ----- Хилка игрока -----
    private void UpdateHealUI()
    {
        if (healCountText != null)
            healCountText.text = currentHealCharges.ToString();

        if (healButton != null)
            healButton.interactable = (_state == BattleState.PlayerTurn && currentHealCharges > 0);
    }

    private void OnHealButtonClicked()
    {
        if (_state != BattleState.PlayerTurn) return;
        if (currentHealCharges <= 0) return;

        int oldHP = BattleData.PlayerCurrentHP;
        BattleData.PlayerCurrentHP = Mathf.Min(BattleData.PlayerMaxHP, BattleData.PlayerCurrentHP + healAmount);
        int healed = BattleData.PlayerCurrentHP - oldHP;

        if (healed > 0)
        {
            currentHealCharges--;
            UpdateHPTexts();

            if (popupSpawner != null && heroDamageAnchor != null)
                popupSpawner.SpawnHeal(healed, heroDamageAnchor, Color.green);

            UpdateHealUI();
        }
    }

    // ----- Карты игрока -----
    private void OnCardClick(CardType type, BattleCardView view)
    {
        if (_state != BattleState.PlayerTurn) return;
        if (cardUsedThisTurn) return;
        if (view == null || view.IsDisabled) return;

        if (selectedCard == null || selectedCard != type)
        {
            selectedCard = type;
            SetAllCardSelection(false);
            view.SetSelected(true);
            return;
        }

        ActivateCardLogic(type, view);
    }

    private void SetAllCardSelection(bool selected)
    {
        if (damageBuffView != null) damageBuffView.SetSelected(selected && selectedCard == CardType.DamageBuff);
        if (critView != null) critView.SetSelected(selected && selectedCard == CardType.Crit);
        if (riskView != null) riskView.SetSelected(selected && selectedCard == CardType.Risk);
        if (enemyRerollView != null) enemyRerollView.SetSelected(selected && selectedCard == CardType.EnemyReroll);
    }

    private void ActivateCardLogic(CardType type, BattleCardView view)
    {
        switch (type)
        {
            case CardType.DamageBuff:
                if (damageBuffActive) return;
                damageBuffActive = true;
                if (cardDamageBuffButton != null) cardDamageBuffButton.interactable = false;
                break;

            case CardType.Crit:
                if (critCardActive) return;
                critCardActive = true;
                if (cardCritButton != null) cardCritButton.interactable = false;
                break;

            case CardType.Risk:
                if (riskCardActive) return;
                riskCardActive = true;
                if (cardRiskButton != null) cardRiskButton.interactable = false;
                break;

            case CardType.EnemyReroll:
                if (enemyRerollActive) return;
                enemyRerollActive = true;
                if (cardEnemyRerollButton != null) cardEnemyRerollButton.interactable = false;
                break;
        }

        view.SetDisabled(true);
        selectedCard = null;
        cardUsedThisTurn = true;
    }

    // ----- Ход игрока -----
    private void OnRollDiceClicked()
    {
        if (_state != BattleState.PlayerTurn) return;
        StartCoroutine(PlayerAttackRoutine());
    }

    private IEnumerator PlayerAttackRoutine()
    {
        SetState(BattleState.Busy);

        int diceResult = 0;
        if (diceRoller == null) yield break;

        yield return StartCoroutine(diceRoller.RollDiceAndReturn(r => diceResult = r));

        int damage = CalculatePlayerDamage(diceResult);

        if (popupSpawner != null && enemyDamageAnchor != null)
            popupSpawner.SpawnDamage(damage, enemyDamageAnchor, enemyDamageColor);

        BattleData.EnemyCurrentHP = Mathf.Max(0, BattleData.EnemyCurrentHP - damage);
        UpdateHPTexts();

        if (BattleData.EnemyCurrentHP <= 0)
        {
            EndBattle(true);
            yield break;
        }

        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(EnemyTurnRoutine());

        if (BattleData.PlayerCurrentHP > 0)
            SetState(BattleState.PlayerTurn);
    }

    private int CalculatePlayerDamage(int dice)
    {
        int damage = dice * baseDamagePerPoint;

        if (damageBuffActive)
            damage += damageBuffValue;

        if (riskCardActive)
        {
            float mul = Random.value < 0.5f ? riskLow : riskHigh;
            damage = Mathf.RoundToInt(damage * mul);
        }

        if (critCardActive && dice >= 3)
            damage = Mathf.RoundToInt(damage * critMultiplier);

        return Mathf.Max(0, damage);
    }

    // ========== НОВОЕ: Умный ход врага ==========
    private IEnumerator EnemyTurnRoutine()
    {
        SetState(BattleState.Busy);

        // Враг решает, что делать перед атакой
        yield return StartCoroutine(EnemyDecideActions());

        // Атака
        yield return StartCoroutine(EnemyAttackRoutine());
    }

    private IEnumerator EnemyDecideActions()
    {
        if (currentEnemyType == EnemyType.Basic)
            yield break; // обычный враг ничего не делает

        float hpPercent = (float)BattleData.EnemyCurrentHP / BattleData.EnemyMaxHP;

        float healThreshold = currentEnemyType == EnemyType.Boss ? bossHealThreshold : eliteHealThreshold;
        int healAmt = currentEnemyType == EnemyType.Boss ? bossHealAmount : eliteHealAmount;

        // Проверяем хил
        if (!enemyHealUsed && hpPercent < healThreshold)
        {
            enemyHealUsed = true;

            int oldHP = BattleData.EnemyCurrentHP;
            BattleData.EnemyCurrentHP = Mathf.Min(BattleData.EnemyMaxHP, BattleData.EnemyCurrentHP + healAmt);
            int healed = BattleData.EnemyCurrentHP - oldHP;

            if (healed > 0)
            {
                UpdateHPTexts();

                if (popupSpawner != null && enemyDamageAnchor != null)
                    popupSpawner.SpawnHeal(healed, enemyDamageAnchor, Color.green);

                Debug.Log($"Враг использовал хил! +{healed} HP");
                yield return new WaitForSeconds(0.7f);
            }
        }

        // Активируем бафф урона (один раз за бой)
        if (!enemyDamageBuffActive && hpPercent < 0.6f)
        {
            enemyDamageBuffActive = true;
            Debug.Log("Враг активировал бафф урона!");
            yield return new WaitForSeconds(0.3f);
        }

        // Шанс крита на следующую атаку
        float critChance = currentEnemyType == EnemyType.Boss ? bossCritChance : eliteCritChance;
        if (Random.value < critChance)
        {
            enemyCritNextAttack = true;
            Debug.Log("Враг готовит критический удар!");
        }
    }

    private IEnumerator EnemyAttackRoutine()
    {
        int enemyDice = Random.Range(1, 7);

        // Реролл от карты игрока
        if (enemyRerollActive && enemyDice >= 4)
            enemyDice = Random.Range(1, 7);

        int enemyDamage = CalculateEnemyDamage(enemyDice);
        bool wasCrit = enemyCritNextAttack && enemyDice >= 4;

        // Popup с уроном
        if (popupSpawner != null && heroDamageAnchor != null)
        {
            Color dmgColor = wasCrit ? critColor : playerDamageColor;
            popupSpawner.SpawnDamage(enemyDamage, heroDamageAnchor, dmgColor);
        }

        if (wasCrit)
            Debug.Log($"Враг нанёс КРИТ! {enemyDamage} урона");

        BattleData.PlayerCurrentHP = Mathf.Max(0, BattleData.PlayerCurrentHP - enemyDamage);
        UpdateHPTexts();

        // Сбрасываем флаг крита
        enemyCritNextAttack = false;

        if (BattleData.PlayerCurrentHP <= 0)
        {
            EndBattle(false);
            yield break;
        }

        yield return new WaitForSeconds(0.5f);
    }

    private int CalculateEnemyDamage(int dice)
    {
        int damage = dice * baseDamagePerPoint;

        // Бафф урона
        if (enemyDamageBuffActive)
        {
            int buffValue = currentEnemyType == EnemyType.Boss ? bossDamageBuffValue : eliteDamageBuffValue;
            damage += buffValue;
        }

        // Крит
        if (enemyCritNextAttack && dice >= 4)
        {
            float critMult = currentEnemyType == EnemyType.Boss ? bossCritMultiplier : eliteCritMultiplier;
            damage = Mathf.RoundToInt(damage * critMult);
        }

        return Mathf.Max(1, damage);
    }

    // ----- Конец боя -----
    private void EndBattle(bool playerWon)
    {
        SetState(BattleState.Busy);

        if (playerWon && GameSession.Instance != null)
            GameSession.Instance.AddCoins(BattleData.CoinsReward); // НОВОЕ: награда из BattleData

        if (playerWon)
            BattleData.MarkEnemyKilled(BattleData.PendingEnemyKillKey);

        BattleData.ClearPendingEnemy();
        BattleData.BlockEnemyTriggersUntil = Time.time + 0.5f;

        if (ScreenFader.Instance != null)
            ScreenFader.Instance.FadeToScene("GameScene");
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }
}