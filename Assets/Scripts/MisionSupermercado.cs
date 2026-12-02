using System.Collections;
using UnityEngine;
using TMPro;

public class MisionSupermercado : MonoBehaviour
{
    public static MisionSupermercado I;
    public GameObject panel;
    public TMP_Text texto;
    public AudioSource sonidoConfirmacion;
    public AudioSource sonidoTransmision;
    public GameObject zonaSalida;

    [TextArea(3, 10)]
    public string msgBuscarRadio = "OBJETIVO: ENCUENTRA LA RADIO.";
    [TextArea(3, 10)]
    public string msgSinBateria = "La radio no tiene batería.\n\nBúscala para poder escuchar la transmisión.";
    [TextArea(3, 10)]
    public string msgLogrado = "¡OBJETIVO LOGRADO!";
    [TextArea(5, 15)]
    public string msgTransmision = "NUEVA TRANSMISIÓN\n\nSal por la puerta trasera y sigue la calle hasta el centro médico.";
    public float retrasoTransmision = 3f;
    public float duracionSonidoTransmision = 5f;

    enum Paso { BuscarRadio, BuscarBateria, Completado }
    Paso paso = Paso.BuscarRadio;

    void Awake()
    {
        I = this;
        if (panel) panel.SetActive(false);
        if (zonaSalida) zonaSalida.SetActive(false);
    }

    void Start() { Mostrar(msgBuscarRadio); }

    public void RadioEncontrada()
    {
        if (paso != Paso.BuscarRadio) return;
        paso = Paso.BuscarBateria;
        Mostrar(msgSinBateria);
    }

    public void BateriaColocada(GameObject bateria)
    {
        if (paso != Paso.BuscarBateria) return;
        paso = Paso.Completado;
        Destroy(bateria);
        Mostrar(msgLogrado);
        if (sonidoConfirmacion) sonidoConfirmacion.Play();
        StartCoroutine(Transmision());
    }

    IEnumerator Transmision()
    {
        yield return new WaitForSeconds(retrasoTransmision);
        Mostrar(msgTransmision);
        if (zonaSalida) zonaSalida.SetActive(true);

        if (sonidoTransmision)
        {
            sonidoTransmision.Play();
            yield return new WaitForSeconds(duracionSonidoTransmision);
            sonidoTransmision.Stop();
        }
    }

    void Mostrar(string msg)
    {
        panel.SetActive(true);
        texto.text = msg;
    }
}