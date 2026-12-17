using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Recommencer : MonoBehaviour
{
    public string premiereScene = "map 1";
  

    void Update()
    {
        // Touche R pour recommencer
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RecommencerJeu();
        }
    }

    public void RecommencerJeu()
    {
        // Pièces : toutes réapparaissent
        Boule.ramassees.Clear();

        // Barre : à 0
        FillBarre.completion = 0f;
        FillBarre.completionTarget = 0f;
        scenemanager.downloadtouch = 0f;

        // Spawn : au début de la map
        Sortie.arriveParLaFin = false;

        // Intro : à revoir ou pas
       

        SceneManager.LoadScene(premiereScene);
    }
}