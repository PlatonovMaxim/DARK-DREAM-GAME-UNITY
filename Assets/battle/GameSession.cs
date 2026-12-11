using System;
using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    public event Action<int> OnCoinsChanged;

    [SerializeField] private int coins = 0;
    public int Coins => coins;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogWarning("GameSession: второй экземпл€р найден, удал€ю его");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // ¬ј∆Ќќ: должен быть root, иначе DontDestroyOnLoad ругаетс€
        transform.SetParent(null);

        DontDestroyOnLoad(gameObject);

        Debug.Log("GameSession.Awake: создан. Coins = " + coins);
    }

    private void Start()
    {
        Debug.Log("GameSession.Start: отправл€ю OnCoinsChanged = " + coins);
        OnCoinsChanged?.Invoke(coins);
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        coins += amount;
        Debug.Log("GameSession.AddCoins: +" + amount + " => " + coins);

        OnCoinsChanged?.Invoke(coins);
    }

    public void SetCoins(int value)
    {
        coins = Mathf.Max(0, value);
        Debug.Log("GameSession.SetCoins => " + coins);

        OnCoinsChanged?.Invoke(coins);
    }
}