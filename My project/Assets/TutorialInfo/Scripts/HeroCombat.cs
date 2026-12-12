using System.Collections.Generic;
using UnityEngine;

public class HeroCombat : MonoBehaviour
{
    [Header("Attack")]
    public int damage = 1;
    public float attackRange = 1.5f;
    public float attackCooldown = 0.7f;

    private float nextAttackTime;
    private UnitHealth ownHealth;

    void Awake()
    {
        ownHealth = GetComponent<UnitHealth>();
    }

    void Update()
    {
        // Атакуем только когда управление героем активно
        // и курсор захвачен игрой.
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (Input.GetMouseButtonDown(0)
            && Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            attackRange
        );

        HashSet<UnitHealth> damagedUnits =
            new HashSet<UnitHealth>();

        foreach (Collider hit in hits)
        {
            UnitHealth target =
                hit.GetComponentInParent<UnitHealth>();

            if (target == null || target == ownHealth)
                continue;

            // Бьём только цели в своём ряду.
            if (Mathf.Abs(
                target.transform.position.z - transform.position.z
            ) > 0.5f)
                continue;

            // Не наносим несколько ударов одной цели
            // за одну атаку, даже если у неё несколько Collider.
            if (!damagedUnits.Add(target))
                continue;

            target.TakeDamage(damage);

            Debug.Log(
                "Герой атаковал " + target.gameObject.name
            );
        }

        Debug.Log("Герой совершил атаку!");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}