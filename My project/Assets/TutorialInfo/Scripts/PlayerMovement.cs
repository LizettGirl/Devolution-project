using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public GridPlane grid;
    void Update() => Move(Input.GetAxisRaw("Vertical") * speed * Time.deltaTime);
    public void Move(float delta)
    {
        if (!grid || Time.timeScale == 0) return;
        int lane = GetComponent<UnitHealth>().Lane;
        var point = grid.GetCellCenter(0, lane);
        point.x = Mathf.Clamp(transform.position.x + delta, point.x,
            grid.GetCellCenter(grid.columns - 1, lane).x);
        point.x = GetComponent<UnitHealth>().LimitMove(point.x);
        point.y = transform.position.y;
        transform.position = point;
    }
}

