
using UnityEngine;

public class EstadoEliminar : IEstadoEditor
{
    GameObject CanvasInterfaz;
    GameObject CanvasEliminar;

    public EstadoEliminar(GameObject interfaz, GameObject canvas)
    {
        CanvasInterfaz = interfaz;
        CanvasEliminar = canvas;
    }

    public void Entrar(EditorManager editor)
    {
        CanvasInterfaz.SetActive(false);
        CanvasEliminar.SetActive(true);
    }

    public void Ejecutar(EditorManager editor)
    {

    }

    public void Salir(EditorManager editor)
    {
        CanvasEliminar.SetActive(false);
        CanvasInterfaz.SetActive(true);
    }
}

