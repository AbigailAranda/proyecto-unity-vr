using UnityEngine;
using UnityEngine.UI;

public class OpcionesJuego : MonoBehaviour
{
    public Slider sliderVolumen;
    const string CLAVE = "volumen";

    void Start()
    {
        float v = PlayerPrefs.GetFloat(CLAVE, 1f);
        AudioListener.volume = v;
        if (sliderVolumen)
        {
            sliderVolumen.SetValueWithoutNotify(v);
            sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        }
    }

    public void CambiarVolumen(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat(CLAVE, v);
    }
}