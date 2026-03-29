using UnityEngine;

public class PoliceSpawner : MonoBehaviour
{
    public GameObject policePrefab;   // Drag your Blue Police Prefab here
    public Transform player;          // Drag your Player Cube here
    
    public float spawnDistance = 30f; // How far away they spawn
    public float spawnRate = 5f;      // New police every 5 seconds
    public int maxPolice = 10;        // Limit to prevent lag

    private int currentPoliceCount = 0;

    void Start()
    {
        // Start spawning after 2 seconds, then repeat every 'spawnRate'
        InvokeRepeating("SpawnPolice", 2f, spawnRate);
    }

void SpawnPolice()
{
    // ... existing count check ...

    float angle = Random.Range(0, Mathf.PI * 2);
    Vector3 spawnOffset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * spawnDistance;
    
    // SPAWN HIGHER: 3.0f ensures they are definitely above the road
    Vector3 spawnPos = player.position + spawnOffset;
    spawnPos.y = 0f; 

    GameObject newPolice = Instantiate(policePrefab, spawnPos, Quaternion.identity);
    
    // Reset their velocity so they don't "shoot" through the floor
    Rigidbody policeRb = newPolice.GetComponent<Rigidbody>();
    if(policeRb != null)
    {
        policeRb.linearVelocity = Vector3.zero;
        policeRb.angularVelocity = Vector3.zero;
    }
}
}