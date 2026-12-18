using UnityEngine;
using System.Collections.Generic;

public class UnitHealth : MonoBehaviour
{
    static readonly List<UnitHealth> field = new();
    public int maxHealth = 50;
    public int HP { get; private set; }
    public int Lane { get; private set; }
    public bool IsEnemy { get; private set; }
    public void Setup(int hp, int lane, bool enemy = false)
    {
        HP = maxHealth = hp;
        Lane = lane;
        IsEnemy = enemy;
        if (TryGetComponent(out HitFeedback flash)) flash.hitColor = Color.white;
    }
    void OnEnable() { HP = maxHealth; field.Add(this); }
    void OnDisable() => field.Remove(this);

    public UnitHealth Nearest(float reach, bool forwardOnly)
    {
        UnitHealth best = null;
        foreach (var other in field)
        {
            if (other.IsEnemy == IsEnemy || other.Lane != Lane || other.HP <= 0) continue;
            float dx = other.transform.position.x - transform.position.x;
            if (forwardOnly && (IsEnemy ? dx > 0 : dx < 0)) continue;
            if (Mathf.Abs(dx) > reach) continue;
            reach = Mathf.Abs(dx);
            best = other;
        }
        return best;
    }
    // Проверяем весь путь за кадр, чтобы не перескочить через врага.
    public float LimitMove(float destination)
    {
        float x = transform.position.x;
        float direction = Mathf.Sign(destination - x);
        float step = Mathf.Abs(destination - x);
        foreach (var other in field)
        {
            if (other.IsEnemy == IsEnemy || other.Lane != Lane) continue;
            float distance = (other.transform.position.x - x) * direction;
            if (distance >= 0) step = Mathf.Min(step, Mathf.Max(0, distance - .55f));
        }
        return x + direction * step;
    }

    public void TakeDamage(int amount)
    {
        if (HP <= 0 || amount <= 0) return;
        HP = Mathf.Max(0, HP - amount);
        if (TryGetComponent(out HitFeedback flash)) flash.PlayHit();
        if (HP > 0) return;
        // При прорыве враг исчезает без урона и награды.
        if (IsEnemy)
        {
            var enemy = GetComponent<EnemyAI>();
            enemy.match.AddIncome(enemy.reward);
        }
        gameObject.SetActive(false);
        if (!CompareTag("Hero")) Destroy(gameObject);
    }
}
