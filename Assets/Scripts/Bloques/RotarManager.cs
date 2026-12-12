using UnityEngine;

public class RotarManager : MonoBehaviour
{
    [SerializeField] EditorManager editor;
    [SerializeField] AudioManager audioManager;

    [SerializeField] float movimientoParaGirar = 2f;

    [SerializeField] float rotacionX = 0f;
    [SerializeField] float rotacionY = 90f;
    [SerializeField] float rotacionZ = 0f;

    [SerializeField] float alturaCaida = 1.5f;
    [SerializeField] float duracionCaida = 0.5f;

    [SerializeField] Color colorSeleccion = Color.green;
    [SerializeField, Range(0f, 1f)] float intensidadVerde = 0.2f;

    GameObject objetoSeleccionado;
    GameObject objetoResaltado;

    float movimientoAcumulado = 0f;

    MaterialPropertyBlock propiedadesMaterial;

    void Start()
    {
        propiedadesMaterial = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (objetoSeleccionado == null)
        {
            Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Input.GetMouseButtonDown(0))
            {
                if (Physics.Raycast(rayo, out hit))
                {
                    if (hit.collider.CompareTag("Bloques"))
                    {
                        objetoSeleccionado = hit.collider.gameObject;
                        movimientoAcumulado = 0f;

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
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                QuitarResaltado(objetoSeleccionado);

                Vector3 posicionFinal = objetoSeleccionado.transform.position;

                objetoSeleccionado.transform.position = posicionFinal + Vector3.up * alturaCaida;

                LeanTween.move(objetoSeleccionado, posicionFinal, duracionCaida)
                    .setEase(LeanTweenType.easeOutCubic);

                objetoSeleccionado = null;
                objetoResaltado = null;
                movimientoAcumulado = 0f;
            }
            else
            {
                movimientoAcumulado += Input.GetAxis("Mouse X");

                if (movimientoAcumulado >= movimientoParaGirar)
                {
                    objetoSeleccionado.transform.Rotate(rotacionX, rotacionY, rotacionZ, Space.World);

                    audioManager.ReproducirGirarBloque();

                    movimientoAcumulado -= movimientoParaGirar;
                }

                if (movimientoAcumulado <= -movimientoParaGirar)
                {
                    objetoSeleccionado.transform.Rotate(-rotacionX, -rotacionY, -rotacionZ, Space.World);

                    audioManager.ReproducirGirarBloque();

                    movimientoAcumulado += movimientoParaGirar;
                }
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
