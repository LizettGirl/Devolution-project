using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    private GameManager game;
    private readonly List<UnitHealth> enemies = new List<UnitHealth>();
    private GameManager.SpawnPoint[] current;
    private int index;

    public int wave { get; private set; }
    public float nextSpawn { get; private set; }
    public int remaining { get { return enemies.Count + current.Length - index; } }
    public bool Waiting { get { return index == 0 && nextSpawn > Time.time; } }

    internal void StartLevel(GameManager match)
    {
        game = match;
        wave = 0;
        BeginWave(game.preparation);
    }

    private void BeginWave(float wait)
    {
        current = game.waves[wave].enemies;
        index = 0;
        nextSpawn = Time.time + wait;
        if (current.Length > 0) nextSpawn += current[0].delay;
    }

    // Возвращаем true, только когда на поле не осталось врагов последней волны.
    internal bool UpdateWaves()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (!enemies[i] || !enemies[i].gameObject.activeSelf)
                enemies.RemoveAt(i);
        }

        if (index < current.Length)
        {
            if (Time.time < nextSpawn) return false;

            GameManager.SpawnPoint point = current[index];
            index++;
            // В Inspector номера линий начинаются с 1, в массиве с 0.
            Spawn(point.lane - 1, point.kind);
            if (index < current.Length) nextSpawn = Time.time + current[index].delay;
            return false;
        }

        if (enemies.Count > 0) return false;
        if (wave + 1 == game.waves.Length) return true;

        wave++;
        BeginWave(game.intermission);
        return false;
    }

    private void Spawn(int lane, EnemyAI.Kind kind)
    {
        GridPlane grid = game.grid;
        Vector3 position = grid.GetCellCenter(grid.columns, lane) + Vector3.up * .29f;
        GameObject enemy = Instantiate(game.enemy, position, Quaternion.identity);
        enemy.name = kind.ToString();
        game.desk.Model(enemy, 4 + (int)kind);
        // OnEnable использует характеристики, которые задаёт Setup.
        enemy.GetComponent<EnemyAI>().Setup(game, kind, lane);
        enemies.Add(enemy.GetComponent<UnitHealth>());
        enemy.SetActive(true);
    }

    internal bool EnemyAt(float x, int lane)
    {
        foreach (UnitHealth enemy in enemies)
        {
            if (!enemy || !enemy.gameObject.activeSelf || enemy.Lane != lane) continue;
            if (Mathf.Abs(enemy.transform.position.x - x) < .55f) return true;
        }
        return false;
    }
}
