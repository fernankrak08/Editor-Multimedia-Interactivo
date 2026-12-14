using UnityEngine;

public class MenuDesplegableBarraInterfazpersonalizar : MonoBehaviour
{
    [SerializeField] RectTransform barra;
    [SerializeField] UnityEngine.UI.Image flecha;
    [SerializeField] Sprite arriba;
    [SerializeField] Sprite abajo;

    [SerializeField] float posicionCerrada = 90;
    [SerializeField] float posicionAbierta = 410;
    [SerializeField] float duracion = 0.35f;

    bool abierto = false;

    void Start()
    {
        abierto = false;
       

        flecha.sprite = arriba;
        

        barra.anchoredPosition = new Vector2(
            barra.anchoredPosition.x,
            posicionCerrada
        );
    }

    public void AlternarMenu()
    {
        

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

   
}
