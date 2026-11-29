using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class MisionManager : MonoBehaviour
{
    public static MisionManager I;
    public GameObject panel;
    public TMP_Text texto;
    public AudioSource sonidoConfirmacion;
    public Light luzCaja;
    [TextArea(5, 15)]
    public string transcripcion =
        "TRANSMISIÓN DE EMERGENCIA\n\nBusca un botiquín, una lata de alimentos y una botella de agua. Llévalos a la caja junto a las vías.\n\nOBJETIVO: REUNIR Y ENTREGAR LOS 3 SUMINISTROS.";
    [TextArea(5, 15)]
    public string transcripcionRutaBloqueada =
        "NUEVA TRANSMISIÓN\n\nLa ruta ferroviaria está bloqueada. Debes llegar a la estación de mantenimiento.\n\nOBJETIVO: SAL DE LA CABAÑA Y SIGUE LAS VÍAS.";
    public float retrasoNuevaTransmision = 3f;
    public UnityEvent alNuevaTransmision;
    public int total = 3;
    int colocados = 0;
    bool terminado = false;
    Coroutine rutina;

    void Awake()
    {
        I = this;
        if (panel) panel.SetActive(false);
        if (luzCaja) luzCaja.enabled = false;
    }

    public void MostrarTranscripcion() { Mostrar(transcripcion, 0); }

    public void Colocado()
    {
        if (terminado) return;
        colocados++;
        if (colocados >= total)
        {
            terminado = true;
            Mostrar("¡SUMINISTROS LISTOS!\nHas reunido todos los suministros.", 0);
            if (sonidoConfirmacion) sonidoConfirmacion.Play();
            if (luzCaja) luzCaja.enabled = true;
            StartCoroutine(NuevaTransmision());
        }
        else Mostrar("Suministros entregados: " + colocados + "/" + total, 3);
    }

    public void Retirado()
    {
        if (terminado) return;
        colocados = Mathf.Max(0, colocados - 1);
    }

    IEnumerator NuevaTransmision()
    {
        yield return new WaitForSeconds(retrasoNuevaTransmision);
        Mostrar(transcripcionRutaBloqueada, 0);
        alNuevaTransmision.Invoke();
    }

    void Mostrar(string msg, float seg)
    {
        if (rutina != null) StopCoroutine(rutina);
        panel.SetActive(true);
        texto.text = msg;
        if (seg > 0) rutina = StartCoroutine(Ocultar(seg));
    }

    IEnumerator Ocultar(float s) { yield return new WaitForSeconds(s); panel.SetActive(false); }
}