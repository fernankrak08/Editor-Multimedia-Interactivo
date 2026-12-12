using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource reproductor;
    [SerializeField] AudioClip colocarBloque;
    [SerializeField] AudioClip girarBloque;
    [SerializeField] AudioClip eliminarBloque;
    [SerializeField] AudioClip pulsarBoton;
    [SerializeField] AudioClip ganarMonedas;
    [SerializeField] AudioClip noTenerDinero;

    public void ReproducirColocarBloque()
    {
        reproductor.PlayOneShot(colocarBloque);
    }

    public void ReproducirGirarBloque()
    {
        reproductor.PlayOneShot(girarBloque);
    }

    public void ReproducirEliminarBloque()
    {
        reproductor.PlayOneShot(eliminarBloque);
    }

    public void ReproducirPulsarBoton()
    {
        reproductor.PlayOneShot(pulsarBoton);
    }

    public void ReproducirGanarMonedas()
    {
        reproductor.PlayOneShot(ganarMonedas);
    }

    public void ReproducirNoTenerDinero()
    {
        reproductor.PlayOneShot(noTenerDinero);
    }
}
