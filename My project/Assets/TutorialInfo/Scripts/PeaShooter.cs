using UnityEngine;

public class PeaShooter : MonoBehaviour
{
    [Header("Shooting")]
    public float fireInterval = 1.5f;
    public float projectileSpeed = 8f;
    public int damage = 1;
    public float projectileSpawnHeight = 0.3f;

    [Header("Target Detection")]
    public float detectionRange = 20f;
    public GridPlane grid;

    [Header("Projectile")]
    public GameObject projectilePrefab;

    private float nextShotTime;
    private float laneZ;
    private float laneY;

    void Start()
    {
        laneZ = transform.position.z;
        laneY = transform.position.y;

        if (grid == null)
            grid = FindFirstObjectByType<GridPlane>();
    }

    void Update()
    {
        UnitHealth target = FindTarget();

        if (target == null)
            return;

        if (Time.time >= nextShotTime)
        {
            Shoot(target);
            nextShotTime = Time.time + fireInterval;
        }
    }

    UnitHealth FindTarget()
    {
        UnitHealth[] units = FindObjectsByType<UnitHealth>(
            FindObjectsSortMode.None
        );

        UnitHealth closestTarget = null;
        float closestDistance = detectionRange;

        foreach (UnitHealth unit in units)
        {
            if (unit == null ||
                !unit.enabled ||
                !unit.gameObject.activeInHierarchy)
                continue;

            // Берём только врагов с EnemyAI
            if (unit.GetComponent<EnemyAI>() == null)
                continue;

            // Только враги в нашей дорожке
            if (Mathf.Abs(unit.transform.position.z - laneZ) > 0.4f)
                continue;

            // Враг должен находиться впереди стрелка (+X)
            float distance = unit.transform.position.x
                - transform.position.x;

            if (distance <= 0f || distance > closestDistance)
                continue;

            closestDistance = distance;
            closestTarget = unit;
        }

        return closestTarget;
    }

    void Shoot(UnitHealth target)
    {
        Vector3 spawnPosition = transform.position
            + Vector3.up * projectileSpawnHeight
            + Vector3.right * 0.5f;

        GameObject projectile;

        if (projectilePrefab != null)
        {
            projectile = Instantiate(
                projectilePrefab,
                spawnPosition,
                Quaternion.identity
            );
        }
        else
        {
            // Если префаб не назначен, создаём зелёный шарик
            projectile = GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );

            projectile.transform.position = spawnPosition;
            projectile.transform.localScale = Vector3.one * 0.25f;

            Renderer rend = projectile.GetComponent<Renderer>();

            if (rend != null)
                rend.material.color = Color.green;

            Collider col = projectile.GetComponent<Collider>();

            if (col != null)
                Destroy(col);
        }

        PeaProjectile pea = projectile.GetComponent<PeaProjectile>();

        if (pea == null)
            pea = projectile.AddComponent<PeaProjectile>();

        pea.speed = projectileSpeed;
        pea.SetTarget(target, damage);
    }
}