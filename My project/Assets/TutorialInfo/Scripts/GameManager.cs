using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Координирует выбор уровня, волны, установку защитников и состояние матча. Находится на объекте GameManager в SampleScene.</summary>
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
    public bool won
    {
        get { return ended && integrity > 0; }
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetLevel()
    {
        nextLevel = MainMenu;
    }

    public Wave[] waves
    {
        get { return levels[level].waves; }
    }
    SpawnPoint[] current
    {
        get { return waves[wave].enemies; }
    }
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
    public int remaining
    {
        get { return enemies.Count + current.Length - index; }
    }
    public bool Waiting
    {
        get { return index == 0 && nextSpawn > Time.time; }
    }
    int index;
    DeploymentHud hud;
    Camera view;
    OfficeDesk desk;
    GameObject highlight;
    Renderer tile;
    [Header("Модели союзников, затем Отчёт, Долги, Дедлайн и ПК")]
    public GameObject[] models = new GameObject[8];

    private Collider gridCollider;
    private UnitHealth heroHealth;
    internal int HeroHP
    {
        get { return heroHealth.HP; }
    }

    // Подготовка игры
    private void Awake()
    {
        Time.timeScale = 1;
        PrepareObjects();
        PrepareGrid();
        PrepareCamera();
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
            if (obj.TryGetComponent(out Rigidbody body))
            {
                body.isKinematic = true;
            }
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

    private void PrepareCamera()
    {
        view = Camera.main;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color(.24f, .27f, .32f);
        view.transform.localPosition = Vector3.zero;
        view.transform.localRotation = Quaternion.identity;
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
        if (nextLevel == LevelMenu)
        {
            hud.OpenLevels();
        }
        if (nextLevel >= 0)
        {
            Play(nextLevel);
        }
        nextLevel = MainMenu;
    }

    private void OnDestroy()
    {
        hud?.Dispose();
        desk?.Dispose();
        Time.timeScale = 1;
    }

    // Управление уровнями
    /// <summary>Запускает уровень из меню.</summary>
    /// <param name="number">Индекс уровня от нуля.</param>
    /// <remarks>Неверный индекс, отсутствие волн или повторный запуск вне меню дают ранний выход. При успехе сохраняет уровень, закрывает меню и планирует первую волну. Нужны заполненные массивы уровней и волн.</remarks>
    public void Play(int number)
    {
        if (!inMenu || number < 0 || number >= levels.Length)
        {
            return;
        }
        if (levels[number].waves.Length == 0)
        {
            return;
        }
        inMenu = false;
        level = number;
        BeginWave(preparation);
    }

    /// <summary>Повторно загружает текущий уровень.</summary>
    /// <remarks>Вызывать после поражения. Передаёт текущий индекс в Reload. Состояние объектов сцены создаётся заново.</remarks>
    public void Replay()
    {
        Reload(level);
    }

    /// <summary>Запоминает назначение и заново загружает активную сцену.</summary>
    /// <param name="number">Индекс уровня, MainMenu (−1) или LevelMenu (−2).</param>
    /// <remarks>Освобождает курсор и восстанавливает ход времени. Сцена должна быть включена в сборку. При неверном положительном индексе Play оставит меню открытым.</remarks>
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
        if (inMenu || ended || paused)
        {
            return;
        }

        RemoveInactiveEnemies();
        if (index < current.Length)
        {
            SpawnWhenReady();
        }
        else if (enemies.Count == 0)
        {
            CompleteWave();
        }
    }

    private void RemoveInactiveEnemies()
    {
        // Идём с конца, чтобы после удаления не пропустить соседний элемент.
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (!enemies[i] || !enemies[i].activeSelf)
            {
                enemies.RemoveAt(i);
            }
        }
    }

    private void SpawnWhenReady()
    {
        if (Time.time < nextSpawn)
        {
            return;
        }

        SpawnPoint point = current[index];
        index++;
        // В Inspector номера линий начинаются с 1, в массиве с 0.
        Spawn(point.lane - 1, point.kind);
        if (index < current.Length)
        {
            nextSpawn = Time.time + current[index].delay;
        }
    }

    private void CompleteWave()
    {
        if (wave + 1 == waves.Length)
        {
            Finish();
        }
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
        if (current.Length > 0)
        {
            nextSpawn += current[0].delay;
        }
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
    /// <summary>Снимает одно очко прочности ПК при прорыве.</summary>
    /// <remarks>Вызывать один раз после удаления прорвавшегося врага с поля. В меню, на паузе и после конца игры ничего не меняет. При нуле завершает матч.</remarks>
    public void Breach()
    {
        if (inMenu || paused || ended)
        {
            return;
        }

        integrity--;
        if (integrity == 0)
        {
            Finish();
        }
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
        if (!controlling && !paused && !ended)
        {
            FrameGrid();
        }
        HandleInput();
        hud.Refresh(this);
    }

    /// <summary>Переключает паузу, масштаб времени и режим курсора.</summary>
    /// <remarks>Вызывать только в текущем матче. Метод сам не проверяет меню и конец игры. Повторный вызов снимает паузу.</remarks>
    public void TogglePause()
    {
        paused = !paused;
        if (paused)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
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
        if (Input.GetKeyDown(KeyCode.R))
        {
            ExitControl();
        }
        else if (click)
        {
            CursorMode();
        }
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
            if (click && card >= 0)
            {
                SelectCard(card);
            }
            return;
        }
        if (selected < 0)
        {
            return;
        }
        HandleGridInput(click);
    }

    private void HandleGridInput(bool click)
    {
        Ray ray = view.ScreenPointToRay(Input.mousePosition);
        if (!gridCollider.Raycast(ray, out RaycastHit hit, 100))
        {
            return;
        }
        if (!grid.TryGetCell(hit.point, out int x, out int y))
        {
            return;
        }
        highlight.transform.position = grid.GetCellCenter(x, y) + Vector3.up * .016f;
        if (CanPlace(x, y))
        {
            tile.sharedMaterial = desk.green;
        }
        else
        {
            tile.sharedMaterial = desk.red;
        }
        highlight.SetActive(true);
        if (click)
        {
            TryPlace(x, y);
        }
    }

    /// <summary>Проверяет доступность карточки без изменения игры.</summary>
    /// <param name="i">Индекс карточки от 0 до 3. Степлер имеет индекс 1.</param>
    /// <returns>true при корректном индексе, активной стратегии, достаточном балансе и истёкшей перезарядке. Иначе false.</returns>
    /// <remarks>Клетка здесь не проверяется. Массивы цен и таймеров должны содержать четыре элемента.</remarks>
    public bool Available(int i)
    {
        if (i < 0 || i >= 4)
        {
            return false;
        }
        if (inMenu || controlling || ended || paused)
        {
            return false;
        }

        return motivation >= price[i] && Time.time >= ready[i];
    }

    /// <summary>Выбирает доступную карточку или снимает повторный выбор.</summary>
    /// <param name="i">Индекс карточки от 0 до 3. Степлер имеет индекс 1.</param>
    /// <remarks>Недоступная другая карточка сохраняет старый выбор. Индекс −1 означает отсутствие выбора. Перед установкой проверьте selected.</remarks>
    public void SelectCard(int i)
    {
        if (selected == i)
        {
            selected = -1;
        }
        else if (Available(i))
        {
            selected = i;
        }
    }

    private bool CanPlace(int x, int y)
    {
        if (!Available(selected))
        {
            return false;
        }
        if (x < 0 || x >= grid.columns || y < 0 || y >= grid.rows)
        {
            return false;
        }
        // После смерти объект отключается и клетка сразу свободна.
        if (cells[x, y] && cells[x, y].activeSelf)
        {
            return false;
        }
        Vector3 center = grid.GetCellCenter(x, y);
        foreach (GameObject foe in enemies)
        {
            if (!foe || !foe.activeSelf)
            {
                continue;
            }
            if (foe.GetComponent<UnitHealth>().Lane != y)
            {
                continue;
            }

            float distance = Mathf.Abs(foe.transform.position.x - center.x);
            if (distance < .55f)
            {
                return false;
            }
        }
        return true;
    }

    // Размещение союзников
    /// <summary>Проверяет клетку и размещает выбранного защитника.</summary>
    /// <param name="x">Столбец от 0 до 9.</param>
    /// <param name="y">Строка от 0 до 4, в мире соответствует оси Z.</param>
    /// <remarks>Вызывать после Awake при выбранной карточке. При отказе сохраняет выбор и баланс. При успехе активирует объект, списывает цену и сбрасывает выбор. Перекур запускает ручной режим, остальные занимают клетку и начинают перезарядку. Нужны ссылки на шаблоны с компонентами UnitHealth и Stapler для стационарных юнитов.</remarks>
    public void TryPlace(int x, int y)
    {
        if (!CanPlace(x, y))
        {
            return;
        }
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
    /// <summary>Прибавляет сумму к мотивации.</summary>
    /// <param name="amount">Количество единиц мотивации.</param>
    /// <remarks>Вызывают Кофе и обработчик гибели врага. Проверки знака и паузы внутри нет. Отрицательная сумма уменьшит баланс.</remarks>
    public void AddIncome(int amount)
    {
        motivation += amount;
    }

    private void PayForUnit(int card)
    {
        motivation -= price[card];
        // У Перекура отсчёт начинается при выходе из управления.
        if (card != 3)
        {
            ready[card] = Time.time + cooldown[card];
        }
    }

    // Управление Перекуром

    private void EnterControl()
    {
        controlling = true;
        view.orthographic = false;
        view.fieldOfView = 54;
        cameraFollow.distance = 3;
        cameraFollow.transform.rotation = Quaternion.Euler(15, 90, 0);
        cameraFollow.FollowTarget(hero.transform);
        CursorMode();
    }

    /// <summary>Отключает героя и возвращает обзор поля.</summary>
    /// <remarks>Сбрасывает выбор и цель камеры. Только при активном управлении назначает время готовности Перекура. Вызов вне ручного режима тоже снимает выбор.</remarks>
    public void ExitControl()
    {
        if (controlling)
        {
            ready[3] = Time.time + cooldown[3];
        }
        hero.SetActive(false);
        controlling = false;
        selected = -1;
        cameraFollow.FollowTarget(null);
        CursorMode();
        FrameGrid();
    }

    // Камера обзора
    private void FrameGrid()
    {
        view.orthographic = false;
        view.fieldOfView = 36;
        Quaternion rotation = Quaternion.Euler(overviewPitch, 0f, 0f);
        Vector3 position = GetOverviewPosition(rotation);
        cameraFollow.transform.SetPositionAndRotation(position, rotation);
    }

    private Vector3 GetOverviewPosition(Quaternion rotation)
    {
        Quaternion inverse = Quaternion.Inverse(rotation);
        float slope = Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * .5f);
        float horizontal = slope * view.aspect * .91f;
        float distance = 0;
        float bottom = float.NegativeInfinity;
        float top = float.NegativeInfinity;

        // Проверяем восемь углов объёма поля в координатах камеры.
        // Сверху оставляем место для панели с карточками.
        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = inverse * GetFieldCorner(i);
            distance = Mathf.Max(distance, Mathf.Abs(corner.x) / horizontal - corner.z);
            bottom = Mathf.Max(bottom, -corner.y - .90f * slope * corner.z);
            top = Mathf.Max(top, corner.y - .34f * slope * corner.z);
        }

        distance = Mathf.Max(distance, (bottom + top) / (1.24f * slope));
        float offset = (top - bottom + .56f * slope * distance) * .5f;
        return grid.transform.position + rotation * new Vector3(0, offset, -distance);
    }

    private Vector3 GetFieldCorner(int number)
    {
        // По краям оставляем место для ПК и появления врагов.
        float halfWidth = .5f * (grid.columns * grid.cellSize + 2.9f);
        float halfDepth = .5f * (grid.rows * grid.cellSize);
        Vector3 corner = new Vector3(-halfWidth, 0, -halfDepth);

        // Сторона меняется каждый угол, высота каждые два, глубина каждые четыре.
        if (number % 2 == 1)
        {
            corner.x = halfWidth;
        }
        if (number % 4 >= 2)
        {
            corner.y = 1.25f;
        }
        if (number >= 4)
        {
            corner.z = halfDepth;
        }
        return corner;
    }

    private void CursorMode()
    {
        bool locked = controlling && !paused;
        if (locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
        }
        Cursor.visible = !locked;
    }
}
