using UnityEngine;

public class EndlessFloor : MonoBehaviour
{
    public Transform[] floorTiles; 
    public float tileSize = 100f;  

    void Update()
    {
        foreach (Transform tile in floorTiles)
        {
            // Calculate how many tiles away the player is
            float diffX = transform.position.x - tile.position.x;
            float diffZ = transform.position.z - tile.position.z;

            // If car is past the halfway point of the tile, move the tile ahead
            if (Mathf.Abs(diffX) > tileSize)
            {
                float directionX = Mathf.Sign(diffX);
                tile.position += new Vector3(directionX * tileSize * 2, 0, 0);
            }

            if (Mathf.Abs(diffZ) > tileSize)
            {
                float directionZ = Mathf.Sign(diffZ);
                tile.position += new Vector3(0, 0, directionZ * tileSize * 2);
            }
        }
    }
}