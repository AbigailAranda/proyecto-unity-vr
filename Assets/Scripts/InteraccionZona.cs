using UnityEngine;
using UnityEngine.Events;

public class InteraccionZona : MonoBehaviour
{
    public UnityEvent alEntrar;
    public UnityEvent alSalir;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) alEntrar.Invoke();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) alSalir.Invoke();
    }
}