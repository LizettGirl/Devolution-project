using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public GridPlane grid;

    [Header("Attack")]
    public int damage = 1;
    public float attackInterval = 1f;

    private Rigidbody rb;
    private float laneZ;
    private float leftLimitX;

    private UnitHealth attackTarget;
    private float nextAttackTime;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("У врага отсутствует Rigidbody!");
            enabled = false;
            return;
        }

        if (grid == null)
        {
            Debug.LogError("У EnemyAI не назначена сетка Grid!");
            enabled = false;
            return;
        }

        laneZ = transform.position.z;

        int row = Mathf.Clamp(
            Mathf.RoundToInt(
                (laneZ - grid.transform.position.z
                + grid.rows * grid.cellSize / 2f)
                / grid.cellSize - 0.5f
            ),
            0,
            grid.rows - 1
        );

        leftLimitX = grid.GetCellCenter(0, row).x;

        rb.constraints |= RigidbodyConstraints.FreezeRotation;
        rb.constraints |= RigidbodyConstraints.FreezePositionY;
        rb.constraints |= RigidbodyConstraints.FreezePositionZ;
    }

    void FixedUpdate()
    {
        // Если цель погибла, отключена или уничтожена,
        // перестаём её атаковать.
        if (attackTarget != null &&
            (!attackTarget.gameObject.activeInHierarchy ||
             !attackTarget.enabled))
        {
            attackTarget = null;
        }

        // Пока живая цель рядом, атакуем её на месте.
        if (attackTarget != null)
            return;

        // Дошли до края поля.
        if (rb.position.x <= leftLimitX)
            return;

        // Продолжаем движение влево по оси X.
        Vector3 nextPosition = rb.position;
        nextPosition.x -= speed * Time.fixedDeltaTime;
        nextPosition.x = Mathf.Max(nextPosition.x, leftLimitX);

        rb.MovePosition(nextPosition);
    }

    void OnCollisionStay(Collision collision)
    {
        UnitHealth health =
            collision.collider.GetComponentInParent<UnitHealth>();

        if (health == null || !health.enabled)
            return;

        if (!health.gameObject.activeInHierarchy)
            return;

        // Атакуем только юнитов в своём ряду.
        if (Mathf.Abs(
            health.transform.position.z - laneZ
        ) > 0.5f)
            return;

        attackTarget = health;

        if (Time.time >= nextAttackTime)
        {
            health.TakeDamage(damage);
            nextAttackTime = Time.time + attackInterval;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        UnitHealth health =
            collision.collider.GetComponentInParent<UnitHealth>();

        if (health != null && health == attackTarget)
        {
            attackTarget = null;
        }
    }
}