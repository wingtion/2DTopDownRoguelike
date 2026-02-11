using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Map Boundaries")]
    [Tooltip("Keep player inside these bounds, even if pushed by enemies")]
    public bool useBoundaries = true;
    public Vector2 minBounds = new Vector2(-15f, -10f);
    public Vector2 maxBounds = new Vector2(15f, 10f);

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;
    private Vector2 lastMovement;

    private bool isAttacking = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        lastMovement = Vector2.down; 
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        UpdateAnimation();
    }

    void FixedUpdate()
    {
       
        Vector2 targetPosition = rb.position + movement * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
    }
    void LateUpdate()
    {
        if (useBoundaries)
        {
            ClampPosition();
        }
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;
        bool clamped = false;

        if (pos.x < minBounds.x || pos.x > maxBounds.x)
        {
            pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
            clamped = true;
        }

        if (pos.y < minBounds.y || pos.y > maxBounds.y)
        {
            pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);
            clamped = true;
        }

        if (clamped)
        {
            transform.position = pos;

            rb.linearVelocity = Vector2.zero;
        }
    }

    public void SetAttacking(bool value)
    {
        isAttacking = value;
    }

    void UpdateAnimation()
    {
        if (isAttacking)
            return; 

        bool isMoving = movement.magnitude > 0;
        animator.SetBool("IsMoving", isMoving);

        if (isMoving)
        {
            lastMovement = movement;
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
        }
        else
        {
            animator.SetFloat("MoveX", lastMovement.x);
            animator.SetFloat("MoveY", lastMovement.y);
        }
    }
    public Vector2 GetLastMovement()
    {
        return lastMovement;
    }

    void OnDrawGizmosSelected()
    {
        if (!useBoundaries) return;

        Gizmos.color = Color.yellow;
        Vector3 bottomLeft = new Vector3(minBounds.x, minBounds.y, 0f);
        Vector3 bottomRight = new Vector3(maxBounds.x, minBounds.y, 0f);
        Vector3 topRight = new Vector3(maxBounds.x, maxBounds.y, 0f);
        Vector3 topLeft = new Vector3(minBounds.x, maxBounds.y, 0f);

        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(bottomRight, topRight);
        Gizmos.DrawLine(topRight, topLeft);
        Gizmos.DrawLine(topLeft, bottomLeft);
    }
}