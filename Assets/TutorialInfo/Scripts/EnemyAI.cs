using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public GridPlane grid;
    public GameManager match;
    public enum Kind { Отчёт, Долги, Дедлайн }

    [System.Serializable]
    public class Stats
    {
        [Min(1)] public int health, damage;
        [Min(.05f)] public float speed, interval;
        [Min(0)] public int reward;

        public Stats(int hp, float move, int hit, float delay, int income)
        {
            health = hp;
            speed = move;
            damage = hit;
            interval = delay;
            reward = income;
        }
    }

    public Stats report = new Stats(60, .65f, 10, 1, 25);
    public Stats debts = new Stats(110, .8f, 12, 1, 40);
    public Stats deadline = new Stats(40, 1.35f, 20, .7f, 35);
    Stats stats;
    public int reward => stats.reward;

    public void Setup(GameManager game, Kind kind, int lane)
    {
        match = game;
        grid = game.grid;
        stats = report;
        if (kind == Kind.Долги) stats = debts;
        if (kind == Kind.Дедлайн) stats = deadline;
        GetComponent<UnitHealth>().Setup(stats.health, lane, true);
    }

    UnitHealth self;
    float nextHit;
    void OnEnable() { self = GetComponent<UnitHealth>(); nextHit = Time.time + stats.interval; }

    void Update()
    {
        if (Time.timeScale == 0) return;
        var blocker = self.Nearest(.69f, true);
        if (blocker != null)
        {
            if (Time.time >= nextHit)
            {
                blocker.TakeDamage(stats.damage);
                nextHit = Time.time + stats.interval;
            }
            return;
        }
        nextHit = Time.time + stats.interval;
        var point = transform.position;
        point.x = self.LimitMove(point.x - stats.speed * Time.deltaTime);
        transform.position = point;
        if (transform.position.x > grid.transform.position.x - grid.columns * grid.cellSize / 2) return;
        gameObject.SetActive(false);
        Destroy(gameObject);
        match.Breach();
    }
}
