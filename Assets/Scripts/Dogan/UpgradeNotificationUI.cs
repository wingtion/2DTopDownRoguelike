using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class UpgradeNotificationUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text upgradeText;
    public Image upgradeIcon;
    public float displayTime = 2f;
    public float fadeTime = 0.5f;

    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        StartCoroutine(ShowAndFade());
    }

    public void Setup(string message, Sprite icon, Color color)
    {
        if (upgradeText != null)
        {
            upgradeText.text = message;
            upgradeText.color = color;
        }

        if (upgradeIcon != null)
        {
            if (icon != null)
            {
                upgradeIcon.sprite = icon;
                upgradeIcon.color = Color.white;
            }
            else
            {
                upgradeIcon.gameObject.SetActive(false);
            }
        }
    }

    IEnumerator ShowAndFade()
    {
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

        Destroy(gameObject);
    }
}