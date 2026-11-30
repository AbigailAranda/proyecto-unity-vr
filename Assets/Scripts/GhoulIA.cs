using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class GhoulIA : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;      // Main Camera dentro de XR Origin (VR)
    public Transform xrOrigin;     // Objeto padre XR Origin (VR)
    public GameObject pantallaNegra; // El Quad negro hijo de la Main Camera
    public AudioSource sonidoMuerte; // AudioSource con el sonido de muerte

    [Header("Detección y Velocidad")]
    public float distanciaDeteccion = 5f;
    public float distanciaEscape = 8f;
    public float distanciaAtrapar = 1.2f;
    public float velocidadPatrulla = 0.8f;
    public float velocidadPersecucion = 1.6f;

    [Header("Patrulla y Respawn")]
    public float radioPatrulla = 12f;
    public float tiempoEspera = 2f;
    public float duracionPantallaNegra = 2f;

    private NavMeshAgent agente;
    private Vector3 puntoInicialGhoul;
    private float temporizador;
    private bool persiguiendo = false;
    private static bool estaMuriendo = false; // Evita que 2 ghouls te maten a la vez

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        puntoInicialGhoul = transform.position;
        agente.speed = velocidadPatrulla;

        if (jugador == null && Camera.main != null)
            jugador = Camera.main.transform;

        if (agente != null && agente.isOnNavMesh)
            IrAPuntoAleatorio();
    }

    void Update()
    {
        if (jugador == null || agente == null || !agente.isOnNavMesh || estaMuriendo) return;

        Vector3 posGhoul = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 posJugador = new Vector3(jugador.position.x, 0, jugador.position.z);
        float distancia = Vector3.Distance(posGhoul, posJugador);

        if (distancia <= distanciaAtrapar)
        {
            StartCoroutine(SecuenciaMuerte());
            return;
        }

        if (!persiguiendo && distancia <= distanciaDeteccion)
        {
            persiguiendo = true;
            agente.speed = velocidadPersecucion;
        }
        else if (persiguiendo && distancia >= distanciaEscape)
        {
            persiguiendo = false;
            agente.speed = velocidadPatrulla;
            IrAPuntoAleatorio();
        }

        if (persiguiendo)
        {
            agente.SetDestination(jugador.position);
        }
        else if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance)
        {
            temporizador += Time.deltaTime;
            if (temporizador >= tiempoEspera)
            {
                IrAPuntoAleatorio();
                temporizador = 0f;
            }
        }
    }

    IEnumerator SecuenciaMuerte()
    {
        estaMuriendo = true;

        if (pantallaNegra != null) pantallaNegra.SetActive(true);
        if (sonidoMuerte != null) sonidoMuerte.Play();

        yield return new WaitForSeconds(duracionPantallaNegra);

        if (xrOrigin != null)
        {
            CharacterController cc = xrOrigin.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            xrOrigin.position = Vector3.zero; // Regresa al punto (0, 0, 0)

            if (cc != null) cc.enabled = true;
        }

        if (pantallaNegra != null) pantallaNegra.SetActive(false);

        persiguiendo = false;
        agente.speed = velocidadPatrulla;
        IrAPuntoAleatorio();
        estaMuriendo = false;
    }

    void IrAPuntoAleatorio()
    {
        Vector3 direccionAleatoria = Random.insideUnitSphere * radioPatrulla + puntoInicialGhoul;
        if (NavMesh.SamplePosition(direccionAleatoria, out NavMeshHit hit, radioPatrulla, NavMesh.AllAreas))
        {
            agente.SetDestination(hit.position);
        }
    }
}