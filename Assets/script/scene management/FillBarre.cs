using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class FillBarre : MonoBehaviour
{

    [SerializeField] private float completionDuration;
    public Image remplissage;
    private float CoinValue = 1f / 9f; // car 9 etoiles a avoir
    static public float completionTarget = 0f;
    static public float completion = 0f;
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void RemiseAZero()
{
    completionTarget = 0f;
    completion = 0f;
}
     public void AddedCoin() {
        Debug.Log("AddedCoin appelé");
        StartCoroutine(Fondueadded());}
     public IEnumerator Fondueadded()
    {   
        
         
          
        
           

       
        
       
        completionTarget += CoinValue;
            
            while (completion < completionTarget) {
                completion += Time.deltaTime / completionDuration;
                remplissage.fillAmount = completion;
                yield return null;
            }
            completion = completionTarget;
            remplissage.fillAmount = completion;
            if (completion == 1)
        {
            SceneManager.LoadScene("victory");
        }
               
         }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        completion = completionTarget;
        remplissage.fillAmount = completion;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
