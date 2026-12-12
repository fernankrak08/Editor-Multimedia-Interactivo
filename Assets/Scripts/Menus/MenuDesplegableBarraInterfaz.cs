using UnityEngine;

public class MenuDesplegableBarraInterfaz : MonoBehaviour
{
    [SerializeField] RectTransform barra;
    [SerializeField] UnityEngine.UI.Image flecha;
    [SerializeField] Sprite arriba;
    [SerializeField] Sprite abajo;
    [SerializeField] GameObject imagenInformacion;

    [SerializeField] float posicionCerrada = 90;
    [SerializeField] float posicionAbierta = 410;
    [SerializeField] float duracion = 0.35f;

    bool abierto = false;
    bool informacionActiva = false;

    void Start()
    {
        abierto = false;
        informacionActiva = false;

        flecha.sprite = arriba;
        imagenInformacion.SetActive(false);

        barra.anchoredPosition = new Vector2(
            barra.anchoredPosition.x,
            posicionCerrada
        );
    }

    public void AlternarMenu()
    {
        ApagarInformacion();

        float destino;

        if (abierto == true)
        {
            abierto = false;
            flecha.sprite = arriba;
            destino = posicionCerrada;
        }
        else
        {
            abierto = true;
            flecha.sprite = abajo;
            destino = posicionAbierta;
        }

        LeanTween.value(gameObject, barra.anchoredPosition.y, destino, duracion)
            .setEase(LeanTweenType.easeInOutQuad)
            .setOnUpdate((float valor) =>
            {
                barra.anchoredPosition = new Vector2(
                    barra.anchoredPosition.x,
                    valor
                );
            });
    }

    public void AlternarInformacion()
    {
        if (abierto == true)
        {
            return;
        }

        if (informacionActiva == false)
        {
            imagenInformacion.SetActive(true);
            informacionActiva = true;
        }
        else
        {
            imagenInformacion.SetActive(false);
            informacionActiva = false;
        }
    }

    void ApagarInformacion()
    {
        if (informacionActiva == true)
        {
            imagenInformacion.SetActive(false);
            informacionActiva = false;
        }
    }
}