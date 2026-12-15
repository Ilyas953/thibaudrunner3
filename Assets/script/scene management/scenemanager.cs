using UnityEngine;
using UnityEngine.SceneManagement;

public class scenemanager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void LaunchGame()
    {
        SceneManager.LoadScene("Ilyascene");
        print("Game launched");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
