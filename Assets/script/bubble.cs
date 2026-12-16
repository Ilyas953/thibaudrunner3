using UnityEngine;

public class Boule : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Touché : " + other.name + " / tag : " + other.tag);
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject); // la boule disparaît
        }
    }
} 