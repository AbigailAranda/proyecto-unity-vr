using UnityEngine;
using TMPro;

public class ProductoEtiqueta : MonoBehaviour
{
    public bool esSeguro = true;
    public string textoEtiqueta = "Vence: 08/2027";
    public TMP_Text etiqueta;

    void Start()
    {
        if (etiqueta) etiqueta.text = textoEtiqueta;
    }
}