
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BotonBloques : MonoBehaviour
{
    [SerializeField] DatosBloques datosBloque;
    [SerializeField] BlockManager blockManager;
    [SerializeField] TMP_Text textoPrecio;

    void Start()
    {
        GetComponent<Image>().sprite = datosBloque.imagen;

        textoPrecio.text = datosBloque.precio.ToString();
    }

    public void SeleccionarBloque()
    {
        blockManager.SeleccionarBloque(datosBloque);
    }
}

