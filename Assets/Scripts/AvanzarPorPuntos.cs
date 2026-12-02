using UnityEngine;

public class AvanzarPorPuntos : MonoBehaviour
{
    [Header("Puntos por donde avanzará")]
    public Transform[] puntosRuta;

    [Header("Movimiento")]
    public float velocidad = 2.0f;
    public float velocidadGiro = 8.0f;
    public bool repetirEnBucle = true;

    private int indiceActual = 0;

    private void Update()
    {
        if (puntosRuta == null || puntosRuta.Length == 0) return;

        Transform objetivo = puntosRuta[indiceActual];
        if (objetivo == null) return;

        // Mueve el personaje hacia el punto actual manteniendo su altura en Y
        Vector3 destinoPlano = new Vector3(objetivo.position.x, transform.position.y, objetivo.position.z);
        transform.position = Vector3.MoveTowards(transform.position, destinoPlano, velocidad * Time.deltaTime);

        // Gira suavemente hacia la dirección de avance
        Vector3 direccion = destinoPlano - transform.position;
        if (direccion.sqrMagnitude > 0.001f)
        {
            Quaternion rotacionDeseada = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, velocidadGiro * Time.deltaTime);
        }

        // Cambia al siguiente punto al llegar
        if (Vector3.Distance(transform.position, destinoPlano) < 0.1f)
        {
            if (indiceActual + 1 < puntosRuta.Length)
            {
                indiceActual++;
            }
            else if (repetirEnBucle)
            {
                indiceActual = 0;
            }
        }
    }
}