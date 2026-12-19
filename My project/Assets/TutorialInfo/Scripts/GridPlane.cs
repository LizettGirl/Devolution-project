using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Переводит координаты между клетками и миром Unity. Компонент Plane задаёт геометрию сетки для размещения, движения и появления врагов.</summary>
public class GridPlane : MonoBehaviour
{
    [Header("Размер сетки")]
    public int columns = 10;
    public int rows = 1;
    public float cellSize = 1f;

    [Header("Внешний вид")]
    public Color lineColor = new Color(1f, 1f, 1f, 0.3f);
    public float lineWidth = 0.015f;
    public float heightOffset = 0.02f;

    private Material gridMaterial;

    void Start()
    {
        columns = Mathf.Max(1, columns);
        rows = Mathf.Max(1, rows);
        cellSize = Mathf.Max(0.1f, cellSize);

        // Unity Plane имеет размер 10 на 10
        Vector3 scale = transform.localScale;
        scale.x = columns * cellSize / 10f;
        scale.z = rows * cellSize / 10f;
        transform.localScale = scale;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        if (shader == null)
        {
            Debug.LogError("Не удалось найти шейдер для сетки!");
            return;
        }

        gridMaterial = new Material(shader);
        gridMaterial.color = lineColor;

        DrawGrid();
    }

    void DrawGrid()
    {
        float width = columns * cellSize;
        float depth = rows * cellSize;

        float left = transform.position.x - width / 2f;
        float right = transform.position.x + width / 2f;
        float back = transform.position.z - depth / 2f;
        float front = transform.position.z + depth / 2f;
        float y = transform.position.y + heightOffset;

        // Вертикальные линии сетки
        for (int i = 0; i <= columns; i++)
        {
            float x = left + i * cellSize;

            CreateLine(
                new Vector3(x, y, back),
                new Vector3(x, y, front)
            );
        }

        // Горизонтальные линии сетки
        for (int i = 0; i <= rows; i++)
        {
            float z = back + i * cellSize;

            CreateLine(
                new Vector3(left, y, z),
                new Vector3(right, y, z)
            );
        }
    }

    void CreateLine(Vector3 start, Vector3 end)
    {
        GameObject lineObject = new GameObject("GridLine");
        lineObject.transform.SetParent(transform, true);

        LineRenderer line = lineObject.AddComponent<LineRenderer>();

        line.useWorldSpace = true;
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        line.material = gridMaterial;
        line.startColor = lineColor;
        line.endColor = lineColor;

        line.shadowCastingMode = ShadowCastingMode.Off;
        line.receiveShadows = false;
    }

    // Получить центр конкретной клетки
    /// <summary>Вычисляет центр клетки на высоте поля.</summary>
    /// <param name="column">Номер столбца по X с нуля.</param>
    /// <param name="row">Номер строки по Z с нуля.</param>
    /// <returns>Vector3 в мировых координатах.</returns>
    /// <remarks>Индексы не ограничивает. Spawn специально передаёт column равным columns, чтобы враг появился справа за полем. Состояние не меняет.</remarks>
    public Vector3 GetCellCenter(int column, int row)
    {
        float x = transform.position.x
            - columns * cellSize / 2f
            + (column + 0.5f) * cellSize;

        float z = transform.position.z
            - rows * cellSize / 2f
            + (row + 0.5f) * cellSize;

        return new Vector3(x, transform.position.y, z);
    }

    // Определить, в какую клетку попала точка
    /// <summary>Определяет клетку по мировым X и Z точки.</summary>
    /// <param name="worldPosition">Мировая точка, например hit.point после попадания луча.</param>
    /// <param name="column">Выходной индекс столбца.</param>
    /// <param name="row">Выходной индекс строки.</param>
    /// <returns>true внутри поля, иначе false.</returns>
    /// <remarks>Записывает оба индекса даже при false. Используйте их для массива только при true. Правая и дальняя границы исключены. Нужен положительный размер клетки и сетка вдоль мировых осей.</remarks>
    public bool TryGetCell(
        Vector3 worldPosition,
        out int column,
        out int row)
    {
        float x = worldPosition.x - transform.position.x
            + columns * cellSize / 2f;

        float z = worldPosition.z - transform.position.z
            + rows * cellSize / 2f;

        column = Mathf.FloorToInt(x / cellSize);
        row = Mathf.FloorToInt(z / cellSize);

        return column >= 0 && column < columns
            && row >= 0 && row < rows;
    }
}