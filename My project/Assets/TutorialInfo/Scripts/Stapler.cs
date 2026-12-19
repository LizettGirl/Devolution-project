using UnityEngine;
public class Stapler : MonoBehaviour
{
    public GameObject projectilePrefab;
    [Min(1)] public int damage = 20;
    [Min(.1f)] public float interval = 1;
    float ready;
    UnitHealth self;
    void OnEnable() => self = GetComponent<UnitHealth>();
    void Update()
    {
        if (Time.timeScale == 0 || Time.time < ready) return;
        var target = self.Nearest(float.PositiveInfinity, true);
        if (!target) return;
        ready = Time.time + interval;
        var ball = projectilePrefab ? Instantiate(projectilePrefab) : GameObject.CreatePrimitive(PrimitiveType.Cube);
        ball.transform.position = transform.position + Vector3.up * .25f;
        ball.transform.localScale = new Vector3(.06f,.055f,.19f);
        if (ball.TryGetComponent(out Collider col)) col.enabled = false;
        if (!ball.TryGetComponent(out StapleProjectile shot)) shot = ball.AddComponent<StapleProjectile>();
        shot.SetTarget(target, damage);
    }
}
