using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DiceRoller : MonoBehaviour
{
    [Header("UI Elements")]
    public Image diceImage;        // Image sam_kubik
    public Button rollButton;      // knopka_kubik

    [Header("Dice Sprites (1–6)")]
    public Sprite[] diceFaces;     // cube1..cube6 (size = 6)

    [Header("Animation Sprites")]
    public Sprite[] animationFrames;  // CubeAnimation_0..5

    [Header("Animation Settings")]
    public float animationSpeed = 0.1f;

    private void Start()
    {
        // ВАЖНО: ничего тут не подписываем. Кнопкой рулит BattleController.
        Debug.Log("DiceRoller.Start: инициализирован");
        // rollButton.onClick.AddListener(RollDice);
    }

    // Старый метод — если захочешь просто покрутить без боя
    public void RollDice()
    {
        Debug.Log("DiceRoller.RollDice: вызван напрямую");
        StartCoroutine(DiceRollRoutine(null));
    }

    // Основной метод для BattleController
    public IEnumerator RollDiceAndReturn(Action<int> onFinished)
    {
        Debug.Log("DiceRoller.RollDiceAndReturn: запускаем корутину");
        yield return StartCoroutine(DiceRollRoutine(onFinished));
    }

    private IEnumerator DiceRollRoutine(Action<int> onFinished)
    {
        Debug.Log("DiceRoller: старт рутины DiceRollRoutine");

        if (rollButton != null)
            rollButton.interactable = false;

        // Анимация броска
        for (int i = 0; i < animationFrames.Length; i++)
        {
            if (diceImage != null && animationFrames[i] != null)
                diceImage.sprite = animationFrames[i];

            yield return new WaitForSeconds(animationSpeed);
        }

        // Итоговое число
        int result = UnityEngine.Random.Range(1, 7);

        if (diceImage != null && diceFaces != null && diceFaces.Length >= result)
            diceImage.sprite = diceFaces[result - 1];

        Debug.Log($"DiceRoller: Кубик выпал: {result}");

        if (rollButton != null)
            rollButton.interactable = true;

        onFinished?.Invoke(result);
    }
}