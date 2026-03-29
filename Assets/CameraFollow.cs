using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Targets")]
    public Transform target;        // Drag your Player Cube here
    public Rigidbody targetRb;     // Drag the Player Cube here as well

    [Header("Positioning")]
    public Vector3 offset = new Vector3(0, 15, -10); // Standard Pako angle
    public float smoothSpeed = 5f;

    [Header("Look Ahead (Lead)")]
    public float lookAheadFactor = 0.4f; 
    private Vector3 currentLookAhead;

    void LateUpdate() // LateUpdate prevents camera jitter
    {
        if (target == null) return;

        // 1. Calculate how much the camera should "lead" based on car speed
        Vector3 targetVelocity = Vector3.zero;
        if (targetRb != null)
        {
            // This line works for both old and new Unity versions
            targetVelocity = targetRb.linearVelocity;
        }

        Vector3 desiredLookAhead = targetVelocity * lookAheadFactor;

        // 2. Smooth the look-ahead so the camera doesn't "snap"
        currentLookAhead = Vector3.Lerp(currentLookAhead, desiredLookAhead, Time.deltaTime * 2f);

        // 3. Final Position calculation
        Vector3 desiredPosition = target.position + offset + currentLookAhead;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // 4. Always look at the car (with a tiny bit of lead)
        transform.LookAt(target.position + (currentLookAhead * 0.2f));
    }
}