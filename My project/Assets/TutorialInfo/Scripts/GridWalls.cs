using UnityEngine;

public class GridWalls : MonoBehaviour
{
    [Header("Grid")]
    public GridPlane grid;

    [Header("Wall Settings")]
    public float thickness = 0.5f;
    public float height = 2f;
    public float extraLength = 0.1f;

    private GameObject[] walls = new GameObject[4];

    void Start()
    {
        if (grid == null)
        {
            Debug.LogError("GridWalls: не назначена сетка GridPlane!");
            return;
        }

        CreateWall(0, "Wall_Left");
        CreateWall(1, "Wall_Right");
        CreateWall(2, "Wall_Bottom");
        CreateWall(3, "Wall_Top");

        UpdateWalls();
    }

    void CreateWall(int index, string wallName)
    {
        walls[index] = GameObject.CreatePrimitive(PrimitiveType.Cube);
        walls[index].name = wallName;
        walls[index].transform.SetParent(transform);

        // Убираем видимую модель, но оставляем Collider
        Renderer wallRenderer = walls[index].GetComponent<Renderer>();

        if (wallRenderer != null)
        {
            wallRenderer.enabled = false;
        }
    }

    void UpdateWalls()
    {
        float width = grid.columns * grid.cellSize;
        float depth = grid.rows * grid.cellSize;

        Vector3 center = grid.transform.position;

        // Левая и правая стенки
        SetWall(
            0,
            new Vector3(
                center.x - width / 2f - thickness / 2f,
                center.y + height / 2f,
                center.z
            ),
            new Vector3(thickness, height, depth + extraLength)
        );

        SetWall(
            1,
            new Vector3(
                center.x + width / 2f + thickness / 2f,
                center.y + height / 2f,
                center.z
            ),
            new Vector3(thickness, height, depth + extraLength)
        );

        // Стенки снизу и сверху (по оси Z)
        SetWall(
            2,
            new Vector3(
                center.x,
                center.y + height / 2f,
                center.z - depth / 2f - thickness / 2f
            ),
            new Vector3(width + extraLength, height, thickness)
        );

        SetWall(
            3,
            new Vector3(
                center.x,
                center.y + height / 2f,
                center.z + depth / 2f + thickness / 2f
            ),
            new Vector3(width + extraLength, height, thickness)
        );
    }

    void SetWall(int index, Vector3 position, Vector3 size)
    {
        walls[index].transform.position = position;
        walls[index].transform.localScale = size;
    }
}
