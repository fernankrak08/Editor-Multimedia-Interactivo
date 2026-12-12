using UnityEngine;
using UnityEngine.UI;

public class EstadoEliminar : IEstadoEditor
{
    GameObject CanvasInterfaz;
    GameObject CanvasEliminar;
    DestruccionManager destruccionManager;

    GameObject imagenInformacion;
    Button botonInformacion;

    bool informacionActiva = false;

    public EstadoEliminar(GameObject interfaz, GameObject canvas, DestruccionManager destruccion, GameObject imagen, GameObject boton)
    {
        CanvasInterfaz = interfaz;
        CanvasEliminar = canvas;
        destruccionManager = destruccion;

        imagenInformacion = imagen;
        botonInformacion = boton.GetComponent<Button>();
    }

    public void Entrar(EditorManager editor)
    {
        CanvasInterfaz.SetActive(false);
        CanvasEliminar.SetActive(true);

        destruccionManager.enabled = true;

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

        CanvasEliminar.SetActive(false);
        CanvasInterfaz.SetActive(true);

        destruccionManager.enabled = false;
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