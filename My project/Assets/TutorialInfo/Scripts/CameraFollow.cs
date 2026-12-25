using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Camera")]
    public float mouseSensitivity = 3f;
    public float distance = 5f;
    public float height = 1.5f;

    private GridPlane grid;
    private Camera view;
    internal Camera View { get { return view; } }

    private float mouseX;
    private float mouseY = 15f;

    void Update()
    {
        // В режиме обзора target пустой — мышь не вращает камеру
        if (target == null || Time.timeScale == 0)
            return;

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        mouseX += Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        mouseY = Mathf.Clamp(mouseY, -10f, 60f);
    }

    void LateUpdate()
    {
        if (target == null || Time.timeScale == 0)
            return;

        Quaternion rotation =
            Quaternion.Euler(mouseY, mouseX, 0f);

        Vector3 pivotPosition =
            target.position + Vector3.up * height;

        Vector3 cameraPosition =
            pivotPosition
            - rotation * Vector3.forward * distance;

        transform.SetPositionAndRotation(
            cameraPosition,
            rotation
        );
    }

    public void FollowTarget(Transform newTarget)
    {
        target = newTarget;

        if (target != null)
        {
            mouseX = transform.eulerAngles.y;
            mouseY = 15f;
        }
    }

    internal void PrepareCamera(GridPlane field)
    {
        grid = field;
        view = Camera.main;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color(.24f, .27f, .32f);
        view.transform.localPosition = Vector3.zero;
        view.transform.localRotation = Quaternion.identity;
    }

    internal void ShowHero(Transform hero)
    {
        view.orthographic = false;
        view.fieldOfView = 54;
        distance = 3;
        transform.rotation = Quaternion.Euler(15, 90, 0);
        FollowTarget(hero);
    }

    // Камера обзора
    internal void FrameGrid(float overviewPitch)
    {
        view.orthographic = false;
        view.fieldOfView = 36;
        Quaternion rotation = Quaternion.Euler(overviewPitch, 0f, 0f);
        Vector3 position = GetOverviewPosition(rotation);
        transform.SetPositionAndRotation(position, rotation);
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
        if (number % 2 == 1) corner.x = halfWidth;
        if (number % 4 >= 2) corner.y = 1.25f;
        if (number >= 4) corner.z = halfDepth;
        return corner;
    }

}
