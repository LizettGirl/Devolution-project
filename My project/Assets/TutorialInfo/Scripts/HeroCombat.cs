using UnityEngine;
public class HeroCombat : MonoBehaviour
{
    [Min(1)] public int damage = 30;
    [Min(.1f)] public float interval = .5f, reach = 1.5f;
    float ready;
    void OnEnable() => ready = Time.time;
    void Update()
    {
        if (Time.timeScale > 0 && Cursor.lockState == CursorLockMode.Locked &&
            Input.GetMouseButtonDown(0))
            Attack();
    }
    public void Attack()
    {
        if (Time.time < ready || Time.timeScale == 0) return;

        var target = GetComponent<UnitHealth>().Nearest(reach, false);
        
        if (!target) return;
        
        ready = Time.time + interval;
        target.TakeDamage(damage);
    }
}
