using UnityEngine;
using UnityEngine.EventSystems;

public class SettingsButtonController : MonoBehaviour, IPointerClickHandler
{
    public GameObject settingsPanel; // Панель настроек

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        if (settingsPanel == null)
        {
            Debug.LogError("[Settings] SettingsPanel не присвоен!");
            return;
        }

        Debug.Log("[Settings] Клик по кнопке Настройки.");
        Debug.Log($"[Settings] Панель activeSelf до клика: {settingsPanel.activeSelf}");

        // Активируем панель
        settingsPanel.SetActive(true);

        // Проверяем CanvasGroup, если есть
        CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            Debug.Log($"[Settings] CanvasGroup найден: alpha={cg.alpha}, interactable={cg.interactable}, blocksRaycasts={cg.blocksRaycasts}");
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }
        else
        {
            Debug.Log("[Settings] CanvasGroup не найден, пропускаем настройки прозрачности и взаимодействия.");
        }

        // Проверяем RectTransform
        RectTransform rt = settingsPanel.GetComponent<RectTransform>();
        if (rt != null)
        {
            Debug.Log($"[Settings] RectTransform position={rt.anchoredPosition}, size={rt.rect.size}, anchors min={rt.anchorMin}, max={rt.anchorMax}");
        }
        else
        {
            Debug.LogWarning("[Settings] RectTransform не найден!");
        }

        // Проверяем дочерние объекты
        int childCount = settingsPanel.transform.childCount;
        for (int i = 0; i < childCount; i++)
        {
            GameObject child = settingsPanel.transform.GetChild(i).gameObject;
            Debug.Log($"[Settings] Дочерний объект {i}: {child.name}, activeSelf={child.activeSelf}");
        }

        Debug.Log($"[Settings] Панель activeSelf после клика: {settingsPanel.activeSelf}");
    }
}
