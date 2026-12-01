using UnityEngine;
using UnityEngine.SceneManagement;

public class PuertaCambioEscena : MonoBehaviour
{
    [Header("Nombre exacto de la escena destino")]
    public string nombreEscenaDestino;

    private bool yaCargando = false;

    private void OnTriggerEnter(Collider other)
    {
        if (yaCargando) return;

        if (other.CompareTag("Player") || other.GetComponent<CharacterController>() != null)
        {
            if (!string.IsNullOrEmpty(nombreEscenaDestino))
            {
                yaCargando = true;
                SceneManager.LoadSceneAsync(nombreEscenaDestino);
            }
        }
    }
}