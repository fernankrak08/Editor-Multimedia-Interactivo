using UnityEngine;
using UnityEngine.UI;

public class EstadoCrear : IEstadoEditor
{
    GameObject CanvasInterfaz;
    GameObject CanvasCrear;
    GameObject imagenInformacion;
    Button botonInformacion;

    bool informacionActiva = false;

    public EstadoCrear(GameObject interfaz, GameObject canvas, GameObject imagen, GameObject boton)
    {
        CanvasInterfaz = interfaz;
        CanvasCrear = canvas;

        imagenInformacion = imagen;
        botonInformacion = boton.GetComponent<Button>();
    }

    public void Entrar(EditorManager editor)
    {
        CanvasInterfaz.SetActive(false);
        CanvasCrear.SetActive(true);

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

        CanvasCrear.SetActive(false);
        CanvasInterfaz.SetActive(true);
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
