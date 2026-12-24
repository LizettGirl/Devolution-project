using UnityEngine;

public class UnitPlacement : MonoBehaviour
{
    private GameManager game;
    private WaveManager waves;
    private GameObject[,] cells;
    internal int selected = -1;
    public readonly float[] ready = new float[4];

    internal void Setup(GameManager match, WaveManager waveManager)
    {
        game = match;
        waves = waveManager;
        cells = new GameObject[game.grid.columns, game.grid.rows];
    }

    internal bool Available(int card)
    {
        if (card < 0 || card >= ready.Length) return false;
        if (game.inMenu || game.controlling || game.ended || game.paused) return false;
        return game.motivation >= game.price[card] && Time.time >= ready[card];
    }

    internal void SelectCard(int card)
    {
        if (selected == card) selected = -1;
        else if (Available(card)) selected = card;
    }

    internal bool CanPlace(int x, int y)
    {
        if (!Available(selected)) return false;
        GridPlane grid = game.grid;
        if (x < 0 || x >= grid.columns || y < 0 || y >= grid.rows) return false;
        // Выключенный юнит больше не занимает клетку.
        if (cells[x, y] && cells[x, y].activeSelf) return false;
        return !waves.EnemyAt(grid.GetCellCenter(x, y).x, y);
    }

    internal void Place(int x, int y)
    {
        int card = selected;
        GameObject unit;
        if (card == 3) unit = game.hero;
        else unit = Instantiate(game.shooterPrefab);

        unit.transform.position = game.grid.GetCellCenter(x, y) + Vector3.up * .24f;
        unit.name = GameManager.unitNames[card];
        unit.GetComponent<UnitHealth>().Setup(game.hp[card], y);

        if (card == 3)
        {
            // Перекур уже есть в сцене. Setup восстанавливает его здоровье.
            game.EnterControl();
        }
        else
        {
            game.desk.Model(unit, card);
            // У Обеда и Кофе отключаем стрельбу.
            unit.GetComponent<Stapler>().enabled = card == 1;
            if (card == 0)
            {
                // Coffee читает match в OnEnable, до включения задаём ссылку.
                Coffee coffee = unit.AddComponent<Coffee>();
                coffee.match = game;
            }
            cells[x, y] = unit;
        }
        unit.SetActive(true);
    }

    internal void CompletePurchase(int card)
    {
        // У Перекура отсчёт начинается в ExitControl.
        if (card != 3) ready[card] = Time.time + game.cooldown[card];
        selected = -1;
    }
}
