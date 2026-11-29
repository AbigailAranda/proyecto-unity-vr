using UnityEngine;

public class ZombiePersigue : MonoBehaviour
{
    [Header("Patrulla")]
    public Transform[] puntos;
    public float velocidadPatrulla = 0.6f;

    [Header("Persecución")]
    public Transform jugador;          // arrastra la Main Camera del XR Origin
    public float radioDeteccion = 4f;  // al entrar aquí, te persigue
    public float radioPerdida = 6f;    // al salir de aquí, te suelta
    public float velocidadPersecucion = 1.2f;

    [Header("General")]
    public float giro = 4f;

    int i = 0;
    bool persiguiendo = false;

    void Update()
    {
        if (jugador == null) return;

        // Distancia solo en el plano horizontal (ignora la altura de la cabeza)
        Vector3 a = transform.position; a.y = 0;
        Vector3 b = jugador.position; b.y = 0;
        float dist = Vector3.Distance(a, b);

        // Histéresis: entra con un radio y sale con otro más grande
        if (!persiguiendo && dist <= radioDeteccion) persiguiendo = true;
        else if (persiguiendo && dist > radioPerdida) persiguiendo = false;

        if (persiguiendo) Perseguir();
        else Patrullar();
    }

    void Perseguir()
    {
        Vector3 destino = jugador.position;
        destino.y = transform.position.y; // mantiene al zombi en el suelo
        Mover(destino, velocidadPersecucion);
    }

    void Patrullar()
    {
        if (puntos == null || puntos.Length == 0) return;
        Vector3 destino = puntos[i].position;
        Mover(destino, velocidadPatrulla);
        if (Vector3.Distance(transform.position, destino) < 0.1f)
            i = (i + 1) % puntos.Length;
    }

    void Mover(Vector3 destino, float vel)
    {
        transform.position = Vector3.MoveTowards(transform.position, destino, vel * Time.deltaTime);
        Vector3 dir = destino - transform.position; dir.y = 0;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), giro * Time.deltaTime);
    }

    // Dibuja los radios en la vista Scene al seleccionar el zombi
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, radioDeteccion);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, radioPerdida);
    }
}