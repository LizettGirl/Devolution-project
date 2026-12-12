using UnityEngine;

public class cube_run : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody rb;
    private float laneZ;
    private float moveX;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        laneZ = transform.position.z;
        moveX = 0f;
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        Vector3 nextPosition = rb.position;

        nextPosition.x += moveX * speed * Time.fixedDeltaTime;
        nextPosition.z = laneZ;

        rb.MovePosition(nextPosition);
    }
}