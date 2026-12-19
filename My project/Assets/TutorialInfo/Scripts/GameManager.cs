using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Координирует выбор уровня, волны, установку защитников и состояние матча. Находится на объекте GameManager в SampleScene.</summary>
public class GameManager : MonoBehaviour
{
    public GridPlane grid;
    public GameObject hero, enemy, shooterPrefab;
    public CameraFollow cameraFollow;
    [Header("Overview")]
    [Range(20,55)] public float overviewPitch = 40;

    [Header("Card icons / UI Toolkit")]
    public Sprite coffeeIcon, staplerIcon, lunchIcon, packIcon;

    [System.Serializable]
    public class SpawnPoint
    {
        public EnemyAI.Kind kind;
        [Range(1,5)] public int lane = 1;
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
    [Min(0)] public float preparation = 8, intermission = 10;
    // При перезагрузке сцены передаём только номер следующего уровня.
    public const int MainMenu = -1;
    public const int LevelMenu = -2;
    static int nextLevel = MainMenu;
    public int level { get; private set; }
    public bool inMenu { get; private set; } = true;
    public bool won => ended && integrity > 0;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetLevel() => nextLevel = MainMenu;

    public Wave[] waves => levels[level].waves;
    SpawnPoint[] current => waves[wave].enemies;
    public static readonly string[] unitNames = {"Кофе","Степлер","Обед","Перекур"};
    [Header("Кофе, Степлер, Обед, Перекур")]
    [Min(0)] public int[] price = {50,75,50,100};
    [Min(.1f)] public float[] cooldown = {7,5,15,20};
    [Header("Кофе")]
    [Min(1)] public int coffeeIncome = 25;
    [Min(.1f)] public float coffeeInterval = 10;
    public readonly float[] ready = new float[4];
    [Min(1)] public int[] hp = {30,50,200,30};
    GameObject[,] cells;
    readonly List<GameObject> enemies = new();
    public int motivation {get; private set;} = 150;
    public int integrity {get; private set;} = 3;
    public int wave {get; private set;}
    public int selected {get; private set;} = -1;
    public bool controlling {get; private set;}
    public bool paused {get; private set;}
    public bool ended {get; private set;}
    public float nextSpawn {get; private set;}
    public int remaining => enemies.Count + current.Length - index;
    public bool Waiting => index == 0 && nextSpawn > Time.time;
    int index;
    DeploymentHud hud;
    Camera view;
    OfficeDesk desk;
    GameObject highlight;
    Renderer tile;
    [Header("Модели союзников, затем Отчёт, Долги, Дедлайн и ПК")]
    public GameObject[] models = new GameObject[8];

    void Awake()
    {
        Time.timeScale = 1;
        foreach (var obj in new[]{hero, enemy, shooterPrefab})
        {
            obj.SetActive(false);
            if (obj.TryGetComponent(out Rigidbody body)) body.isKinematic = true;
            foreach (var col in obj.GetComponentsInChildren<Collider>()) col.enabled = false;
        }
        grid.lineColor = new Color(.46f,.48f,.51f);
        grid.lineWidth = .018f;
        view = Camera.main;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color(.24f,.27f,.32f);
        view.transform.localPosition = Vector3.zero;
        view.transform.localRotation = Quaternion.identity;
        cells = new GameObject[grid.columns,grid.rows];
        desk = new OfficeDesk(grid,models);
        highlight = GameObject.CreatePrimitive(PrimitiveType.Cube);
        highlight.name = "Подсветка клетки";
        highlight.GetComponent<Collider>().enabled = false;
        highlight.transform.localScale = new Vector3(.94f,.02f,.94f);
        tile = highlight.GetComponent<Renderer>();
        tile.sharedMaterial = desk.green;
        highlight.SetActive(false);
        desk.Model(hero,3);
        hero.GetComponent<PlayerMovement>().grid = grid;
    }
    void Start()
    {
        hud = new DeploymentHud(transform, new[]{coffeeIcon, staplerIcon, lunchIcon, packIcon});
        ExitControl();
        if (nextLevel == LevelMenu) hud.OpenLevels();
        if (nextLevel >= 0) Play(nextLevel);
        nextLevel = MainMenu;
    }

    /// <summary>Запускает уровень из меню.</summary>
    /// <param name="number">Индекс уровня от нуля.</param>
    /// <remarks>Неверный индекс, отсутствие волн или повторный запуск вне меню дают ранний выход. При успехе сохраняет уровень, закрывает меню и планирует первую волну. Нужны заполненные массивы уровней и волн.</remarks>
    public void Play(int number)
    {
        if (!inMenu || number < 0 || number >= levels.Length || levels[number].waves.Length == 0) return;
        inMenu = false;
        level = number;
        BeginWave(preparation);
    }
    void OnDestroy()
    {
        hud?.Dispose();
        desk?.Dispose();
        Time.timeScale = 1;
    }
    /// <summary>Прибавляет сумму к мотивации.</summary>
    /// <param name="amount">Количество единиц мотивации.</param>
    /// <remarks>Вызывают Кофе и обработчик гибели врага. Проверки знака и паузы внутри нет. Отрицательная сумма уменьшит баланс.</remarks>
    public void AddIncome(int amount) => motivation += amount;

