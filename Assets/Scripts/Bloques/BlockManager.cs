using UnityEngine;
using TMPro;

public class BlockManager : MonoBehaviour
{
    [SerializeField] GameObject panelBloques;
    [SerializeField] TMP_Text textoMonedas;
    [SerializeField] UnityEngine.UI.Image imagenNoDinero;

    [SerializeField] float alturaCaida = 1.5f;
    [SerializeField] float duracionCaida = 0.5f;

    public int monedas = 1000;

    DatosBloques bloqueSeleccionado;
    GameObject bloqueActual;
    BoxCollider colliderBloque;

    void Start()
    {
        imagenNoDinero.gameObject.SetActive(false);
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

        panelBloques.SetActive(false);
        imagenNoDinero.gameObject.SetActive(false);
    }
}
