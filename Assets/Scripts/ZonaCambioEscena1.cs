using UnityEngine;

public class ZonaCambioEscena1 : MonoBehaviour
{
    public string escenaDestino = "Escenario2_Supermercado";
    bool usado;

    void OnTriggerEnter(Collider other)
    {
        if (usado) return;
        if (other.GetComponentInParent<Unity.XR.CoreUtils.XROrigin>() == null) return;
        usado = true;
        FadeEscena.I.CargarEscena(escenaDestino);
    }
}