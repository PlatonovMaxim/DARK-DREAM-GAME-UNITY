using UnityEngine;
using UnityEngine.UI;

public class UIButtonNormalizer : MonoBehaviour
{
    public Vector2 buttonSize = new Vector2(200, 50); // единый размер кнопок

    void Start()
    {
        Button[] buttons = FindObjectsOfType<Button>(true); // включаем неактивные
        foreach (Button btn in buttons)
        {
            RectTransform rt = btn.GetComponent<RectTransform>();
            if (rt != null)
            {
                // Центрируем якоря
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);

                // Задаем размер
                rt.sizeDelta = buttonSize;

                // Можно дополнительно выровнять позицию
                rt.anchoredPosition = Vector2.zero; // или задавай своё смещение
            }
        }
    }
}
