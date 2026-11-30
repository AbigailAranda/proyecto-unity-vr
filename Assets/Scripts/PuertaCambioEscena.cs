using UnityEngine;
using UnityEngine.SceneManagement;

public class PuertaCambioEscena : MonoBehaviour
{
    [Header("Nombre exacto de la escena destino")]
    public string nombreEscenaDestino;

    private void OnTriggerEnter(Collider other)
    {
        // Se activa si entra el XR Origin (por Tag "Player" o por su CharacterController)
        if (other.CompareTag("Player") || other.GetComponent<CharacterController>() != null)
        {
            if (!string.IsNullOrEmpty(nombreEscenaDestino))
            {
                SceneManager.LoadScene(nombreEscenaDestino);
            }
        }
    }
}