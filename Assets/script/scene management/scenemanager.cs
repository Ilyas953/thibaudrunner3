using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;



public class scenemanager : MonoBehaviour
{
    public static float downloadtouch = 0f;
    public static bool introFaite = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void RemiseAZero2()
{
    introFaite = false;
}
    public GameObject level;
    public bool appearance = false;



    public void DownLoadHit()
    {
        if (downloadtouch < 3 && !introFaite)
        {
            downloadtouch++;
           
        }
        if (downloadtouch == 3)
        {
            LevelAppearance(true);
            introFaite = true;
            downloadtouch++;
        }
    }


    public void LevelAppearance(bool appear) {
        if (level == null )
        {
           return;
        }
        StartCoroutine(Fondue(appear));}
     public IEnumerator Fondue(bool appear)
    {   
        if (level == null)
        {
            yield break;
        }
         float duration = 1.5f;
         
          SpriteRenderer[] sprites;
         if (level == null) {
            yield break;
         }
        sprites = level.GetComponentsInChildren<SpriteRenderer>();
         foreach (SpriteRenderer sprite in sprites)
         {
             Color color = sprite.color;
             color.a = 1f;
             sprite.color = color;
         }

       
        
         if (appear) {

            float alpha = 0f;
            appearance = true;
            while (alpha < 1f) {
                alpha += Time.deltaTime / duration;
                changeralpha(alpha);
                yield return null;
            }
            
               
         }


        
         if (!appear && !introFaite) {
             foreach(SpriteRenderer sprite in sprites)
         {
             Color color = sprite.color;
             color.a = 0f;
             sprite.color = color;
         }
         }
        
        void changeralpha(float a) {
            foreach(SpriteRenderer sprite in sprites)
         {
             Color color = sprite.color;
             color.a = a;
             sprite.color = color;
         }
        }
            
        
      
    } 
        
        
      
    

    void Start()
    {
        LevelAppearance(false);
        downloadtouch = 0f;
        if (introFaite)
        {
            
        }
    }

    public void LaunchGame()
    {
        SceneManager.LoadScene("map 1");
        print("Game launched");
        
    }

   



    // Update is called once per frame
    void Update()
    {
        
    }
}
