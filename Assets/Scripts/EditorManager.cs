using UnityEngine;

public class EditorManager : MonoBehaviour
{
   
    [SerializeField] GameObject CanvasInterfaz;
    [SerializeField] GameObject CanvasCrear;
    [SerializeField] GameObject CanvasMover;
    [SerializeField] GameObject CanvasRotar;
    [SerializeField] GameObject CanvasEliminar;
    [SerializeField] DestruccionManager destruccionManager;

    IEstadoEditor estadoActual;

    void Start()
    {
        CanvasInterfaz.SetActive(true);
        CanvasCrear.SetActive(false);
        CanvasMover.SetActive(false);
        CanvasRotar.SetActive(false);
        CanvasEliminar.SetActive(false);
        destruccionManager.enabled = false;
    }

    void Update()
    {
        if (estadoActual != null)
        {
            estadoActual.Ejecutar(this);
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
        CambiarEstado(new EstadoCrear(CanvasInterfaz, CanvasCrear));
    }

    public void BotonMover()
    {
        CambiarEstado(new EstadoMover(CanvasInterfaz, CanvasMover));
    }

    public void BotonRotar()
    {
        CambiarEstado(new EstadoRotar(CanvasInterfaz, CanvasRotar));
    }

    public void BotonEliminar()
    {
        CambiarEstado(new EstadoEliminar(CanvasInterfaz, CanvasEliminar, destruccionManager));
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