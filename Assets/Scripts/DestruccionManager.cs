using UnityEngine;

public class DestruccionManager : MonoBehaviour
{
    [SerializeField] BlockManager blockManager;
    [SerializeField] GameObject panelConfirmacion;

    GuardarPrecio objetoSeleccionado;

    void Start()
    {
        panelConfirmacion.SetActive(false);
    }

    void Update()
    {
        if (objetoSeleccionado != null)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(rayo, out hit))
            {
                if (hit.collider.gameObject.CompareTag("Deletable"))
                {
                    objetoSeleccionado = hit.collider.GetComponentInParent<GuardarPrecio>();

                    if (objetoSeleccionado != null)
                    {
                        panelConfirmacion.SetActive(true);
                    }
                }
            }
        }
    }

    public void ConfirmarEliminar()
    {
        if (objetoSeleccionado != null)
        {
            blockManager.monedas += objetoSeleccionado.precio;
            Destroy(objetoSeleccionado.gameObject);
            objetoSeleccionado = null;
            panelConfirmacion.SetActive(false);
        }
    }

    public void CancelarEliminar()
    {
        objetoSeleccionado = null;
        panelConfirmacion.SetActive(false);
    }
}
