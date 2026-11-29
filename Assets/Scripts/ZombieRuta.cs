using UnityEngine;

public class ZombieRuta : MonoBehaviour
{
    public Transform[] puntos;
    public float velocidad = 0.6f;
    public float giro = 3f;
    int i = 0;

    void Update()
    {
        if (puntos == null || puntos.Length == 0) return;
        Vector3 destino = puntos[i].position;
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

        Vector3 dir = destino - transform.position; dir.y = 0;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), giro * Time.deltaTime);

        if (Vector3.Distance(transform.position, destino) < 0.1f)
            i = (i + 1) % puntos.Length;
    }
}