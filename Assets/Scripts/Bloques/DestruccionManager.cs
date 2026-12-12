using UnityEngine;

public class DestruccionManager : MonoBehaviour
{
    [SerializeField] EditorManager editor;
    [SerializeField] BlockManager blockManager;
    [SerializeField] AudioManager audioManager;
    [SerializeField] GameObject panelConfirmacion;
    [SerializeField] float alturaSubida = 8f;
    [SerializeField] float duracionSubida = 0.25f;

    [SerializeField] Color colorSeleccion = Color.red;
    [SerializeField, Range(0f, 1f)] float intensidadRojo = 0.2f;

    GuardarPrecio objetoSeleccionado;
    GameObject objetoResaltado;

    MaterialPropertyBlock propiedadesMaterial;

    void Start()
    {
        panelConfirmacion.SetActive(false);

        propiedadesMaterial = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (objetoSeleccionado != null)
        {
            return;
        }

        Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(rayo, out hit) && hit.collider.CompareTag("Bloques"))
        {
            GameObject nuevoObjeto = hit.collider.gameObject;

            if (objetoResaltado != nuevoObjeto)
            {
                QuitarResaltado(objetoResaltado);

                objetoResaltado = nuevoObjeto;

                AplicarResaltado(objetoResaltado);
            }
        }
        else
        {
            QuitarResaltado(objetoResaltado);
            objetoResaltado = null;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(rayo, out hit))
            {
                if (hit.collider.gameObject.CompareTag("Bloques"))
                {
                    objetoSeleccionado = hit.collider.GetComponentInParent<GuardarPrecio>();

                    if (objetoSeleccionado != null)
                    {
                        objetoResaltado = objetoSeleccionado.gameObject;
                        panelConfirmacion.SetActive(true);
                    }
                }
                else
                {
                    QuitarResaltado(objetoResaltado);
                    objetoResaltado = null;

                    editor.VolverInterfaz();
                    return;
                }
            }
        }
    }

    public void ConfirmarEliminar()
    {
        if (objetoSeleccionado != null)
        {
            GameObject bloque = objetoSeleccionado.gameObject;

            QuitarResaltado(bloque);
            objetoResaltado = null;

            blockManager.monedas += objetoSeleccionado.precio;

            audioManager.ReproducirEliminarBloque();
            audioManager.ReproducirGanarMonedas();

            LeanTween.moveY(bloque, bloque.transform.position.y + alturaSubida, duracionSubida)
                .setEase(LeanTweenType.easeInCubic)
                .setOnComplete(() =>
                {
                    Destroy(bloque);
                });

            objetoSeleccionado = null;
            panelConfirmacion.SetActive(false);
        }
    }

    public void CancelarEliminar()
    {
        QuitarResaltado(objetoSeleccionado.gameObject);

        objetoSeleccionado = null;
        objetoResaltado = null;

        panelConfirmacion.SetActive(false);
    }

    void AplicarResaltado(GameObject objeto)
    {
        Renderer renderizador = objeto.GetComponent<Renderer>();

        renderizador.GetPropertyBlock(propiedadesMaterial);

        Color colorOriginal;

        if (renderizador.sharedMaterial.HasProperty("_BaseColor"))
        {
            colorOriginal = renderizador.sharedMaterial.GetColor("_BaseColor");
        }
        else
        {
            colorOriginal = renderizador.sharedMaterial.GetColor("_Color");
        }

        Color colorFinal = Color.Lerp(colorOriginal, colorSeleccion, intensidadRojo);

        if (renderizador.sharedMaterial.HasProperty("_BaseColor"))
        {
            propiedadesMaterial.SetColor("_BaseColor", colorFinal);
        }
        else
        {
            propiedadesMaterial.SetColor("_Color", colorFinal);
        }

        renderizador.SetPropertyBlock(propiedadesMaterial);
    }

    void QuitarResaltado(GameObject objeto)
    {
        if (objeto != null)
        {
            Renderer renderizador = objeto.GetComponent<Renderer>();

            renderizador.SetPropertyBlock(null);
        }
    }
}

