using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PlayButtonController : MonoBehaviour, IPointerClickHandler
{
    public string sceneName = "GameScene";

    // Этот метод срабатывает при клике на объект
    public void OnPointerClick(PointerEventData eventData)
    {
        // Проверка, что клик действительно по этому объекту
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        Debug.Log($"Попытка загрузить сцену: {sceneName}");

        // Проверяем, есть ли сцена в Build Settings
        int totalScenes = SceneManager.sceneCountInBuildSettings;
        bool found = false;

        for (int i = 0; i < totalScenes; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (name == sceneName)
                found = true;
        }

        if (!found)
        {
            Debug.LogError($"❌ Сцена \"{sceneName}\" НЕ найдена в Build Settings!");
            return;
        }

        // Загружаем сцену
        SceneManager.LoadScene(sceneName);
        Debug.Log("✔ Сцена загружается...");
    }
}
