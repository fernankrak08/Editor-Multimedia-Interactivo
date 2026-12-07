
using UnityEngine;

public class EstadoMover : IEstadoEditor
{
    GameObject CanvasInterfaz;
    GameObject CanvasMover;

    public EstadoMover(GameObject interfaz, GameObject canvas)
    {
        CanvasInterfaz = interfaz;
        CanvasMover = canvas;
    }

    public void Entrar(EditorManager editor)
    {
        CanvasInterfaz.SetActive(false);
        CanvasMover.SetActive(true);
    }

    public void Ejecutar(EditorManager editor)
    {

    }

    public void Salir(EditorManager editor)
    {
        CanvasMover.SetActive(false);
        CanvasInterfaz.SetActive(true);
    }
}
