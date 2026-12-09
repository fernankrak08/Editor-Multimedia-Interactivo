using UnityEngine;

public class EstadoEliminar : IEstadoEditor
{
    GameObject CanvasInterfaz;
    GameObject CanvasEliminar;
    DestruccionManager destruccionManager;

    public EstadoEliminar(GameObject interfaz, GameObject canvas, DestruccionManager destruccion)
    {
        CanvasInterfaz = interfaz;
        CanvasEliminar = canvas;
        destruccionManager = destruccion;
    }

    public void Entrar(EditorManager editor)
    {
        CanvasInterfaz.SetActive(false);
        CanvasEliminar.SetActive(true);

        destruccionManager.enabled = true;
    }

    public void Ejecutar(EditorManager editor)
    {
    }

    public void Salir(EditorManager editor)
    {
        CanvasEliminar.SetActive(false);
        CanvasInterfaz.SetActive(true);

        destruccionManager.enabled = false;
    }
}
