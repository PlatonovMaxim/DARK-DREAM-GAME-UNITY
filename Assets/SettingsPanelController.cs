using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SettingsPanelController : MonoBehaviour
{
    [Header("Настройки")]
    public Slider volumeSlider;
    public TMP_Text volumePercentText;

    [Header("Кнопки (Canvas UI объекты)")]
    public GameObject saveButton;   // Canvas объект для "Сохранить"
    public GameObject cancelButton; // Canvas объект для "Отмена"

    private GameObject SettingsPanel;
    private float storedVolume = 50f;

    void Awake()
    {
        SettingsPanel = this.gameObject;
    }

    void Start()
    {
        // Инициализация ползунка
        volumeSlider.minValue = 0;
        volumeSlider.maxValue = 100;
        volumeSlider.value = storedVolume;
        UpdatePercentText(volumeSlider.value);
        volumeSlider.onValueChanged.AddListener(UpdatePercentText);

        // Добавляем обработчики только для кнопок
        if (saveButton != null && saveButton.GetComponent<CanvasButtonHandler>() == null)
        {
            var saveHandler = saveButton.AddComponent<CanvasButtonHandler>();
            saveHandler.onClick += SaveSettings;
        }

        if (cancelButton != null && cancelButton.GetComponent<CanvasButtonHandler>() == null)
        {
            var cancelHandler = cancelButton.AddComponent<CanvasButtonHandler>();
            cancelHandler.onClick += CancelSettings;
        }

        SettingsPanel.SetActive(false);
    }


    void UpdatePercentText(float val)
    {
        if (volumePercentText != null)
            volumePercentText.text = Mathf.FloorToInt(val) + "%";
    }

    void SaveSettings()
    {
        storedVolume = volumeSlider.value;
        PlayerPrefs.SetFloat("volume", storedVolume);
        PlayerPrefs.Save();

        Debug.Log("⚡ Настройки сохранены");
        SettingsPanel.SetActive(false);
    }

    void CancelSettings()
    {
        volumeSlider.value = storedVolume;
        SettingsPanel.SetActive(false);
        Debug.Log("⚡ Настройки отменены");
    }
}
