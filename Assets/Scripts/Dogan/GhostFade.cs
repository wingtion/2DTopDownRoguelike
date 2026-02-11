using UnityEngine;

public class GhostFade : MonoBehaviour
{
    private SpriteRenderer sr;
    public float fadeSpeed = 2f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (sr == null) return;

        Color color = sr.color;
        color.a -= Time.deltaTime * fadeSpeed;
        sr.color = color;

        if (color.a <= 0)
        {
            Destroy(gameObject);
        }
    }
}