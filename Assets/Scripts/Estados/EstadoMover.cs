
using UnityEngine;
using UnityEngine.UI;

public class EstadoMover : IEstadoEditor
{
    GameObject interfaz;
    GameObject canvas;
    MovimientoManager movimientoManager;
    GameObject imagenInformacion;
    Button botonInformacion;

    bool informacionActiva = false;

    public EstadoMover(GameObject interfaz, GameObject canvas, MovimientoManager movimientoManager, GameObject imagen, GameObject boton)
    {
        this.interfaz = interfaz;
        this.canvas = canvas;
        this.movimientoManager = movimientoManager;

        imagenInformacion = imagen;
        botonInformacion = boton.GetComponent<Button>();
    }

    public void Entrar(EditorManager editor)
    {
        interfaz.SetActive(false);
        canvas.SetActive(true);
        movimientoManager.enabled = true;

        imagenInformacion.SetActive(false);
        informacionActiva = false;

        botonInformacion.onClick.AddListener(AlternarInformacion);
    }

    public void Ejecutar(EditorManager editor)
    {

    }

    public void Salir(EditorManager editor)
    {
        botonInformacion.onClick.RemoveListener(AlternarInformacion);

        imagenInformacion.SetActive(false);
        informacionActiva = false;

        interfaz.SetActive(true);
        canvas.SetActive(false);
        movimientoManager.enabled = false;
    }

    void AlternarInformacion()
    {
        if (informacionActiva == false)
        {
            imagenInformacion.SetActive(true);
            informacionActiva = true;
        }
        else
        {
            imagenInformacion.SetActive(false);
            informacionActiva = false;
        }
    }
}
