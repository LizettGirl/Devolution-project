using UnityEngine;

public class StapleProjectile : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 1;
    public float hitDistance = 0.2f;

    private UnitHealth target;

    public void SetTarget(UnitHealth newTarget, int projectileDamage)
    {
        target = newTarget;
        damage = projectileDamage;
    }

    void Update()
    {
        if (Time.timeScale == 0) return;
        if (target == null ||
            !target.gameObject.activeInHierarchy ||
            !target.enabled)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPosition = target.transform.position
            + Vector3.up * 0.3f;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            targetPosition
        ) <= hitDistance)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}