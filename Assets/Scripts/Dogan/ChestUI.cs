using UnityEngine;
using TMPro;
using System.Collections;

public class ChestUIManager : MonoBehaviour
{
    public static ChestUIManager Instance;

    [Header("UI")]
    public TMP_Text infoText;

    private Coroutine textCoroutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (infoText != null)
            infoText.gameObject.SetActive(false);
    }

    public void Show(string text, Color color, float duration)
    {
        if (infoText == null)
        {
            Debug.LogWarning("ChestUIManager: infoText not assigned!");
            return;
        }

        if (textCoroutine != null)
            StopCoroutine(textCoroutine);

        textCoroutine = StartCoroutine(ShowRoutine(text, color, duration));
    }

    IEnumerator ShowRoutine(string text, Color color, float duration)
    {
        infoText.text = text;
        color.a = 1f;
        infoText.color = color;
        infoText.gameObject.SetActive(true);

        yield return new WaitForSeconds(duration);

        float fadeTime = 0.5f;
        float elapsed = 0f;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            Color c = infoText.color;
            c.a = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            infoText.color = c;
            yield return null;
        }

        infoText.gameObject.SetActive(false);
        textCoroutine = null;
    }
}
