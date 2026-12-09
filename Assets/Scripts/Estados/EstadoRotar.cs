using UnityEngine;

public class EstadoRotar : IEstadoEditor
{
    GameObject interfaz;
    GameObject canvas;
    RotarManager rotarManager;

    public EstadoRotar(GameObject interfaz, GameObject canvas, RotarManager rotarManager)
    {
        this.interfaz = interfaz;
        this.canvas = canvas;
        this.rotarManager = rotarManager;
    }

    public void Entrar(EditorManager editor)
    {
        interfaz.SetActive(false);
        canvas.SetActive(true);
        rotarManager.enabled = true;
    }

    public void Ejecutar(EditorManager editor)
    {

    }

    public void Salir(EditorManager editor)
    {
        interfaz.SetActive(true);
        canvas.SetActive(false);
        rotarManager.enabled = false;
    }
}