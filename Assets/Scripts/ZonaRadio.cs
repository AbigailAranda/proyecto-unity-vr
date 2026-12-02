using UnityEngine;

public class ZonaRadio : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (MisionSupermercado.I == null) return;

        if (other.GetComponentInParent<Unity.XR.CoreUtils.XROrigin>() != null)
            MisionSupermercado.I.RadioEncontrada();

        var b = other.GetComponentInParent<Bateria>();
        if (b != null)
            MisionSupermercado.I.BateriaColocada(b.gameObject);
    }
}