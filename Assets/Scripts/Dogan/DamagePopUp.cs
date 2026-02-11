using UnityEngine;
using TMPro; 
using System.Collections; 

public class DamagePopUp : MonoBehaviour
{
    [Header("Movement")]
    public float floatSpeed = 1f;       
    public float destroyTime = 1f;      
    public float randomSpread = 0.5f;   

    [Header("Fade Settings")]
    public float fadeOutTime = 0.5f;   
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 1, 1, 0); 

    private TMP_Text damageText;
    private Vector3 floatDirection;

    void Awake()
    {
        damageText = GetComponent<TMP_Text>();
        if (damageText == null)
        {
            Debug.LogError("DamagePopUp: No TMP_Text component found on this GameObject!", this);
            enabled = false; 
            return;
        }

        floatDirection = (Vector3.up + new Vector3(Random.Range(-randomSpread, randomSpread), 0, 0)).normalized;
    }

    public void Setup(float damageAmount, Color textColor)
    {
        if (damageText == null) return;

        damageText.text = Mathf.RoundToInt(damageAmount).ToString();
        damageText.color = textColor;

        StartCoroutine(FloatAndFade());
    }

    IEnumerator FloatAndFade()
    {
        Destroy(gameObject, destroyTime);

        float timer = 0f;
        while (timer < destroyTime)
        {

            transform.position += floatDirection * floatSpeed * Time.deltaTime;

            if (timer > destroyTime - fadeOutTime)
            {
                float fadeProgress = (timer - (destroyTime - fadeOutTime)) / fadeOutTime;
                Color currentColor = damageText.color;
                currentColor.a = fadeCurve.Evaluate(fadeProgress);
                damageText.color = currentColor;
            }

            timer += Time.deltaTime;
            yield return null;
        }
    }
}