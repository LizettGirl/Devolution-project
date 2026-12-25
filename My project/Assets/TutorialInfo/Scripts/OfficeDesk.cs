using UnityEngine;

// Вся геометрия находится внутри дочернего объекта «Модель».
internal sealed class OfficeDesk
{
    readonly GameObject[] models;
    readonly Material surface;
    public readonly Material green;
    public readonly Material red;

    public OfficeDesk(GridPlane grid, GameObject[] prefabs)
    {
        models = prefabs;
        Renderer plane = grid.GetComponent<Renderer>();
        surface = new Material(plane.sharedMaterial) { mainTexture = null, color = new Color(.62f, .64f, .67f) };
        plane.sharedMaterial = surface;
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
        if (models == null || type < 0 || type >= models.Length || !models[type])
        {
            Debug.LogError($"Для объекта «{obj.name}» не назначена модель. Проверьте GameManager → Models [{type}] в Inspector.", obj);
            return;
        }

        obj.transform.localScale = Vector3.one;
        if (obj.TryGetComponent(out Renderer old)) old.enabled = false;

        Transform body = new GameObject("Модель").transform;
        body.SetParent(obj.transform, false);
        // Опускаем модель до поверхности поля. Компьютер уже стоит на поле.
        if (type < 4) body.localPosition = Vector3.down * .24f;
        else if (type < 7) body.localPosition = Vector3.down * .29f;

        Object.Instantiate(models[type], body, false);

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

    public void Dispose()
    {
        Object.Destroy(green);
        Object.Destroy(red);
        Object.Destroy(surface);
    }
}