    void Update()
    {
        if (inMenu || ended || paused) return;
        for (int i=enemies.Count-1;i>=0;i--)
            if (!enemies[i] || !enemies[i].activeSelf) enemies.RemoveAt(i);

        if (index < current.Length)
        {
            if (Time.time < nextSpawn) return;
            var point = current[index++];
            Spawn(point.lane-1,point.kind);
            if (index < current.Length) nextSpawn = Time.time + current[index].delay;
        }
        else if (enemies.Count == 0)
        {
            // Все враги волны уничтожены или дошли до ПК.
            if (wave + 1 == waves.Length) Finish();
            else
            {
                wave++;
                BeginWave(intermission);
            }
        }
    }

    void BeginWave(float wait)
    {
        index = 0;
        nextSpawn = Time.time + wait;
        if (current.Length > 0) nextSpawn += current[0].delay;
    }

    void Spawn(int lane, EnemyAI.Kind kind)
    {
        var obj = Instantiate(enemy, grid.GetCellCenter(grid.columns,lane) + Vector3.up*.29f, Quaternion.identity);
        obj.name = kind.ToString();
        desk.Model(obj,4 + (int)kind);
        obj.GetComponent<EnemyAI>().Setup(this,kind,lane);
        enemies.Add(obj);
        obj.SetActive(true);
    }
    /// <summary>Снимает одно очко прочности ПК при прорыве.</summary>
    /// <remarks>Вызывать один раз после удаления прорвавшегося врага с поля. В меню, на паузе и после конца игры ничего не меняет. При нуле завершает матч.</remarks>
    public void Breach()
    {
        if (!inMenu && !paused && !ended && --integrity == 0) Finish();
    }
    void Finish()
    {
        ended = true;
        ExitControl();
        Time.timeScale = 0;
    }
    /// <summary>Повторно загружает текущий уровень.</summary>
    /// <remarks>Вызывать после поражения. Передаёт текущий индекс в Reload. Состояние объектов сцены создаётся заново.</remarks>
    public void Replay() => Reload(level);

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
    void LateUpdate()
    {
        if (!controlling && !paused && !ended) FrameGrid();
        HandleInput();
        hud.Refresh(this);
    }
    /// <summary>Переключает паузу, масштаб времени и режим курсора.</summary>
    /// <remarks>Вызывать только в текущем матче. Метод сам не проверяет меню и конец игры. Повторный вызов снимает паузу.</remarks>
    public void TogglePause()
    {
        paused = !paused;
        Time.timeScale = paused ? 0 : 1;
        CursorMode();
    }

    void HandleInput()
    {
        highlight.SetActive(false);
        bool click = Input.GetMouseButtonDown(0);
        bool escape = Input.GetKeyDown(KeyCode.Escape);
        if (inMenu || ended || paused)
        {
            hud.MenuInput(this,click,escape);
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
            if (Input.GetKeyDown(KeyCode.R)) ExitControl();
            else if (click) CursorMode();
            return;
        }
        if (Input.GetMouseButtonDown(1)) { selected = -1; return; }
        for (int i=0;i<4;i++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) { SelectCard(i); return; }
        if (hud.Hit(out int card))
        {
            if (click && card >= 0) SelectCard(card);
            return;
        }
        if (selected < 0) return;
        Ray ray = view.ScreenPointToRay(Input.mousePosition);
        if (!grid.GetComponent<Collider>().Raycast(ray,out var hit,100) ||
            !grid.TryGetCell(hit.point,out int x,out int y)) return;
        highlight.transform.position = grid.GetCellCenter(x,y) + Vector3.up*.016f;
        tile.sharedMaterial = CanPlace(x,y) ? desk.green : desk.red;
        highlight.SetActive(true);
        if (click) TryPlace(x,y);
    }
    /// <summary>Проверяет доступность карточки без изменения игры.</summary>
    /// <param name="i">Индекс карточки от 0 до 3. Степлер имеет индекс 1.</param>
    /// <returns>true при корректном индексе, активной стратегии, достаточном балансе и истёкшей перезарядке. Иначе false.</returns>
    /// <remarks>Клетка здесь не проверяется. Массивы цен и таймеров должны содержать четыре элемента.</remarks>
    public bool Available(int i) => i>=0 && i<4 && !inMenu && !controlling && !ended && !paused &&
        motivation >= price[i] && Time.time >= ready[i];
    /// <summary>Выбирает доступную карточку или снимает повторный выбор.</summary>
    /// <param name="i">Индекс карточки от 0 до 3. Степлер имеет индекс 1.</param>
    /// <remarks>Недоступная другая карточка сохраняет старый выбор. Индекс −1 означает отсутствие выбора. Перед установкой проверьте selected.</remarks>
    public void SelectCard(int i)
    {
        if (selected == i) selected = -1;
        else if (Available(i)) selected = i;
    }
    bool CanPlace(int x,int y)
    {
        if (!Available(selected) || x<0 || x>=grid.columns || y<0 || y>=grid.rows) return false;
        // После смерти объект отключается и клетка сразу свободна.
        if (cells[x,y] && cells[x,y].activeSelf) return false;
        var center = grid.GetCellCenter(x,y);
        foreach (var foe in enemies)
            if (foe && foe.activeSelf && foe.GetComponent<UnitHealth>().Lane == y &&
                Mathf.Abs(foe.transform.position.x-center.x) < .55f) return false;
        return true;
    }

