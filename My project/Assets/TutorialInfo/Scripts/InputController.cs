using UnityEngine;

public class InputController : MonoBehaviour
{
    private GameManager game;
    private UnitPlacement placement;
    private Collider gridCollider;
    private Renderer tile;
    internal GameObject highlight { get; private set; }

    internal void Setup(GameManager match, UnitPlacement units)
    {
        game = match;
        placement = units;
        gridCollider = game.grid.GetComponent<Collider>();
        highlight = GameObject.CreatePrimitive(PrimitiveType.Cube);
        highlight.name = "Подсветка клетки";
        highlight.GetComponent<Collider>().enabled = false;
        highlight.transform.localScale = new Vector3(.94f, .02f, .94f);
        tile = highlight.GetComponent<Renderer>();
        tile.sharedMaterial = game.desk.green;
        highlight.SetActive(false);
    }

    // Вызывается один раз из GameManager.LateUpdate до обновления интерфейса.
    internal void HandleInput(DeploymentHud hud)
    {
        highlight.SetActive(false);
        bool click = Input.GetMouseButtonDown(0);
        bool escape = Input.GetKeyDown(KeyCode.Escape);
        if (game.inMenu || game.ended || game.paused)
        {
            hud.MenuInput(game, click, escape);
            return;
        }
        if (game.controlling && !game.hero.activeSelf)
        {
            game.ExitControl();
            return;
        }
        if (escape)
        {
            game.TogglePause();
            return;
        }
        if (game.controlling)
        {
            if (Input.GetKeyDown(KeyCode.R)) game.ExitControl();
            else if (click) CursorMode();
            return;
        }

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
                game.SelectCard(i);
                return;
            }
        }

        // Щелчок по интерфейсу не должен одновременно ставить юнита на поле.
        if (hud.Hit(out int card))
        {
            if (click && card >= 0) game.SelectCard(card);
            return;
        }
        if (placement.selected >= 0) HandleGridInput(click);
    }

    private void HandleGridInput(bool click)
    {
        Ray ray = game.cameraFollow.View.ScreenPointToRay(Input.mousePosition);
        if (!gridCollider.Raycast(ray, out RaycastHit hit, 100)) return;
        if (!game.grid.TryGetCell(hit.point, out int x, out int y)) return;

        highlight.transform.position = game.grid.GetCellCenter(x, y) + Vector3.up * .016f;
        tile.sharedMaterial = placement.CanPlace(x, y) ? game.desk.green : game.desk.red;
        highlight.SetActive(true);
        if (click) game.TryPlace(x, y);
    }

    internal void CursorMode()
    {
        bool locked = game.controlling && !game.paused;
        if (locked) Cursor.lockState = CursorLockMode.Locked;
        else Cursor.lockState = CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
