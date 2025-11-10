using UnityEngine;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            Vector3 newPosition = rb.position + (transform.forward * moveSpeed * Time.fixedDeltaTime);

            // Tell the physics engine to move the object to the new position
            rb.MovePosition(newPosition);
        }
    }
}
