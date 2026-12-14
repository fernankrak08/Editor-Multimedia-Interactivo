using UnityEngine;
using UnityEngine.UI;

public class EstadoPersonalizar : IEstadoEditor
{
    GameObject CanvasInterfaz;
    GameObject CanvasPersonalizar;
    PersonalizarManager personalizarManager;

    /*
    GameObject imagenInformacion;
    Button botonInformacion;

    bool informacionActiva = false;
    */

    public EstadoPersonalizar(GameObject interfaz, GameObject canvas, PersonalizarManager personalizar)
    {
        CanvasInterfaz = interfaz;
        CanvasPersonalizar = canvas;
        personalizarManager = personalizar;

        /*
        imagenInformacion = imagen;
        botonInformacion = boton.GetComponent<Button>();
        */
    }

    public void Entrar(EditorManager editor)
    {
        CanvasInterfaz.SetActive(false);
        CanvasPersonalizar.SetActive(true);

        personalizarManager.enabled = true;

        /*
        imagenInformacion.SetActive(true);
        informacionActiva = true;

       botonInformacion.onClick.AddListener(AlternarInformacion);
        */
    }

    public void Ejecutar(EditorManager editor)
    {
    }

    public void Salir(EditorManager editor)
    {
      /* botonInformacion.onClick.RemoveListener(AlternarInformacion);

        imagenInformacion.SetActive(false);
        informacionActiva = false;
      */

        CanvasPersonalizar.SetActive(false);
        CanvasInterfaz.SetActive(true);

        personalizarManager.enabled = false;
    }

   /*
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
   */
}