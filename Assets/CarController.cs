using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float acceleration = 40f;      
    public float maxSpeed = 25f;          // The hard limit for your car's speed
    public float steering = 140f;         
    
    [Header("Drift Settings")]
    public float normalDrift = 0.96f;     
    public float handbrakeDrift = 0.7f;   
    
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Helps the car slow down naturally and stay grounded
        rb.linearDamping = 1.5f; 
        rb.angularDamping = 1.0f;
    }

    void FixedUpdate()
    {
        float moveInput = Input.GetAxis("Vertical");
        float steerInput = Input.GetAxis("Horizontal");

        // 1. MAX SPEED CHECK
        // We calculate the magnitude (speed) of the velocity vector
        float currentSpeed = rb.linearVelocity.magnitude;

        if (moveInput != 0)
        {
            // Only apply force if we are below the max speed
            if (currentSpeed < maxSpeed)
            {
                rb.AddForce(transform.forward * moveInput * acceleration, ForceMode.Acceleration);
            }
        }

        // 2. STEERING (Arcade Style)
        float direction = (moveInput >= 0) ? 1f : -1f;
        float turn = steerInput * steering * direction * Time.fixedDeltaTime;
        transform.Rotate(0, turn, 0);

        ApplyDrift();
    }

    void ApplyDrift()
    {
        float currentDrift = Input.GetKey(KeyCode.Space) ? handbrakeDrift : normalDrift;

        Vector3 forwardVelocity = transform.forward * Vector3.Dot(rb.linearVelocity, transform.forward);
        Vector3 rightVelocity = transform.right * Vector3.Dot(rb.linearVelocity, transform.right);

        rb.linearVelocity = forwardVelocity + (rightVelocity * currentDrift);
    }
}