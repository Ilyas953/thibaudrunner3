using UnityEngine;
using UnityEngine.InputSystem;




public class movements : MonoBehaviour
{

    
    public Rigidbody2D rb;
    private Keyboard kb;
    private float x;
    private float y;
    public Vector2 LastDirection;
    public bool isGrounded;
    [SerializeField] public float Speed = 0f;
    public float SpeedValue = 5f;
    public LayerMask sol;
    public Transform pieds;
    public float JumpStrength;
    
    

    void isgroundedcheck()
    {
        isGrounded = Physics2D.OverlapCircle(pieds.position, 0.1f, sol);
    }


    void InputMove()
    {
        
       kb = Keyboard.current;

    // pas de clavier → pas de mouvement, et on sort
    if (kb == null)
    {
        x = 0f;
        y = 0f;
        return;
    }

    

    // position physique QWERTY : a = ton Q, w = ton Z
    bool droite = kb.dKey.isPressed;
    bool gauche = kb.aKey.isPressed;
    bool haut   = kb.wKey.isPressed;
   

    // une seule ligne par axe → résultat -1, 0 ou 1
    x = (droite ? SpeedValue : 0f) - (gauche ? SpeedValue : 0f);
    y = haut && isGrounded ? JumpStrength : rb.linearVelocity.y;
        
    }

    void Move()
    {
        rb.linearVelocity = new Vector2(x, y);
        LastDirection = new Vector2(x, y).normalized;
       
    }



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        string nom = Sortie.arriveParLaFin ? "spawnfin" : "spawndebut";
    GameObject spawn = GameObject.Find(nom);
Debug.Log("Spawn cherché : " + nom + " | trouvé : " + (spawn != null));
if (spawn != null)
{
    rb.position = spawn.transform.position;
    transform.position = spawn.transform.position;
}
    }

    // Update is called once per frame
    void Update() 
    {
        isgroundedcheck();
        InputMove();
        Move();
    }
}
