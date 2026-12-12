using UnityEngine;
using TMPro;

public class BlockManager : MonoBehaviour
{
    [SerializeField] GameObject panelBloques;
    [SerializeField] TMP_Text textoMonedas;
    [SerializeField] UnityEngine.UI.Image imagenNoDinero;
    [SerializeField] AudioManager audioManager;

    [SerializeField] float alturaCaida = 1.5f;
    [SerializeField] float duracionCaida = 0.5f;

    [SerializeField] Color colorSeleccion = Color.green;
    [SerializeField, Range(0f, 1f)] float intensidadVerde = 0.2f;

    public int monedas = 1000;

    DatosBloques bloqueSeleccionado;
    GameObject bloqueActual;
    BoxCollider colliderBloque;

    MaterialPropertyBlock propiedadesMaterial;

    void Start()
    {
        imagenNoDinero.gameObject.SetActive(false);

        propiedadesMaterial = new MaterialPropertyBlock();
    }

    void Update()
    {
        textoMonedas.text = monedas.ToString();

        if (bloqueSeleccionado != null)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Destroy(bloqueActual);

                bloqueSeleccionado = null;
                bloqueActual = null;
                colliderBloque = null;

                panelBloques.SetActive(true);
                imagenNoDinero.gameObject.SetActive(false);

                return;
            }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            float tamañoX = colliderBloque.bounds.extents.x;
            float tamañoY = colliderBloque.bounds.extents.y;
            float tamañoZ = colliderBloque.bounds.extents.z;

            bloqueActual.SetActive(false);

            if (Physics.Raycast(ray, out hit))
            {
                Vector3 distancia = new Vector3(
                    Mathf.Abs(hit.normal.x) * tamañoX,
                    Mathf.Abs(hit.normal.y) * tamañoY,
                    Mathf.Abs(hit.normal.z) * tamañoZ
                );

                bloqueActual.transform.position = hit.point + Vector3.Scale(hit.normal, distancia);

                bloqueActual.SetActive(true);

                if (Input.GetMouseButtonDown(0))
                {
                    if (monedas >= bloqueSeleccionado.precio)
                    {
                        monedas -= bloqueSeleccionado.precio;

                        audioManager.ReproducirColocarBloque();

                        QuitarResaltado();

                        Vector3 posicionFinal = bloqueActual.transform.position;

                        bloqueActual.transform.position = posicionFinal + Vector3.up * alturaCaida;

                        LeanTween.move(bloqueActual, posicionFinal, duracionCaida).setEase(LeanTweenType.easeOutCubic);

                        bloqueSeleccionado = null;
                        bloqueActual = null;
                        colliderBloque = null;

                        panelBloques.SetActive(true);
                        imagenNoDinero.gameObject.SetActive(false);
                    }
                    else
                    {
                        audioManager.ReproducirNoTenerDinero();

                        imagenNoDinero.gameObject.SetActive(true);
                    }
                }
            }
            else
            {
                bloqueActual.SetActive(true);
            }
        }
    }

    public void SeleccionarBloque(DatosBloques datos)
    {
        bloqueSeleccionado = datos;

        bloqueActual = Instantiate(datos.prefab);

        GuardarPrecio guardarPrecio = bloqueActual.AddComponent<GuardarPrecio>();
        guardarPrecio.precio = datos.precio;

        colliderBloque = bloqueActual.GetComponent<BoxCollider>();

        AplicarResaltado();

        panelBloques.SetActive(false);
        imagenNoDinero.gameObject.SetActive(false);
    }

    void AplicarResaltado()
    {
        Renderer renderizador = bloqueActual.GetComponent<Renderer>();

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

    void QuitarResaltado()
    {
        Renderer renderizador = bloqueActual.GetComponent<Renderer>();

        renderizador.SetPropertyBlock(null);
    }
}
