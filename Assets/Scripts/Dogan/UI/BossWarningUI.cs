using UnityEngine;
using TMPro;
using System.Collections;

public class BossWarningUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text warningText;
    public CanvasGroup canvasGroup;

    [Header("Settings")]
    public float displayTime = 3f;
    public float fadeTime = 1f;

    private void OnEnable()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
    }

    public void ShowWarning(string message)
    {
        if (warningText != null) warningText.text = message;

        gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(DisplayRoutine());
    }

    IEnumerator DisplayRoutine()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f; 
            for (int i = 0; i < 3; i++)
            {
                canvasGroup.alpha = 1f;
                yield return new WaitForSeconds(0.2f);
                canvasGroup.alpha = 0.2f;
                yield return new WaitForSeconds(0.2f);
            }
            canvasGroup.alpha = 1f; 
        }

        yield return new WaitForSeconds(displayTime);

        float timer = 0f;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeTime);
            }
            yield return null;
        }

        gameObject.SetActive(false);
    }
}