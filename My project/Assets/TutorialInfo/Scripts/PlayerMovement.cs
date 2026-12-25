using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public GridPlane grid;
    private UnitHealth health;

    private void Awake()
    {
        health = GetComponent<UnitHealth>();
    }

    private void Update()
    {
        float direction = Input.GetAxisRaw("Vertical");
        Move(direction * speed * Time.deltaTime);
    }

    public void Move(float delta)
    {
        if (!grid || Time.timeScale == 0)
        {
            return;
        }
        int lane = health.Lane;
        Vector3 point = grid.GetCellCenter(0, lane);
        point.x = Mathf.Clamp(transform.position.x + delta, point.x,
            grid.GetCellCenter(grid.columns - 1, lane).x);
        // Сначала учитываем границы поля, затем препятствия на линии.
        point.x = health.LimitMove(point.x);
        point.y = transform.position.y;
        transform.position = point;
    }
}
