using UnityEngine;

public class EditorManager : MonoBehaviour
{
    [SerializeField] GameObject CanvasInterfaz;
    [SerializeField] GameObject CanvasCrear;
    [SerializeField] GameObject CanvasMover;
    [SerializeField] GameObject CanvasRotar;
    [SerializeField] GameObject CanvasEliminar;
    [SerializeField] GameObject CanvasPersonalizar;

    [SerializeField] GameObject ImageInformacionCrear;
    [SerializeField] GameObject ButtonInformacionCrear;

    [SerializeField] GameObject ImageInformacionMover;
    [SerializeField] GameObject ButtonInformacionMover;

    [SerializeField] GameObject ImageInformacionRotar;
    [SerializeField] GameObject ButtonInformacionRotar;

    [SerializeField] GameObject ImageInformacionEliminar;
    [SerializeField] GameObject ButtonInformacionEliminar;

    [SerializeField] MovimientoManager movimientoManager;
    [SerializeField] RotarManager rotarManager;
    [SerializeField] DestruccionManager destruccionManager;
    [SerializeField] PersonalizarManager personalizarManager;

    IEstadoEditor estadoActual;

    void Start()
    {
        CanvasInterfaz.SetActive(true);
        CanvasCrear.SetActive(false);
        CanvasMover.SetActive(false);
        CanvasRotar.SetActive(false);
        CanvasEliminar.SetActive(false);
        CanvasPersonalizar.SetActive(false);

        movimientoManager.enabled = false;
        rotarManager.enabled = false;
        destruccionManager.enabled = false;
        personalizarManager.enabled = false;
    }

    void Update()
    {
        if (estadoActual != null)
        {
            estadoActual.Ejecutar(this);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            VolverInterfaz();
        }
    }

    public void CambiarEstado(IEstadoEditor nuevoEstado)
    {
        if (estadoActual != null)
        {
            estadoActual.Salir(this);
        }

        estadoActual = nuevoEstado;
        estadoActual.Entrar(this);
    }

    public void BotonCrear()
    {
        CambiarEstado(new EstadoCrear(
            CanvasInterfaz,
            CanvasCrear,
            ImageInformacionCrear,
            ButtonInformacionCrear
        ));
    }

    public void BotonMover()
    {
        CambiarEstado(new EstadoMover(
            CanvasInterfaz,
            CanvasMover,
            movimientoManager,
            ImageInformacionMover,
            ButtonInformacionMover
        ));
    }

    public void BotonRotar()
    {
        CambiarEstado(new EstadoRotar(
            CanvasInterfaz,
            CanvasRotar,
            rotarManager,
            ImageInformacionRotar,
            ButtonInformacionRotar
        ));
    }

    public void BotonEliminar()
    {
        CambiarEstado(new EstadoEliminar(
            CanvasInterfaz,
            CanvasEliminar,
            destruccionManager,
            ImageInformacionEliminar,
            ButtonInformacionEliminar
        ));
    }

    public void BotonPersonalizar()
    {
        CambiarEstado(new EstadoPersonalizar(
            CanvasInterfaz,
            CanvasPersonalizar,
            personalizarManager
        ));
    }

    public void VolverInterfaz()
    {
        if (estadoActual != null)
        {
            estadoActual.Salir(this);
            estadoActual = null;
        }
    }
}