using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float speed = 12f;
    public float rotationSpeed = 5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        // 🔥 Ignore Y to prevent tilting
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        direction = direction.normalized;

        // 🚗 Move
        rb.MovePosition(transform.position + direction * speed * Time.fixedDeltaTime);

        // 🔄 Rotate smoothly
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction, Vector3.up);
            Quaternion newRotation = Quaternion.Slerp(rb.rotation, lookRotation, rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newRotation);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // 🔥 Check if it's another police (EnemyAI exists)
            if (collision.gameObject.GetComponent<EnemyAI>() != null)
            {
                // Police vs Police → Destroy
                Destroy(gameObject);
            }
            else
            {
                // Police hit tree/building → Game Over
                Debug.Log("GAME OVER - Police crashed");
                Debug.Log("GAME OVER triggered by police");
            }
        }
    }
}