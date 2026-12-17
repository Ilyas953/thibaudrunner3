using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class Boule : MonoBehaviour
{

     public static HashSet<string> ramassees = new HashSet<string>();

    // Identifiant unique de CETTE pièce
    private string id;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        ramassees.Clear();
    }


    private FillBarre barre;
    private void OnTriggerEnter2D(Collider2D other)
    {
        ramassees.Add(id);
        Debug.Log("Touché : " + other.name + " / tag : " + other.tag);
        if (other.CompareTag("Player"))
        {
             if (barre != null) barre.AddedCoin();
            Destroy(gameObject); // la boule disparaît
        }
    }

    void Start()
    {
         id = SceneManager.GetActiveScene().name + transform.position.ToString();

        // Déjà ramassée avant → on la supprime direct
        if (ramassees.Contains(id))
        {
            Destroy(gameObject);
            return;
        }
        barre = FindObjectOfType<FillBarre>();
        Debug.Log("Barre trouvée : " + (barre != null));
    }
} 