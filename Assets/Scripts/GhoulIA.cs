using UnityEngine;
using UnityEngine.AI;

public class GhoulIA : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;      // Main Camera dentro de XR Origin (VR)
    public Transform xrOrigin;     // El objeto padre XR Origin (VR)

    [Header("Detección y Velocidad")]
    public float distanciaDeteccion = 5f;    // Radio más cercano
    public float distanciaEscape = 8f;       // Si te alejas esto, te deja de seguir
    public float distanciaAtrapar = 1.2f;    // Distancia a la que te "toca"
    public float velocidadPatrulla = 0.8f;   // Más lento al patrullar
    public float velocidadPersecucion = 1.6f;// Más lento al perseguir

    [Header("Patrulla Aleatoria")]
    public float radioPatrulla = 12f;
    public float tiempoEspera = 2f;

    private NavMeshAgent agente;
    private Vector3 puntoInicialGhoul;
    private Vector3 puntoInicioJugador;
    private float temporizador;
    private bool persiguiendo = false;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        puntoInicialGhoul = transform.position;
        agente.speed = velocidadPatrulla;

        if (jugador == null && Camera.main != null)
        {
            jugador = Camera.main.transform;
        }

        if (xrOrigin != null)
        {
            puntoInicioJugador = xrOrigin.position;
        }

        IrAPuntoAleatorio();
    }

    void Update()
    {
        if (jugador == null) return;

        // Calculamos la distancia horizontal (ignorando la altura de la cabeza en VR)
        Vector3 posGhoul = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 posJugador = new Vector3(jugador.position.x, 0, jugador.position.z);
        float distancia = Vector3.Distance(posGhoul, posJugador);

        // Si el Ghoul te toca, te devuelve al inicio
        if (distancia <= distanciaAtrapar)
        {
            RegresarAlInicio();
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
        else
        {
            if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance)
            {
                temporizador += Time.deltaTime;
                if (temporizador >= tiempoEspera)
                {
                    IrAPuntoAleatorio();
                    temporizador = 0f;
                }
            }
        }
    }

    void RegresarAlInicio()
    {
        if (xrOrigin != null)
        {
            // Desactiva brevemente el CharacterController si existe para permitir el teletransporte
            CharacterController cc = xrOrigin.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            xrOrigin.position = puntoInicioJugador;

            if (cc != null) cc.enabled = true;
        }

        // El Ghoul deja de perseguirte y vuelve a patrullar
        persiguiendo = false;
        agente.speed = velocidadPatrulla;
        IrAPuntoAleatorio();
    }

    void IrAPuntoAleatorio()
    {
        Vector3 direccionAleatoria = Random.insideUnitSphere * radioPatrulla + puntoInicialGhoul;
        NavMeshHit hit;

        if (NavMesh.SamplePosition(direccionAleatoria, out hit, radioPatrulla, NavMesh.AllAreas))
        {
            agente.SetDestination(hit.position);
        }
    }
}