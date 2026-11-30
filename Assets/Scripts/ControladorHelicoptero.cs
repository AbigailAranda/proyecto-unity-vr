using System.Collections;
using UnityEngine;

public class ControladorHelicoptero : MonoBehaviour
{
    [Header("Hélices y Movimiento")]
    public Transform helicePrincipal;
    public Transform heliceTrasera; // Opcional
    public float velocidadGiro = 800f;
    public float velocidadVuelo = 8f; // Velocidad de avance

    [Header("Audios")]
    public AudioSource audioHelicoptero;
    public AudioSource cancionDeFondo;

    private bool girando = false;

    void Start()
    {
        StartCoroutine(SecuenciaInicio());
    }

    void Update()
    {
        if (!girando) return;

        // Gira la hélice principal en el eje Y (horizontal)
        if (helicePrincipal != null)
            helicePrincipal.Rotate(0, velocidadGiro * Time.deltaTime, 0);

        // Gira la hélice trasera
        if (heliceTrasera != null)
            heliceTrasera.Rotate(0, velocidadGiro * Time.deltaTime, 0);

        // Mueve el helicóptero hacia adelante
        transform.Translate(Vector3.right * velocidadVuelo * Time.deltaTime, Space.Self);
    }

    IEnumerator SecuenciaInicio()
    {
        // 1. Enciende el giro de las hélices y el avance
        girando = true;

        // 2. Reproduce el audio del helicóptero y espera a que termine
        if (audioHelicoptero != null && audioHelicoptero.clip != null)
        {
            audioHelicoptero.Play();
            yield return new WaitForSeconds(audioHelicoptero.clip.length);
        }

        // 3. Inicia la canción de fondo en bucle
        if (cancionDeFondo != null)
        {
            cancionDeFondo.loop = true;
            cancionDeFondo.Play();
        }
    }
}