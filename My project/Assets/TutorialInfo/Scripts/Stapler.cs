using UnityEngine;

public class Stapler : MonoBehaviour
{
    public GameObject projectilePrefab;
    [Min(1)] public int damage = 20;
    [Min(.1f)] public float interval = 1;
    float ready;
    UnitHealth self;

    private void Awake()
    {
        self = GetComponent<UnitHealth>();
    }
    private void Update()
    {
        if (Time.timeScale == 0 || Time.time < ready)
        {
            return;
        }
        UnitHealth target = self.Nearest(float.PositiveInfinity, true);
        if (!target)
        {
            return;
        }
        ready = Time.time + interval;
        GameObject projectile;
        if (projectilePrefab)
        {
            projectile = Instantiate(projectilePrefab);
        }
        else
        {
            // В SampleScene отдельная модель скобы не назначена.
            projectile = GameObject.CreatePrimitive(PrimitiveType.Cube);
        }
        projectile.transform.position = transform.position + Vector3.up * .25f;
        projectile.transform.localScale = new Vector3(.06f, .055f, .19f);
        if (projectile.TryGetComponent(out Collider col))
        {
            col.enabled = false;
        }
        if (!projectile.TryGetComponent(out StapleProjectile shot))
        {
            shot = projectile.AddComponent<StapleProjectile>();
        }
        shot.SetTarget(target, damage);
    }
}
