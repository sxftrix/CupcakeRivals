using UnityEngine;

public class Cupcake : MonoBehaviour
{
    public int pointValue = 1;
    public GameObject pickupVFXPrefab;

    void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if (player == null)
        {
            return;
        }

        if (GameManager.instance == null)
        {
            Debug.LogWarning("Cupcake: No GameManager found in scene! Cannot add score.");
            return;
        }

        // Spawn the VFX burst
        if (pickupVFXPrefab != null)
        {
            GameObject spawnedVFX = Instantiate(pickupVFXPrefab, transform.position, Quaternion.identity);

            // safely deletes the particle object from the game after 2 seconds
            Destroy(spawnedVFX, 2.0f);
        }

        // game logic and clean up cupcake
        GameManager.instance.AddScore(player.isPlayerOne, pointValue);
        Destroy(gameObject);
    }
}