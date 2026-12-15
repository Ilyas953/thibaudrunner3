using System.Collections;
using UnityEngine;

public class fall : MonoBehaviour
{
    [SerializeField] private Vector3 respawnPosition =
        new Vector3(-5.55f, -3.09f, 0f);

    private bool isRespawning;

    void Update()
    {
        if (!isRespawning && transform.position.y <= -10f)
        {
            isRespawning = true;
            StartCoroutine(RespawnAfterDelay());
        }
    }

    private IEnumerator RespawnAfterDelay()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {            
            rb.simulated = false;
            rb.linearVelocity = Vector2.zero;
        }

        yield return new WaitForSeconds(0f);

        transform.position = respawnPosition;

        if (rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
        }

        isRespawning = false;
    }
}
