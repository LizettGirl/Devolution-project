using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Objects")]
    public GridPlane grid;
    public GameObject hero;
    public CameraFollow cameraFollow;
    public GameObject enemy;

    [Header("Shooter")]
    public GameObject shooterPrefab;
    public float shooterSpawnHeight = 0.5f;

    [Header("Enemy Spawn")]
    public float enemySpawnHeight = 1f;

    [Header("Hero Respawn")]
    public float respawnCooldown = 5f;

    [Header("Camera Overview")]
    public Vector3 overviewPosition = new Vector3(0f, 12f, -12f);
    public Vector3 overviewRotation = new Vector3(20f, 0f, 0f);

    [Header("Hero Placement")]
    public float spawnHeight = 0.5f;

    private bool heroPlacementMode = false;
    private bool shooterPlacementMode = false;

    private bool heroPlaced = false;
    private bool waitingForRespawn = false;
    private bool canRespawn = false;

    private float respawnReadyTime;

    private List<GameObject> placedShooters =
        new List<GameObject>();

    void Awake()
    {
        SpawnEnemy();
    }

    void Start()
    {
        if (hero != null)
            hero.SetActive(false);

        cameraFollow.FollowTarget(null);

        cameraFollow.transform.SetPositionAndRotation(
            overviewPosition,
            Quaternion.Euler(overviewRotation)
        );

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void SpawnEnemy()
    {
        if (grid == null || enemy == null)
        {
            Debug.LogError(
                "GameManager: назначь Grid и Enemy в Inspector!"
            );
            return;
        }

        int randomRow = Random.Range(0, grid.rows);

        Vector3 spawnPosition = grid.GetCellCenter(
            grid.columns - 1,
            randomRow
        );

        spawnPosition.y += enemySpawnHeight;

        enemy.transform.position = spawnPosition;
        enemy.SetActive(true);
    }

    void Update()
    {
        // Проверяем смерть героя
        if (heroPlaced && hero != null && !hero.activeSelf)
        {
            heroPlaced = false;
            heroPlacementMode = false;
            waitingForRespawn = true;

            respawnReadyTime = Time.time + respawnCooldown;

            ReturnCameraToOverview();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log(
                "Герой погиб! Повторный спавн через "
                + respawnCooldown + " секунд."
            );
        }

        // Проверяем окончание перезарядки героя
        if (waitingForRespawn &&
            Time.time >= respawnReadyTime)
        {
            waitingForRespawn = false;
            canRespawn = true;

            Debug.Log(
                "Герой снова доступен! Нажми 1."
            );
        }

        // Клавиша 2 доступна независимо от состояния героя
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            shooterPlacementMode = true;
            heroPlacementMode = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log("Выбери клетку для стрелка!");
        }

        // Размещение стрелка
        if (shooterPlacementMode &&
            Input.GetMouseButtonDown(0))
        {
            PlaceShooter();
            return;
        }

        // Если герой жив, обрабатываем его управление
        if (heroPlaced)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Debug.Log("Герой добровольно покинул поле.");
                hero.SetActive(false);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            // Обычный клик блокирует курсор,
            // только если мы не выбираем клетку
            if (!heroPlacementMode &&
                Input.GetMouseButtonDown(0))
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            // Пока герой жив, клавиша 1 не нужна.
            return;
        }

        // Выбор клетки для героя
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (!waitingForRespawn)
            {
                heroPlacementMode = true;
                shooterPlacementMode = false;

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                Debug.Log("Выбери клетку для героя!");
            }
            else
            {
                Debug.Log("Герой пока восстанавливается!");
            }
        }

        if (heroPlacementMode &&
            Input.GetMouseButtonDown(0))
        {
            PlaceHero();
        }
    }

    bool TryGetClickedCell(
        out int column,
        out int row
    )
    {
        column = -1;
        row = -1;

        if (Camera.main == null || grid == null)
            return false;

        Ray ray = Camera.main.ScreenPointToRay(
            Input.mousePosition
        );

        RaycastHit[] hits = Physics.RaycastAll(ray);

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.gameObject == grid.gameObject)
            {
                return grid.TryGetCell(
                    hit.point,
                    out column,
                    out row
                );
            }
        }

        Debug.Log("Клик не попал в сетку.");
        return false;
    }

    bool IsCellOccupied(int column, int row)
    {
        // Проверяем героя
        if (heroPlaced && hero != null && hero.activeSelf)
        {
            if (grid.TryGetCell(
                hero.transform.position,
                out int heroColumn,
                out int heroRow))
            {
                if (heroColumn == column && heroRow == row)
                    return true;
            }
        }

        // Проверяем уже установленных стрелков
        for (int i = placedShooters.Count - 1; i >= 0; i--)
        {
            GameObject shooter = placedShooters[i];

            if (shooter == null)
            {
                placedShooters.RemoveAt(i);
                continue;
            }

            if (grid.TryGetCell(
                shooter.transform.position,
                out int shooterColumn,
                out int shooterRow))
            {
                if (shooterColumn == column &&
                    shooterRow == row)
                    return true;
            }
        }

        return false;
    }

    void PlaceHero()
    {
        if (hero == null || cameraFollow == null)
            return;

        if (!TryGetClickedCell(out int column, out int row))
            return;

        if (IsCellOccupied(column, row))
        {
            Debug.Log("Эта клетка уже занята!");
            return;
        }

        Vector3 spawnPosition =
            grid.GetCellCenter(column, row)
            + Vector3.up * spawnHeight;

        hero.SetActive(false);
        hero.transform.SetParent(null);
        hero.transform.position = spawnPosition;

        Rigidbody heroRb = hero.GetComponent<Rigidbody>();

        if (heroRb != null)
        {
            heroRb.position = spawnPosition;
            heroRb.linearVelocity = Vector3.zero;
            heroRb.angularVelocity = Vector3.zero;
        }

        hero.SetActive(true);
        Physics.SyncTransforms();

        heroPlaced = true;
        canRespawn = false;
        heroPlacementMode = false;

        cameraFollow.FollowTarget(hero.transform);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log(
            $"Герой установлен в клетку [{column}, {row}]."
        );

        StartCoroutine(CheckHeroPosition());
    }

    void PlaceShooter()
    {
        if (shooterPrefab == null || grid == null)
        {
            Debug.LogError(
                "GameManager: назначь Shooter Prefab и Grid!"
            );
            return;
        }

        if (!TryGetClickedCell(out int column, out int row))
            return;

        if (IsCellOccupied(column, row))
        {
            Debug.Log("Эта клетка уже занята!");
            return;
        }

        Vector3 spawnPosition =
            grid.GetCellCenter(column, row)
            + Vector3.up * shooterSpawnHeight;

        GameObject newShooter = Instantiate(
            shooterPrefab,
            spawnPosition,
            Quaternion.identity
        );

        placedShooters.Add(newShooter);

        PeaShooter shooterScript =
            newShooter.GetComponent<PeaShooter>();

        if (shooterScript != null)
            shooterScript.grid = grid;

        shooterPlacementMode = false;

        // Если герой жив, возвращаем управление камерой
        if (heroPlaced)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        Debug.Log(
            $"Стрелок установлен в клетку [{column}, {row}]."
        );
    }

    void ReturnCameraToOverview()
    {
        cameraFollow.FollowTarget(null);

        cameraFollow.transform.SetPositionAndRotation(
            overviewPosition,
            Quaternion.Euler(overviewRotation)
        );
    }

    IEnumerator CheckHeroPosition()
    {
        yield return new WaitForSeconds(0.5f);

        if (hero != null)
        {
            Debug.Log(
                "Позиция героя через 0.5 секунды: "
                + hero.transform.position
            );
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = 28;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        GUIStyle shadow = new GUIStyle(style);
        shadow.normal.textColor = Color.black;

        float boxWidth = 500f;
        float boxHeight = 60f;

        Rect rect = new Rect(
            (Screen.width - boxWidth) / 2f,
            30f,
            boxWidth,
            boxHeight
        );

        string message = null;

        if (shooterPlacementMode)
        {
            message = "Выбери клетку для стрелка";
        }
        else if (heroPlacementMode)
        {
            message = "Выбери клетку для героя";
        }
        else if (waitingForRespawn)
        {
            int secondsLeft = Mathf.CeilToInt(
                respawnReadyTime - Time.time
            );

            message = "Возрождение через: "
                + Mathf.Max(0, secondsLeft);
        }
        else if (canRespawn && !heroPlaced)
        {
            style.normal.textColor = Color.green;
            message = "Герой готов! Нажми 1";
        }

        if (message != null)
        {
            GUI.Label(
                new Rect(
                    rect.x + 2,
                    rect.y + 2,
                    rect.width,
                    rect.height
                ),
                message,
                shadow
            );

            GUI.Label(rect, message, style);
        }
    }
}