using UnityEngine;
using System.Collections.Generic;

public class ReturningShuriken : MonoBehaviour
{
    private float damage;
    private float speed;
    private float maxRange;
    private Transform playerTransform;
    private Vector3 startPosition;
    private Vector3 direction;
    private bool isReturning = false;
 
    private List<GameObject> hitEnemies = new List<GameObject>();

    public void Setup(Vector3 dir, float dmg, float spd, float range, Transform player)
    {
        direction = dir.normalized;
        damage = dmg;
        speed = spd;
        maxRange = range;
        playerTransform = player;
        startPosition = transform.position;
    }

    void Update()
    {
        
        transform.Rotate(0, 0, -720 * Time.deltaTime);

        if (!isReturning)
        {

            transform.position += direction * speed * Time.deltaTime;

            if (Vector3.Distance(startPosition, transform.position) >= maxRange)
            {
                isReturning = true;
                hitEnemies.Clear(); 
            }
        }
        else
        {
            
            if (playerTransform == null)
            {
                Destroy(gameObject); 
                return;
            }

            transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, playerTransform.position) < 0.5f)
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) return;

        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy == null) enemy = collision.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            if (!hitEnemies.Contains(enemy.gameObject))
            {
                enemy.TakeDamage(damage);
                hitEnemies.Add(enemy.gameObject);
                Debug.Log("Shuriken sliced " + enemy.name);
            }
        }
    }
}