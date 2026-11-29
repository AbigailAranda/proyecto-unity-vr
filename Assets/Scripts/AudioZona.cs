using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioZona : MonoBehaviour
{
    public bool soloUnaVez = false;
    public bool detenerAlSalir = true;
    bool yaSono = false;
    AudioSource fuente;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 1f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (soloUnaVez && yaSono) return;
        fuente.Play();
        yaSono = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (detenerAlSalir) fuente.Stop();
    }
}