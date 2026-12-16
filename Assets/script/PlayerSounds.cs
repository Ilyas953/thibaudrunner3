using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerSounds : MonoBehaviour
{
    public AudioClip jumpSound;
    public AudioClip pickupSound;
    public string pickupTag = "Pickup";

    private AudioSource source;
    private Rigidbody2D rb;
    private float lastVelocityY;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float vy = rb.linearVelocity.y;

        // Saut détecté : la vitesse verticale passe de ~0 à vers le haut
        if (lastVelocityY <= 0.1f && vy > 3f)
        {
            source.PlayOneShot(jumpSound);
        }

        lastVelocityY = vy;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(pickupTag))
        {
            source.PlayOneShot(pickupSound);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(pickupTag))
        {
            source.PlayOneShot(pickupSound);
        }
    }
}