using UnityEngine;

public class Boule : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject); // la boule disparaît
        }
    }
}
