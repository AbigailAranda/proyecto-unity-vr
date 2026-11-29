using UnityEngine;

public class BrilloObjeto : MonoBehaviour
{
    public Color color = Color.green;
    public float intensidad = 2f;
    public float velocidadPulso = 2f;
    Renderer[] rends;
    bool activo = true;

    void Awake()
    {
        rends = GetComponentsInChildren<Renderer>();
        foreach (var r in rends) r.material.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        if (!activo) return;
        float k = intensidad * (0.6f + 0.4f * Mathf.Sin(Time.time * velocidadPulso));
        foreach (var r in rends) r.material.SetColor("_EmissionColor", color * k);
    }

    public void Apagar()
    {
        activo = false;
        foreach (var r in rends) r.material.SetColor("_EmissionColor", Color.black);
    }

    public void Encender() { activo = true; }
}