using UnityEngine;

// Вся геометрия находится внутри дочернего объекта «Модель».
internal sealed class OfficeDesk
{
    readonly GameObject[] models;
    readonly Material surface;
    readonly Material ink;
    readonly Material paper;
    readonly Material gold;
    readonly Material mint;
    public readonly Material green;
    public readonly Material red;

    public OfficeDesk(GridPlane grid, GameObject[] prefabs)
    {
        models = prefabs;
        Renderer plane = grid.GetComponent<Renderer>();
        surface = new Material(plane.sharedMaterial) { mainTexture = null, color = new Color(.62f, .64f, .67f) };
        plane.sharedMaterial = surface;
        ink = Paint(.08f, .16f, .22f);
        paper = Paint(1, .96f, .85f);
        gold = Paint(1, .62f, .15f);
        mint = Paint(.15f, .78f, .72f);
        green = Paint(.18f, .92f, .33f);
        red = Paint(1, .16f, .14f);
        GameObject pc = new GameObject("Компьютер");
        pc.transform.position = grid.transform.position + Vector3.left * (grid.columns * .5f + .78f);
        Model(pc, 7);
    }

    Material Paint(float r, float g, float b)
    {
        return new Material(surface) { color = new Color(r, g, b) };
    }

    public void Model(GameObject obj, int type)
    {
        obj.transform.localScale = Vector3.one;
        if (obj.TryGetComponent(out Renderer old))
        {
            old.enabled = false;
        }
        Transform body = new GameObject("Модель").transform;
        body.SetParent(obj.transform, false);
        // Начало координат модели на уровне пола.
        float height;
        if (type == 7)
        {
            height = 0; // Компьютер стоит на поверхности поля.
        }
        else if (type < 4)
        {
            height = .24f; // Союзник
        }
        else
        {
            height = .29f; // Противник
        }
        body.localPosition = Vector3.down * height;
        if (type < models.Length && models[type])
        {
            Object.Instantiate(models[type], body, false);
        }
        else
        {
            Draw(body, type);
        }
        foreach (Collider col in body.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }
        if (obj.TryGetComponent(out HitFeedback hit))
        {
            hit.visual = body;
            hit.renderers = body.GetComponentsInChildren<Renderer>();
        }
    }

    private void Draw(Transform body, int type)
    {
        switch (type)
        {
            case 0: // Кофе
                Part(body, paper, 0, .26f, 0, .48f, .26f, .48f, PrimitiveType.Cylinder);
                Part(body, ink, 0, .52f, 0, .4f, .01f, .4f, PrimitiveType.Cylinder);
                Part(body, gold, .27f, .27f, 0, .2f, .25f, .1f);
                break;
            case 1: // Степлер
                Part(body, ink, 0, .08f, 0, .74f, .16f, .34f);
                Part(body, ink, -.26f, .22f, 0, .18f, .22f, .3f);
                Part(body, mint, 0, .36f, 0, .74f, .2f, .36f);
                break;
            case 2: // Обед
                Part(body, gold, 0, .24f, 0, .76f, .48f, .62f);
                Part(body, green, 0, .22f, 0, .83f, .1f, .68f);
                Part(body, red, 0, .31f, 0, .79f, .09f, .64f);
                break;
            case 3: // Перекур
                Part(body, paper, 0, .32f, 0, .38f, .64f, .5f);
                Part(body, red, 0, .55f, 0, .4f, .2f, .52f);
                Part(body, paper, .38f, .35f, -.27f, .7f, .08f, .08f);
                Part(body, gold, .13f, .35f, -.27f, .22f, .09f, .09f);
                break;
            case 4: // Отчёт
                Part(body, paper, 0, .36f, 0, .5f, .72f, .18f);
                for (int i = 0; i < 3; i++) Part(body, ink, 0, .55f - i * .12f, -.1f, .34f, .04f, .04f);
                break;
            case 5: // Долги
                for (int i = 0; i < 4; i++) Part(body, i % 2 == 0 ? gold : ink, 0, .1f + i * .2f, 0, .62f, .1f, .62f, PrimitiveType.Cylinder);
                break;
            case 6: // Дедлайн
                Part(body, red, 0, .33f, 0, .65f, .65f, .5f, PrimitiveType.Sphere);
                Part(body, paper, 0, .42f, -.25f, .06f, .23f, .06f);
                Part(body, paper, .08f, .33f, -.25f, .18f, .06f, .06f);
                break;
            case 7: // Монитор
                Part(body, ink, 0, .06f, 0, .85f, .12f, .52f);
                Part(body, ink, 0, .26f, 0, .14f, .5f, .15f);
                Part(body, ink, 0, .8f, 0, 1.22f, .88f, .18f);
                Part(body, mint, 0, .8f, -.1f, 1.06f, .72f, .04f);
                break;
        }
    }

    private void Part(Transform parent, Material color, float x, float y, float z,
              float width, float height, float depth, PrimitiveType shape = PrimitiveType.Cube)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = new Vector3(x, y, z);
        part.transform.localScale = new Vector3(width, height, depth);
        part.GetComponent<Renderer>().sharedMaterial = color;
    }

    public void Dispose()
    {
        foreach (Material mat in new Material[] { surface, ink, paper, gold, mint, green, red })
        {
            Object.Destroy(mat);
        }
    }
}
