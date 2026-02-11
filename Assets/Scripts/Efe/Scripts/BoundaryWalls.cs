using UnityEngine;

public class BoundaryWalls : MonoBehaviour
{
    [Header("Boundary Settings")]
    public Vector2 minBounds = new Vector2(-15f, -10f);
    public Vector2 maxBounds = new Vector2(15f, 10f);
    public float wallThickness = 1f;

    void Start()
    {
        CreateGroundTagIfNeeded();
        CreateWalls();
    }

    void CreateGroundTagIfNeeded()
    {
        try
        {
            GameObject.FindGameObjectWithTag("Ground");
        }
        catch
        {
            Debug.LogWarning("'Ground' tag not found. Using 'Untagged' for walls.");
        }
    }

    void CreateWalls()
    {
        CreateWall("LeftWall", new Vector2(minBounds.x - wallThickness / 2, (minBounds.y + maxBounds.y) / 2),
                   new Vector2(wallThickness, maxBounds.y - minBounds.y + wallThickness * 2));

        CreateWall("RightWall", new Vector2(maxBounds.x + wallThickness / 2, (minBounds.y + maxBounds.y) / 2),
                   new Vector2(wallThickness, maxBounds.y - minBounds.y + wallThickness * 2));

        CreateWall("TopWall", new Vector2((minBounds.x + maxBounds.x) / 2, maxBounds.y + wallThickness / 2),
                   new Vector2(maxBounds.x - minBounds.x, wallThickness));

        CreateWall("BottomWall", new Vector2((minBounds.x + maxBounds.x) / 2, minBounds.y - wallThickness / 2),
                   new Vector2(maxBounds.x - minBounds.x, wallThickness));

    }

    void CreateWall(string name, Vector2 position, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.SetParent(transform);
        wall.transform.position = new Vector3(position.x, position.y, 0f);
        wall.layer = gameObject.layer;

        try
        {
            wall.tag = "Ground";
        }
        catch
        {
            wall.tag = "Untagged";
            Debug.LogWarning($"Could not set 'Ground' tag for {name}. Using 'Untagged'.");
        }

        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = size;
        collider.isTrigger = false; 
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;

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