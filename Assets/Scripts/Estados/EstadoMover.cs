using UnityEngine;

public class EstadoMover : IEstadoEditor
{
    GameObject interfaz;
    GameObject canvas;
    MovimientoManager movimientoManager;

    public EstadoMover(GameObject interfaz, GameObject canvas, MovimientoManager movimientoManager)
    {
        this.interfaz = interfaz;
        this.canvas = canvas;
        this.movimientoManager = movimientoManager;
    }

    public void Entrar(EditorManager editor)
    {
        interfaz.SetActive(false);
        canvas.SetActive(true);
        movimientoManager.enabled = true;
    }

    public void Ejecutar(EditorManager editor)
    {

    }

    public void Salir(EditorManager editor)
    {
        interfaz.SetActive(true);
        canvas.SetActive(false);
        movimientoManager.enabled = false;
    }
}