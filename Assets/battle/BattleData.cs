using System.Collections.Generic;
using UnityEngine;

public static class BattleData
{
    public static int PlayerMaxHP = 50;
    public static int PlayerCurrentHP = 50;

    public static int EnemyMaxHP = 50;
    public static int EnemyCurrentHP = 50;

    public static string EnemyId = "default";

    // НОВОЕ: тип врага
    public static EnemyType CurrentEnemyType = EnemyType.Basic;

    // НОВОЕ: награда за победу (разная у разных врагов)
    public static int CoinsReward = 5;

    // --- возврат игрока ---
    public static bool HasReturnPosition = false;
    public static Vector3 ReturnPlayerPosition = Vector3.zero;

    public static float BlockEnemyTriggersUntil = 0f;

    private static readonly HashSet<string> Flags = new HashSet<string>();

    public static void SetFlag(string key)
    {
        if (!string.IsNullOrEmpty(key))
            Flags.Add(key);
    }

    public static bool HasFlag(string key)
    {
        return !string.IsNullOrEmpty(key) && Flags.Contains(key);
    }

    public static void MarkEnemyKilled(string key) => SetFlag(key);
    public static bool IsEnemyKilled(string key) => HasFlag(key);

    public static string PendingEnemyKillKey = null;

    public static void ClearPendingEnemy()
    {
        PendingEnemyKillKey = null;
    }
}