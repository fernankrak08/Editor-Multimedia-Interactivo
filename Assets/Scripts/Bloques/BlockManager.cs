
using UnityEngine;
using TMPro;

public class BlockManager : MonoBehaviour
{
    [SerializeField] GameObject panelBloques;
    [SerializeField] TMP_Text textoMonedas;
    [SerializeField] UnityEngine.UI.Image imagenNoDinero;

    public int monedas = 1000;

    DatosBloques bloqueSeleccionado;
    GameObject bloqueActual;
    private void Start()
    {
        imagenNoDinero.gameObject.SetActive(false);
    }
    void Update()
    {
        imagenNoDinero.gameObject.SetActive(false);
        textoMonedas.text = monedas.ToString();

        if (bloqueSeleccionado != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                bloqueActual.transform.position = hit.point;

                if (Input.GetMouseButtonUp(0))
                {
                    if (monedas >= bloqueSeleccionado.precio)
                    {
                        monedas = monedas - bloqueSeleccionado.precio;

                        bloqueSeleccionado = null;
                        bloqueActual = null;

                        panelBloques.SetActive(true);
                        imagenNoDinero.gameObject.SetActive(false);
                    }
                    else
                    {
                        imagenNoDinero.gameObject.SetActive(true);
                    }
                }
            }
        }
    }

    public void SeleccionarBloque(DatosBloques datos)
    {
        bloqueSeleccionado = datos;

        bloqueActual = Instantiate(datos.prefab);

        panelBloques.SetActive(false);
        imagenNoDinero.gameObject.SetActive(false);
    }
}
