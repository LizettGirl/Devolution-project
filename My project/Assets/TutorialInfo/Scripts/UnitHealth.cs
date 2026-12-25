using UnityEngine;
using System.Collections.Generic;

/// <summary>Хранит здоровье, сторону и линию юнита. Общий список активных компонентов нужен для поиска целей и ограничения движения.</summary>
public class UnitHealth : MonoBehaviour
{
    static readonly List<UnitHealth> field = new List<UnitHealth>();
    public int maxHealth = 50;
    public int HP { get; private set; }
    public int Lane { get; private set; }
    public bool IsEnemy { get; private set; }
    /// <summary>Задаёт текущее и максимальное здоровье, линию и сторону.</summary>
    /// <param name="hp">Положительный запас здоровья.</param>
    /// <param name="lane">Индекс линии от нуля.</param>
    /// <param name="enemy">true для врага, по умолчанию false для союзника.</param>
    /// <remarks>Вызывать до активации копии. Границы не проверяются. Повторный вызов полностью восстановит здоровье до указанного значения. При включении OnEnable добавляет объект в общий список.</remarks>
    public void Setup(int hp, int lane, bool enemy = false)
    {
        maxHealth = hp;
        HP = maxHealth;
        Lane = lane;
        IsEnemy = enemy;
        if (TryGetComponent(out HitFeedback flash))
        {
            flash.hitColor = Color.white;
        }
    }

    private void OnEnable()
    {
        HP = maxHealth;
        field.Add(this);
    }
    private void OnDisable()
    {
        field.Remove(this);
    }

    /// <summary>Ищет ближайшего живого противника своей линии.</summary>
    /// <param name="reach">Максимальное расстояние по X, включая границу.</param>
    /// <param name="forwardOnly">При true союзник смотрит вправо, враг влево. При false проверяются обе стороны.</param>
    /// <returns>Ссылка UnitHealth или null, если подходящей цели нет.</returns>
    /// <remarks>Не наносит урон. При равной дистанции выигрывает последний подходящий элемент списка. Отрицательный радиус исключает все цели.</remarks>
    public UnitHealth Nearest(float reach, bool forwardOnly)
    {
        UnitHealth best = null;
        foreach (UnitHealth other in field)
        {
            if (other.IsEnemy == IsEnemy || other.Lane != Lane || other.HP <= 0)
            {
                continue;
            }
            float dx = other.transform.position.x - transform.position.x;
            if (forwardOnly)
            {
                // Враги идут влево, защитники смотрят вправо.
                if (IsEnemy && dx > 0)
                {
                    continue;
                }
                if (!IsEnemy && dx < 0)
                {
                    continue;
                }
            }
            float distance = Mathf.Abs(dx);
            if (distance > reach)
            {
                continue;
            }
            reach = distance;
            best = other;
        }
        return best;
    }

    // Проверяем весь путь за кадр, чтобы не перескочить через врага.
    /// <summary>Вычисляет допустимую координату X с зазором 0,55 до противника.</summary>
    /// <param name="destination">Желаемая мировая координата X, а не длина шага.</param>
    /// <returns>float, разрешённая конечная координата X.</returns>
    /// <remarks>Сам объект не двигает. Своих пропускает. Границы поля вызывающий код учитывает отдельно.</remarks>
    public float LimitMove(float destination)
    {
        float x = transform.position.x;
        float direction = Mathf.Sign(destination - x);
        float step = Mathf.Abs(destination - x);
        foreach (UnitHealth other in field)
        {
            if (other.IsEnemy == IsEnemy || other.Lane != Lane)
            {
                continue;
            }
            float distance = (other.transform.position.x - x) * direction;
            if (distance >= 0)
            {
                float freeSpace = Mathf.Max(0, distance - .55f);
                step = Mathf.Min(step, freeSpace);
            }
        }
        return x + direction * step;
    }

    /// <summary>Уменьшает HP и обрабатывает гибель.</summary>
    /// <param name="amount">Положительный целочисленный урон.</param>
    /// <remarks>Игнорирует неположительный урон и цель с нулевым HP. При гибели врага нужны EnemyAI и его match для выплаты. Отключает погибшего, уничтожает объекты без тега Hero. При прорыве этот метод не вызывают.</remarks>
    public void TakeDamage(int amount)
    {
        if (HP <= 0 || amount <= 0)
        {
            return;
        }
        HP = Mathf.Max(0, HP - amount);
        if (TryGetComponent(out HitFeedback flash))
        {
            flash.PlayHit();
        }
        if (HP > 0)
        {
            return;
        }
        // При прорыве враг исчезает без урона и награды.
        if (IsEnemy)
        {
            EnemyAI enemy = GetComponent<EnemyAI>();
            enemy.match.AddIncome(enemy.reward);
        }
        gameObject.SetActive(false);
        if (!CompareTag("Hero"))
        {
            Destroy(gameObject);
        }
    }
}
