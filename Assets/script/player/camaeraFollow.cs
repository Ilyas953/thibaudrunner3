using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public float xmax = 10000f;
    public Transform player;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0, 0, -10); // recul de la caméra

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 target = player.position + offset;
        target.x = Mathf.Min(target.x, xmax);
        transform.position = Vector3.Lerp(transform.position, target, smoothSpeed * Time.deltaTime);

    }

    void Start()
    {
         string nom = Sortie.arriveParLaFin ? "spawnfin" : "spawndebut";
         float cote = Sortie.arriveParLaFin ? 5f : -5f;
    GameObject spawn = GameObject.Find(nom);
    if (spawn != null)
    {
        transform.position = spawn.transform.position + offset + new Vector3(cote, 0, 0);
    }
    }
}
