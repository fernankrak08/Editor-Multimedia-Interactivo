using UnityEngine;

public class MovimientoManager : MonoBehaviour
{
    [SerializeField] EditorManager editor;
    [SerializeField] AudioManager audioManager;

    [SerializeField] float alturaCaida = 1.5f;
    [SerializeField] float duracionCaida = 0.5f;

    [SerializeField] Color colorSeleccion = Color.green;
    [SerializeField, Range(0f, 1f)] float intensidadVerde = 0.2f;

    GameObject objetoSeleccionado;
    GameObject objetoResaltado;

    BoxCollider colliderObjeto;

    MaterialPropertyBlock propiedadesMaterial;

    void Start()
    {
        propiedadesMaterial = new MaterialPropertyBlock();
    }

    void Update()
    {
        Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (objetoSeleccionado == null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (Physics.Raycast(rayo, out hit))
                {
                    if (hit.collider.CompareTag("Bloques"))
                    {
                        objetoSeleccionado = hit.collider.gameObject;
                        colliderObjeto = objetoSeleccionado.GetComponent<BoxCollider>();

                        objetoResaltado = null;
                        AplicarResaltado(objetoSeleccionado);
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
        else
        {
            if (Input.GetMouseButton(0))
            {
                Vector3 tamaño = colliderObjeto.bounds.extents;

                objetoSeleccionado.SetActive(false);

                if (Physics.Raycast(rayo, out hit))
                {
                    Vector3 distancia = new Vector3(
                        Mathf.Abs(hit.normal.x) * tamaño.x,
                        Mathf.Abs(hit.normal.y) * tamaño.y,
                        Mathf.Abs(hit.normal.z) * tamaño.z
                    );

                    objetoSeleccionado.transform.position =
                        hit.point + Vector3.Scale(hit.normal, distancia);
                }

                objetoSeleccionado.SetActive(true);
            }

            if (Input.GetMouseButtonUp(0))
            {
                QuitarResaltado(objetoSeleccionado);

                audioManager.ReproducirColocarBloque();

                Vector3 posicionFinal = objetoSeleccionado.transform.position;

                objetoSeleccionado.transform.position =
                    posicionFinal + Vector3.up * alturaCaida;

                LeanTween.move(objetoSeleccionado, posicionFinal, duracionCaida)
                    .setEase(LeanTweenType.easeOutCubic);

                objetoSeleccionado = null;
                colliderObjeto = null;
            }
        }

        if (objetoSeleccionado == null)
        {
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
        }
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

        Color colorFinal = Color.Lerp(colorOriginal, colorSeleccion, intensidadVerde);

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
