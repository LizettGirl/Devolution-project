using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GridPlane grid;
    public GameObject hero;
    public GameObject enemy;
    public GameObject shooterPrefab;
    public CameraFollow cameraFollow;
    [Header("Overview")]
    [Range(20, 55)] public float overviewPitch = 40;

    [Header("Card icons / UI Toolkit")]
    public Sprite coffeeIcon;
    public Sprite staplerIcon;
    public Sprite lunchIcon;
    public Sprite packIcon;

    [System.Serializable]
    public class SpawnPoint
    {
        public EnemyAI.Kind kind;
        [Range(1, 5)] public int lane = 1;
        [Min(0), Tooltip("Секунды до появления этого врага")] public float delay = 5;
    }

    [System.Serializable]
    public class Wave
    {
        public SpawnPoint[] enemies;
    }

    [System.Serializable]
    public class Level
    {
        public Wave[] waves;
    }

    [Header("Уровни и волны")]
    public Level[] levels;
    [Min(0)] public float preparation = 8;
    [Min(0)] public float intermission = 10;
    // При перезагрузке сцены передаём только номер следующего уровня.
    public const int MainMenu = -1;
    public const int LevelMenu = -2;
    static int nextLevel = MainMenu;
    public int level { get; private set; }
    public bool inMenu { get; private set; } = true;
    public bool won { get { return ended && integrity > 0; } }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetLevel()
    {
        nextLevel = MainMenu;
    }

    public Wave[] waves { get { return levels[level].waves; } }
    SpawnPoint[] current { get { return waves[wave].enemies; } }
    public static readonly string[] unitNames = { "Кофе", "Степлер", "Обед", "Перекур" };
    [Header("Кофе, Степлер, Обед, Перекур")]
    [Min(0)] public int[] price = { 50, 75, 50, 100 };
    [Min(.1f)] public float[] cooldown = { 7, 5, 15, 20 };
    [Header("Кофе")]
    [Min(1)] public int coffeeIncome = 25;
    [Min(.1f)] public float coffeeInterval = 10;
    public readonly float[] ready = new float[4];
    [Min(1)] public int[] hp = { 30, 50, 200, 30 };
    GameObject[,] cells;
    readonly List<GameObject> enemies = new List<GameObject>();
    public int motivation { get; private set; } = 150;
    public int integrity { get; private set; } = 3;
    public int wave { get; private set; }
    public int selected { get; private set; } = -1;
    public bool controlling { get; private set; }
    public bool paused { get; private set; }
    public bool ended { get; private set; }
    public float nextSpawn { get; private set; }
    public int remaining { get { return enemies.Count + current.Length - index; } }
    public bool Waiting { get { return index == 0 && nextSpawn > Time.time; } }
    int index;
    DeploymentHud hud;
    OfficeDesk desk;
    GameObject highlight;
    Renderer tile;
    [Header("Модели союзников, затем Отчёт, Долги, Дедлайн и ПК")]
    public GameObject[] models = new GameObject[8];

    private Collider gridCollider;
    private UnitHealth heroHealth;
    internal int HeroHP { get { return heroHealth.HP; } }

    // Подготовка игры
    private void Awake()
    {
        Time.timeScale = 1;
        PrepareObjects();
        PrepareGrid();
        cameraFollow.PrepareCamera(grid);
        cells = new GameObject[grid.columns, grid.rows];
        desk = new OfficeDesk(grid, models);
        CreateHighlight();
        desk.Model(hero, 3);
        hero.GetComponent<PlayerMovement>().grid = grid;
        heroHealth = hero.GetComponent<UnitHealth>();
    }

    private void PrepareObjects()
    {
        // Копии должны оставаться выключенными до завершения настройки.
        foreach (GameObject obj in new GameObject[] { hero, enemy, shooterPrefab })
        {
            obj.SetActive(false);
            if (obj.TryGetComponent(out Rigidbody body)) body.isKinematic = true;
            foreach (Collider collider in obj.GetComponentsInChildren<Collider>())
            {
                collider.enabled = false;
            }
        }
    }

    private void PrepareGrid()
    {
        gridCollider = grid.GetComponent<Collider>();

        grid.lineColor = new Color(.46f, .48f, .51f);
        grid.lineWidth = .018f;
    }

    private void CreateHighlight()
    {
        highlight = GameObject.CreatePrimitive(PrimitiveType.Cube);
        highlight.name = "Подсветка клетки";
        highlight.GetComponent<Collider>().enabled = false;
        highlight.transform.localScale = new Vector3(.94f, .02f, .94f);
        tile = highlight.GetComponent<Renderer>();
        tile.sharedMaterial = desk.green;
        highlight.SetActive(false);
    }

    private void Start()
    {
        hud = new DeploymentHud(transform, new[] { coffeeIcon, staplerIcon, lunchIcon, packIcon });
        ExitControl();
        if (nextLevel == LevelMenu) hud.OpenLevels();
        if (nextLevel >= 0) Play(nextLevel);
        nextLevel = MainMenu;
    }

    private void OnDestroy()
    {
        hud?.Dispose();
        desk?.Dispose();
        Time.timeScale = 1;
    }

    // Управление уровнями
    public void Play(int number)
    {
        if (!inMenu || number < 0 || number >= levels.Length) return;
        if (levels[number].waves.Length == 0) return;
        inMenu = false;
        level = number;
        BeginWave(preparation);
    }

    public void Replay()
    {
        Reload(level);
    }

    public void Reload(int number)
    {
        nextLevel = number;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Волны противников
    private void Update()
    {
        if (inMenu || ended || paused) return;

        RemoveInactiveEnemies();
        if (index < current.Length) SpawnWhenReady();
        else if (enemies.Count == 0) CompleteWave();
    }

    private void RemoveInactiveEnemies()
    {
        // Идём с конца, чтобы после удаления не пропустить соседний элемент.
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (!enemies[i] || !enemies[i].activeSelf) enemies.RemoveAt(i);
        }
    }

    private void SpawnWhenReady()
    {
        if (Time.time < nextSpawn) return;

        SpawnPoint point = current[index];
        index++;
        // В Inspector номера линий начинаются с 1, в массиве с 0.
        Spawn(point.lane - 1, point.kind);
        if (index < current.Length) nextSpawn = Time.time + current[index].delay;
    }

    private void CompleteWave()
    {
        if (wave + 1 == waves.Length) Finish();
        else
        {
            wave++;
            BeginWave(intermission);
        }
    }

    private void BeginWave(float wait)
    {
        index = 0;
        nextSpawn = Time.time + wait;
        if (current.Length > 0) nextSpawn += current[0].delay;
    }

    private void Spawn(int lane, EnemyAI.Kind kind)
    {
        Vector3 position = grid.GetCellCenter(grid.columns, lane) + Vector3.up * .29f;
        GameObject spawnedEnemy = Instantiate(enemy, position, Quaternion.identity);
        spawnedEnemy.name = kind.ToString();
        desk.Model(spawnedEnemy, 4 + (int)kind);
        // OnEnable использует характеристики, которые задаёт Setup.
        spawnedEnemy.GetComponent<EnemyAI>().Setup(this, kind, lane);
        enemies.Add(spawnedEnemy);
        spawnedEnemy.SetActive(true);
    }

    // Победа и поражение
    public void Breach()
    {
        if (inMenu || paused || ended) return;

        integrity--;
        if (integrity == 0) Finish();
    }

    private void Finish()
    {
        ended = true;
        ExitControl();
        Time.timeScale = 0;
    }

    // Камера, ввод и интерфейс в конце кадра
    private void LateUpdate()
    {
        if (!controlling && !paused && !ended) cameraFollow.FrameGrid(overviewPitch);
        HandleInput();
        hud.Refresh(this);
    }

    public void TogglePause()
    {
        paused = !paused;
        if (paused) Time.timeScale = 0;
        else Time.timeScale = 1;
        CursorMode();
    }

    private void HandleInput()
    {
        highlight.SetActive(false);
        bool click = Input.GetMouseButtonDown(0);
        bool escape = Input.GetKeyDown(KeyCode.Escape);
        if (inMenu || ended || paused)
        {
            hud.MenuInput(this, click, escape);
            return;
        }
        if (controlling && !hero.activeSelf)
        {
            ExitControl();
            return;
        }
        if (escape)
        {
            TogglePause();
            return;
        }
        if (controlling)
        {
            HandleHeroInput(click);
            return;
        }
        HandlePlacementInput(click);
    }

    private void HandleHeroInput(bool click)
    {
        if (Input.GetKeyDown(KeyCode.R)) ExitControl();
        else if (click) CursorMode();
    }

    private void HandlePlacementInput(bool click)
    {
        if (Input.GetMouseButtonDown(1))
        {
            selected = -1;
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            KeyCode key = (KeyCode)((int)KeyCode.Alpha1 + i);
            if (Input.GetKeyDown(key))
            {
                SelectCard(i);
                return;
            }
        }

        if (hud.Hit(out int card))
        {
            if (click && card >= 0) SelectCard(card);
            return;
        }
        if (selected < 0) return;
        HandleGridInput(click);
    }

    private void HandleGridInput(bool click)
    {
        Ray ray = cameraFollow.View.ScreenPointToRay(Input.mousePosition);
        if (!gridCollider.Raycast(ray, out RaycastHit hit, 100)) return;
        if (!grid.TryGetCell(hit.point, out int x, out int y)) return;
        highlight.transform.position = grid.GetCellCenter(x, y) + Vector3.up * .016f;
        if (CanPlace(x, y)) tile.sharedMaterial = desk.green;
        else tile.sharedMaterial = desk.red;
        highlight.SetActive(true);
        if (click) TryPlace(x, y);
    }

    public bool Available(int i)
    {
        if (i < 0 || i >= 4) return false;
        if (inMenu || controlling || ended || paused) return false;

        return motivation >= price[i] && Time.time >= ready[i];
    }

    public void SelectCard(int i)
    {
        if (selected == i) selected = -1;
        else if (Available(i)) selected = i;
    }

    private bool CanPlace(int x, int y)
    {
        if (!Available(selected)) return false;
        if (x < 0 || x >= grid.columns || y < 0 || y >= grid.rows) return false;
        // После смерти объект отключается и клетка сразу свободна.
        if (cells[x, y] && cells[x, y].activeSelf) return false;
        Vector3 center = grid.GetCellCenter(x, y);
        foreach (GameObject foe in enemies)
        {
            if (!foe || !foe.activeSelf) continue;
            if (foe.GetComponent<UnitHealth>().Lane != y) continue;

            float distance = Mathf.Abs(foe.transform.position.x - center.x);
            if (distance < .55f) return false;
        }
        return true;
    }

    // Размещение союзников
    public void TryPlace(int x, int y)
    {
        if (!CanPlace(x, y)) return;
        highlight.SetActive(false);
        int card = selected;
        GameObject unit;
        if (card == 3)
        {
            // Перекур уже есть в сцене. При повторной установке восстанавливаем его HP.
            unit = hero;
            PrepareUnit(unit, card, x, y);
            EnterControl();
        }
        else
        {
            unit = Instantiate(shooterPrefab);
            PrepareUnit(unit, card, x, y);
            ConfigureDefender(unit, card);
            cells[x, y] = unit;
        }

        unit.SetActive(true);
        PayForUnit(card);
        selected = -1;
    }

    private void PrepareUnit(GameObject unit, int card, int x, int y)
    {
        unit.transform.position = grid.GetCellCenter(x, y) + Vector3.up * .24f;
        unit.name = unitNames[card];
        unit.GetComponent<UnitHealth>().Setup(hp[card], y);
    }

    private void ConfigureDefender(GameObject unit, int card)
    {
        desk.Model(unit, card);
        // Только Степлер стреляет. Для Обеда достаточно здоровья и модели.
        Stapler stapler = unit.GetComponent<Stapler>();
        stapler.enabled = card == 1;
        if (card == 0)
        {
            // Coffee читает match в OnEnable, поэтому задаём ссылку до включения.
            Coffee coffee = unit.AddComponent<Coffee>();
            coffee.match = this;
        }
    }

    // Экономика
    public void AddIncome(int amount)
    {
        motivation += amount;
    }

    private void PayForUnit(int card)
    {
        motivation -= price[card];
        // У Перекура отсчёт начинается при выходе из управления.
        if (card != 3) ready[card] = Time.time + cooldown[card];
    }

    // Управление Перекуром

    private void EnterControl()
    {
        controlling = true;
        cameraFollow.ShowHero(hero.transform);
        CursorMode();
    }

    public void ExitControl()
    {
        if (controlling) ready[3] = Time.time + cooldown[3];
        hero.SetActive(false);
        controlling = false;
        selected = -1;
        cameraFollow.FollowTarget(null);
        CursorMode();
        cameraFollow.FrameGrid(overviewPitch);
    }

    private void CursorMode()
    {
        bool locked = controlling && !paused;
        if (locked) Cursor.lockState = CursorLockMode.Locked;
        else Cursor.lockState = CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
