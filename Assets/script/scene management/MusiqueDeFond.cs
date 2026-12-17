using UnityEngine;

public class MusiqueDeFond : MonoBehaviour
{
    static MusiqueDeFond instance;

    void Awake()
    {
        // S'il y a déjà une musique qui joue (venue d'une autre scène), on supprime ce doublon
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // cet objet survit aux changements de scène
    }
}