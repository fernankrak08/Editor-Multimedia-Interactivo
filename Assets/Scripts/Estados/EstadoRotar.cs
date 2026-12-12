using UnityEngine;
using UnityEngine.UI;

public class EstadoRotar : IEstadoEditor
{
    GameObject interfaz;
    GameObject canvas;
    RotarManager rotarManager;
    GameObject imagenInformacion;
    Button botonInformacion;

    bool informacionActiva = false;

    public EstadoRotar(GameObject interfaz, GameObject canvas, RotarManager rotarManager, GameObject imagen, GameObject boton)
    {
        this.interfaz = interfaz;
        this.canvas = canvas;
        this.rotarManager = rotarManager;

        imagenInformacion = imagen;
        botonInformacion = boton.GetComponent<Button>();
    }

    public void Entrar(EditorManager editor)
    {
        interfaz.SetActive(false);
        canvas.SetActive(true);
        rotarManager.enabled = true;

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
        rotarManager.enabled = false;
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
