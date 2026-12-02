using System.Diagnostics;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ZonaAudioRefugio : MonoBehaviour
{
    [Header("Configuración de Audio")]
    public AudioClip audioBienvenida;
    public bool reproducirUnaSolaVez = true;

    private AudioSource fuenteAudio;
    private bool yaReproducido = false;

    private void Awake()
    {
        fuenteAudio = GetComponent<AudioSource>();
        fuenteAudio.playOnAwake = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (reproducirUnaSolaVez && yaReproducido) return;

        // Se activa cuando cruza el XR Origin (por Tag "Player" o CharacterController)
        if (other.CompareTag("Player") || other.GetComponent<CharacterController>() != null)
        {
            if (audioBienvenida != null)
            {
                fuenteAudio.PlayOneShot(audioBienvenida);
                yaReproducido = true;
            }
        }

    }
}