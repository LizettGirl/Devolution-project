using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Camera")]
    public float mouseSensitivity = 3f;
    public float distance = 5f;
    public float height = 1.5f;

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
}