
using UnityEngine;

public class EstadoRotar : IEstadoEditor
{
    GameObject CanvasInterfaz;
    GameObject CanvasRotar;

    public EstadoRotar(GameObject interfaz, GameObject canvas)
    {
        CanvasInterfaz = interfaz;
        CanvasRotar = canvas;
    }

    public void Entrar(EditorManager editor)
    {
        CanvasInterfaz.SetActive(false);
        CanvasRotar.SetActive(true);
    }

    public void Ejecutar(EditorManager editor)
    {

    }

    public void Salir(EditorManager editor)
    {
        CanvasRotar.SetActive(false);
        CanvasInterfaz.SetActive(true);
    }
}

