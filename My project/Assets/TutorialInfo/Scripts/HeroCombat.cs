using UnityEngine;

public class HeroCombat : MonoBehaviour
{
    [Min(1)] public int damage = 30;
    [Min(.1f)] public float interval = .5f;
    [Min(.1f)] public float reach = 1.5f;
    float ready;
    private UnitHealth health;

    private void Awake()
    {
        health = GetComponent<UnitHealth>();
    }

    private void OnEnable()
    {
        ready = Time.time;
    }

    private void Update()
    {
        if (Time.timeScale > 0 && Cursor.lockState == CursorLockMode.Locked &&
            Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    public void Attack()
    {
        if (Time.time < ready || Time.timeScale == 0)
        {
            return;
        }

        UnitHealth target = health.Nearest(reach, false);

        if (!target)
        {
            return;
        }

        ready = Time.time + interval;
        target.TakeDamage(damage);
    }
}
