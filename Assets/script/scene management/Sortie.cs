using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;



public class Sortie : MonoBehaviour

{
     public bool isNext;
    private int ActualMap;
    public static bool arriveParLaFin = false;
    
    private void OnTriggerEnter2D(Collider2D other)
    {

       
        if (other.CompareTag("Player") && isNext)
        {
            arriveParLaFin = false;
            SceneManager.LoadScene(ActualMap + 1);
            
        }
         if (other.CompareTag("Player") && !isNext)
        {
            SceneManager.LoadScene(ActualMap - 1);
            arriveParLaFin = true;
        }
    }
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void RemiseAZero()
{
    arriveParLaFin = false;
}


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActualMap = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
