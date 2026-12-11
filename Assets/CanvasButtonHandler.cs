using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class CanvasButtonHandler : MonoBehaviour, IPointerClickHandler
{
    // Событие клика
    public event Action onClick;

    // Вызывается при клике на объект
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            onClick?.Invoke();
        }
    }
}
