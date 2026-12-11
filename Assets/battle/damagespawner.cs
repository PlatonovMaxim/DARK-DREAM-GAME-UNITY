using UnityEngine;

public class DamagePopupSpawner : MonoBehaviour
{
    [SerializeField] private RectTransform popupParent; // обычно INTERFACE (RectTransform)
    [SerializeField] private DamagePopup popupPrefab;   // prefab DamagePopup

    public void SpawnDamage(int amount, RectTransform anchor, Color color)
    {
        if (popupParent == null || popupPrefab == null || anchor == null)
        {
            Debug.LogWarning("DamagePopupSpawner: missing references");
            return;
        }

        DamagePopup popup = Instantiate(popupPrefab, popupParent);
        RectTransform rt = popup.GetComponent<RectTransform>();

        // ставим в точку anchor (в мировых координатах UI)
        rt.position = anchor.position;

        popup.Init(amount, color, "-");
    }

    public void SpawnHeal(int amount, RectTransform anchor, Color color)
    {
        if (popupParent == null || popupPrefab == null || anchor == null) return;

        DamagePopup popup = Instantiate(popupPrefab, popupParent);
        RectTransform rt = popup.GetComponent<RectTransform>();
        rt.position = anchor.position;

        popup.Init(amount, color, "+");
    }
}