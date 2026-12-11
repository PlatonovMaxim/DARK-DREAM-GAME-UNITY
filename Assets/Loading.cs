using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadingController : MonoBehaviour
{
    public Image characterImage;            // UI Image (CharacterImage)
    public RectTransform characterRect;     // RectTransform персонажа
    public Sprite[] walkSprites;            // массив из 6 спрайтов (walk_0..walk_5)

    public TMP_Text percentText;            // TextMeshPro для процентов
    public TMP_Text continueHint;           // TextMeshPro "нажмите любую клавишу..."

    public float minLoadTime = 5f;          // min 5 sec
    public float maxLoadTime = 7f;          // max 7 sec

    public enum Mode { Synchronized, Independent, Randomized }
    public Mode mode = Mode.Independent;

    // движение: границы по X (в локальных координатах RectTransform)
    public float startX = -380f;
    public float endX = 380f;

    // private
    private bool skipRequested = false;
    private float simulatedProgress = 0f;
    private float loadDuration;
    private float startTime;

    void Start()
    {
        // Если спрайты не присвоены через инспектор — пробуем загрузить автоматически
        if (walkSprites == null || walkSprites.Length == 0)
        {
            Debug.LogWarning("Walk sprites not set in inspector. Place sprites in Resources/walk_0..walk_5 and they'll be loaded automatically.");
            walkSprites = new Sprite[6];
            for (int i = 0; i < 6; i++)
                walkSprites[i] = Resources.Load<Sprite>($"walk_{i}");
        }

        // начальная позиция персонажа
        Vector2 pos = characterRect.anchoredPosition;
        pos.x = startX;
        characterRect.anchoredPosition = pos;

        // время загрузки
        loadDuration = Random.Range(minLoadTime, maxLoadTime);
        startTime = Time.time;

        StartCoroutine(SimulateLoading());
        StartCoroutine(AnimateWalk());
    }

    void Update()
    {
        // Прерывание загрузки при нажатии любой клавиши
        if (!skipRequested && Input.anyKeyDown)
        {
            skipRequested = true;
        }
    }

    IEnumerator SimulateLoading()
    {
        float elapsed = 0f;
        simulatedProgress = 0f;

        while (simulatedProgress < 100f)
        {
            if (skipRequested)
            {
                simulatedProgress = 100f;
                UpdatePercentText();
                break;
            }

            elapsed = Time.time - startTime;
            float timeRatio = Mathf.Clamp01(elapsed / loadDuration);

            if (mode == Mode.Synchronized)
            {
                simulatedProgress = Mathf.Lerp(0f, 100f, timeRatio);
            }
            else if (mode == Mode.Independent)
            {
                float baseProgress = Mathf.Pow(timeRatio, 1.2f) * 100f;

                simulatedProgress = Mathf.Clamp(
                    baseProgress + Mathf.PerlinNoise(Time.time * 0.5f, 0f) * 6f - 3f,
                    0f,
                    99.9f
                );

                if (timeRatio >= 0.98f)
                    simulatedProgress = 100f;
            }
            else // Randomized
            {
                simulatedProgress = Mathf.Clamp(simulatedProgress + Random.Range(0.2f, 2f), 0f, 100f);

                if (elapsed / loadDuration > 0.5f && Random.value < 0.05f)
                    simulatedProgress += Random.Range(5f, 20f);
            }

            UpdatePercentText();

            if (simulatedProgress >= 100f)
                break;

            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        StartCoroutine(LoadMenuScene());
    }

    IEnumerator AnimateWalk()
    {
        int spriteIndex = 0;
        float frameTime = 0.12f;

        while (true)
        {
            if (walkSprites != null && walkSprites.Length > 0)
            {
                characterImage.sprite = walkSprites[spriteIndex % walkSprites.Length];
                spriteIndex++;
            }

            float elapsed = Time.time - startTime;
            float t = Mathf.Clamp01(elapsed / loadDuration);

            if (mode == Mode.Synchronized)
            {
                float pct = Mathf.Clamp01(simulatedProgress / 100f);
                SetCharacterX(Mathf.Lerp(startX, endX, pct));
            }
            else if (mode == Mode.Independent)
            {
                SetCharacterX(Mathf.Lerp(startX, endX, t));
            }
            else
            {
                float jitter = Mathf.PerlinNoise(Time.time * 0.8f, 0f) * 0.1f;
                SetCharacterX(Mathf.Lerp(startX, endX, Mathf.Clamp01(t + jitter)));
            }

            if (skipRequested)
            {
                SetCharacterX(endX);
                characterImage.sprite = walkSprites[0];
                yield break;
            }

            yield return new WaitForSeconds(frameTime);
        }
    }

    void SetCharacterX(float x)
    {
        Vector2 pos = characterRect.anchoredPosition;
        pos.x = x;
        characterRect.anchoredPosition = pos;
    }

    void UpdatePercentText()
    {
        if (percentText != null)
            percentText.text = Mathf.FloorToInt(simulatedProgress) + "%";
    }

    IEnumerator LoadMenuScene()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync("MenuScene");
        while (!op.isDone)
            yield return null;
    }
}

