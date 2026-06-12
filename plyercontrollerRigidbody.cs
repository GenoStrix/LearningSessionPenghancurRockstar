using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleMoveRB : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody rb;

    void Start() {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void FixedUpdate() { 
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        
        Vector3 newVelocity = new Vector3(moveX * speed, 0, moveZ * speed);
        
        rb.velocity = newVelocity;
    }
}