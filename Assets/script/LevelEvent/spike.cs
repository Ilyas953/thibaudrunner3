
using UnityEngine;

public class spike : MonoBehaviour
{
    // Position de depart du joueur
    private Vector3 spawnPosition;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            spawnPosition = player.transform.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Teleportation au point de depart
            collision.transform.position = spawnPosition;

            // Annulation de la vitesse
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}

