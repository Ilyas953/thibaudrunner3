using UnityEngine;
using System.Collections;
using UnityEngine.UI;



public class DownloadBarre : MonoBehaviour
{
    [SerializeField] public scenemanager scenemanager;
    
    private float duration = 1.5f;
    private RectTransform barreposition;
    public float targetpositionx = -675;
    public float targetpositiony = 437;
    private float actualx;
    private float actualy;
    private bool started = false;

    public IEnumerator Fonduemovement()
    {
       Vector2 depart = barreposition.anchoredPosition;
        Vector2 arrivee = new Vector2(targetpositionx, targetpositiony);
          float t = 0f;                                                        // 0 = départ, 1 = arrivée

        while (t < 1f)
        {
            t += Time.deltaTime / duration;                                  // avance d'un peu (en %)
            barreposition.anchoredPosition = Vector2.Lerp(depart, arrivee, t); // place la barre au bon %
            yield return null;                                               // attend la frame suivante
        }

        barreposition.anchoredPosition = arrivee; 
    
    }
    public void downloadbarremoving() {
        StartCoroutine(Fonduemovement());
    }

    void Start()

    {
        barreposition = GetComponent<RectTransform>();
        actualx = barreposition.anchoredPosition.x;
        actualy = barreposition.anchoredPosition.y;
        if (scenemanager.introFaite)
        {
            barreposition.anchoredPosition = new Vector2(targetpositionx, targetpositiony);
        }

            
        
    }

    // Update is called once per frame
    void Update()
    {
        if (scenemanager.appearance && !started)
        {
           downloadbarremoving();
           started = true;
        }
    }
}
