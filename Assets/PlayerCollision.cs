using UnityEngine;
using UnityEngine.SceneManagement; // This lets us restart the game

public class PlayerCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        // If the thing we hit has the tag "Obstacle"...
        if (collision.collider.CompareTag("Obstacle"))
        {
            Debug.Log("WASTED!");
            // Restart the game after 1 second
            Invoke("RestartGame", 1f);
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}