using UnityEngine;

public class MagnetPickup : MonoBehaviour
{
    [Header("Animation Settings")]
    public float minScale = 0.8f;      
    public float maxScale = 1.2f;      
    public float pulseSpeed = 4f;      

    private Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {

        float wave = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

        float scaleMultiplier = Mathf.Lerp(minScale, maxScale, wave);

        transform.localScale = baseScale * scaleMultiplier;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Magnet Collected!");

            Pickup[] allPickups = FindObjectsOfType<Pickup>();

            foreach (Pickup item in allPickups)
            {
                if (item != null)
                {
                    item.ActivateMagnet(collision.transform);
                }
            }

            Destroy(gameObject);
        }
    }
}