    /// <summary>Проверяет клетку и размещает выбранного защитника.</summary>
    /// <param name="x">Столбец от 0 до 9.</param>
    /// <param name="y">Строка от 0 до 4, в мире соответствует оси Z.</param>
    /// <remarks>Вызывать после Awake при выбранной карточке. При отказе сохраняет выбор и баланс. При успехе активирует объект, списывает цену и сбрасывает выбор. Перекур запускает ручной режим, остальные занимают клетку и начинают перезарядку. Нужны ссылки на шаблоны с компонентами UnitHealth и Stapler для стационарных юнитов.</remarks>
    public void TryPlace(int x,int y)
    {
        if (!CanPlace(x,y)) return;
        highlight.SetActive(false);
        int i = selected;
        var obj = i==3 ? hero : Instantiate(shooterPrefab);
        obj.transform.position = grid.GetCellCenter(x,y) + Vector3.up*.24f;
        obj.name = unitNames[i];
        obj.GetComponent<UnitHealth>().Setup(hp[i],y);
        if (i==3) EnterControl();
        else
        {
            desk.Model(obj,i);
            obj.GetComponent<Stapler>().enabled = i==1;
            if (i==0) obj.AddComponent<Coffee>().match = this;
            cells[x,y] = obj;
        }
        obj.SetActive(true);
        motivation -= price[i];
        if (i != 3) ready[i] = Time.time + cooldown[i];
        selected = -1;
    }
    void EnterControl()
    {
        controlling = true;
        view.orthographic = false;
        view.fieldOfView = 54;
        cameraFollow.distance = 3;
        cameraFollow.transform.rotation = Quaternion.Euler(15,90,0);
        cameraFollow.FollowTarget(hero.transform);
        CursorMode();
    }
    /// <summary>Отключает героя и возвращает обзор поля.</summary>
    /// <remarks>Сбрасывает выбор и цель камеры. Только при активном управлении назначает время готовности Перекура. Вызов вне ручного режима тоже снимает выбор.</remarks>
    public void ExitControl()
    {
        if (controlling) ready[3] = Time.time + cooldown[3];
        hero.SetActive(false);
        controlling = false;
        selected = -1;
        cameraFollow.FollowTarget(null);
        CursorMode();
        FrameGrid();
    }
    void FrameGrid()
    {
        view.orthographic = false;
        view.fieldOfView = 36;
        var rotation = Quaternion.Euler(overviewPitch, 0f, 0f);
        var inverse = Quaternion.Inverse(rotation);
        float slope = Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * .5f);
        float horizontal = slope * view.aspect * .91f;
        // Верхняя треть экрана занята панелью. По бокам оставляем место для ПК и входа врагов.
        float distance = 0, bottom = float.NegativeInfinity, top = float.NegativeInfinity;
        for (int i=0;i<8;i++)
        {
            var p = inverse * new Vector3(
                ((i&1)==0 ? -.5f : .5f) * (grid.columns * grid.cellSize + 2.9f),
                (i&2)==0 ? 0 : 1.25f,
                ((i&4)==0 ? -.5f : .5f) * grid.rows * grid.cellSize);
            distance = Mathf.Max(distance, Mathf.Abs(p.x)/horizontal - p.z);
            bottom = Mathf.Max(bottom, -p.y - .90f*slope*p.z);
            top = Mathf.Max(top, p.y - .34f*slope*p.z);
        }
        distance = Mathf.Max(distance,(bottom+top)/(1.24f*slope));
        float offset = (top-bottom+.56f*slope*distance)*.5f;
        var position = grid.transform.position + rotation * new Vector3(0,offset,-distance);
        cameraFollow.transform.SetPositionAndRotation(position,rotation);
    }
    void CursorMode()
    {
        bool locked = controlling && !paused;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
