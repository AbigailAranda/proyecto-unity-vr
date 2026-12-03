using UnityEngine;

public class MenuPrincipal : MonoBehaviour
{
    public string escenaInicial = "Intro";
    public GameObject panelPrincipal;
    public GameObject panelCreditos;
    public GameObject panelOpciones;

    void Start() { MostrarPrincipal(); }

    public void Jugar()
    {
        if (FadeEscena.I != null) FadeEscena.I.CargarEscena(escenaInicial);
        else UnityEngine.SceneManagement.SceneManager.LoadScene(escenaInicial);
    }

    public void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void MostrarPrincipal() { Activar(panelPrincipal); }
    public void MostrarCreditos() { Activar(panelCreditos); }
    public void MostrarOpciones() { Activar(panelOpciones); }

    void Activar(GameObject p)
    {
        if (panelPrincipal) panelPrincipal.SetActive(p == panelPrincipal);
        if (panelCreditos) panelCreditos.SetActive(p == panelCreditos);
        if (panelOpciones) panelOpciones.SetActive(p == panelOpciones);
    }
}