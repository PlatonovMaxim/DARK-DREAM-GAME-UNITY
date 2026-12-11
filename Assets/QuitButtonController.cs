using UnityEngine;
using UnityEngine.EventSystems;

public class QuitButtonController : MonoBehaviour, IPointerClickHandler
{
    // Метод срабатывает при клике на объект
    public void OnPointerClick(PointerEventData eventData)
    {
        // Проверяем, что это левый клик мыши
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        Debug.Log("Выход из игры.");

#if UNITY_EDITOR
        // Если игра запущена в редакторе
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Если в сборке
        Application.Quit();
#endif
    }
}
