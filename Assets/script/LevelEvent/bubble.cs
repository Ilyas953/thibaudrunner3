using UnityEngine;

public class Boule : MonoBehaviour
{

    private FillBarre barre;
    private void OnTriggerEnter2D(Collider2D other)
    {

        Debug.Log("Touché : " + other.name + " / tag : " + other.tag);
        if (other.CompareTag("Player"))
        {
             if (barre != null) barre.AddedCoin();
            Destroy(gameObject); // la boule disparaît
        }
    }

    void Start()
    {

        barre = FindObjectOfType<FillBarre>();
        Debug.Log("Barre trouvée : " + (barre != null));
    }
} 