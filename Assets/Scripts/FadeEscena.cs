using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeEscena : MonoBehaviour
{
    public static FadeEscena I;
    public CanvasGroup grupo;
    public float duracion = 1.5f;

    void Awake()
    {
        I = this;
        if (grupo == null) grupo = GetComponent<CanvasGroup>();
        grupo.alpha = 1f;
    }

    void Start() { StartCoroutine(Fade(1f, 0f)); }

    public void CargarEscena(string nombre)
    {
        StartCoroutine(CambiarEscena(nombre));
    }

    IEnumerator CambiarEscena(string nombre)
    {
        yield return Fade(0f, 1f);
        SceneManager.LoadScene(nombre);
    }

    IEnumerator Fade(float desde, float hasta)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            grupo.alpha = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;
        }
        grupo.alpha = hasta;
    }
}