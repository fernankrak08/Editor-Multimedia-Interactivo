
using UnityEngine;

public class EstadoCrear : IEstadoEditor
{
    GameObject CanvasInterfaz;
    GameObject CanvasCrear;

    public EstadoCrear(GameObject interfaz, GameObject canvas)
    {
        CanvasInterfaz = interfaz;
        CanvasCrear = canvas;
    }

    public void Entrar(EditorManager editor)
    {
        CanvasInterfaz.SetActive(false);
        CanvasCrear.SetActive(true);
    }

    public void Ejecutar(EditorManager editor)
    {

    }

    public void Salir(EditorManager editor)
    {
        CanvasCrear.SetActive(false);
        CanvasInterfaz.SetActive(true);
    }
}
