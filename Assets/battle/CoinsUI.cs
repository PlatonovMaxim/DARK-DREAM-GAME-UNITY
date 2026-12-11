using TMPro;
using UnityEngine;

public class CoinsUI : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;

    private void Awake()
    {
        if (coinsText == null)
            Debug.LogError($"CoinsUI on {gameObject.name}: coinsText is NULL!");
        else
            Debug.Log($"CoinsUI on {gameObject.name}: coinsText = {coinsText.name}");
    }

    private void Update()
    {
        if (coinsText == null) return;

        int coins = GameSession.Instance != null ? GameSession.Instance.Coins : 0;

        // обновл€ем всегда Ч так мы уберЄм проблему подписок/сцен
        coinsText.text = coins.ToString();

        // ¬ј∆Ќќ: подсветим именно тот объект текста, который обновл€етс€
        // (чтобы ты его увидел в Hierarchy)
        if (Input.GetKeyDown(KeyCode.F8))
        {
            Debug.Log($"[CoinsUI] UPDATE TEXT OBJECT: {coinsText.gameObject.name}  value={coinsText.text}");
            // выделит этот объект в редакторе
#if UNITY_EDITOR
            UnityEditor.Selection.activeObject = coinsText.gameObject;
#endif
        }
    }
}