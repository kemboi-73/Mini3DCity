using UnityEngine;

public class MissionMarker : MonoBehaviour
{
    public static int score = 0;

    public float respawnRange = 40f;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        score += 100;
        Debug.Log("Delivery complete! Score: " + score);

        // Move the marker to a new random spot on the road
        float x = Random.Range(-3f, 3f);
        float z = Random.Range(-respawnRange, respawnRange);
        transform.position = new Vector3(x, transform.position.y, z);
    }
}