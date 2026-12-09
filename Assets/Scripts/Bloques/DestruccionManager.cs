using UnityEngine;

public class DestruccionManager : MonoBehaviour
{
    [SerializeField] BlockManager blockManager;
    [SerializeField] GameObject panelConfirmacion;
    [SerializeField] float alturaSubida = 8f;
    [SerializeField] float duracionSubida = 0.25f;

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
                if (hit.collider.gameObject.CompareTag("Bloques"))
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
            GameObject bloque = objetoSeleccionado.gameObject;

            blockManager.monedas += objetoSeleccionado.precio;

            LeanTween.moveY( bloque, bloque.transform.position.y + alturaSubida, duracionSubida).setEase(LeanTweenType.easeInCubic).setOnComplete(() =>
            {
                Destroy(bloque);
            });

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
