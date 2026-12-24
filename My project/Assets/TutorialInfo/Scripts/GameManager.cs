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
    public static readonly string[] unitNames = { "Кофе", "Степлер", "Обед", "Перекур" };
    [Header("Кофе, Степлер, Обед, Перекур")]
    [Min(0)] public int[] price = { 50, 75, 50, 100 };
    [Min(.1f)] public float[] cooldown = { 7, 5, 15, 20 };
    [Header("Кофе")]
    [Min(1)] public int coffeeIncome = 25;
    [Min(.1f)] public float coffeeInterval = 10;
    public float[] ready { get { return placement.ready; } }
    [Min(1)] public int[] hp = { 30, 50, 200, 30 };
    private UnitPlacement placement;
    private WaveManager waveManager;
    public int motivation { get; private set; } = 150;
    public int integrity { get; private set; } = 3;
    public int wave { get { return waveManager.wave; } }
    public int selected { get { return placement.selected; } }
    public bool controlling { get; private set; }
    public bool paused { get; private set; }
    public bool ended { get; private set; }
    public float nextSpawn { get { return waveManager.nextSpawn; } }
    public int remaining { get { return waveManager.remaining; } }
    public bool Waiting { get { return waveManager.Waiting; } }

    DeploymentHud hud;
    internal OfficeDesk desk { get; private set; }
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
        waveManager = GetComponent<WaveManager>();
        PrepareObjects();
        PrepareGrid();
        cameraFollow.PrepareCamera(grid);
        placement = GetComponent<UnitPlacement>();
        placement.Setup(this, waveManager);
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
        waveManager.StartLevel(this);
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

        if (waveManager.UpdateWaves()) Finish();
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
            placement.selected = -1;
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
        if (placement.CanPlace(x, y)) tile.sharedMaterial = desk.green;
        else tile.sharedMaterial = desk.red;
        highlight.SetActive(true);
        if (click) TryPlace(x, y);
    }

    // Сохраняем публичные методы выбора и установки для существующих вызовов.
    public bool Available(int i)
    {
        return placement.Available(i);
    }

    public void SelectCard(int i)
    {
        placement.SelectCard(i);
    }

    public void TryPlace(int x, int y)
    {
        if (!placement.CanPlace(x, y)) return;
        highlight.SetActive(false);
        int card = selected;
        placement.Place(x, y);
        motivation -= price[card];
        placement.CompletePurchase(card);
    }

    // Экономика
    public void AddIncome(int amount)
    {
        motivation += amount;
    }

    // Управление Перекуром

    internal void EnterControl()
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
        placement.selected = -1;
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
