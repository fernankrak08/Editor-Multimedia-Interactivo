
using UnityEngine;

public class RotarManager : MonoBehaviour
{
    [SerializeField] EditorManager editor;
    [SerializeField] float movimientoParaGirar = 2f;
    [SerializeField] float alturaCaida = 1.5f;
    [SerializeField] float duracionCaida = 0.5f;

    GameObject objetoSeleccionado;
    float movimientoAcumulado = 0f;

    void Update()
    {
        if (objetoSeleccionado == null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                if (Physics.Raycast(rayo, out hit))
                {
                    if (hit.collider.CompareTag("Bloques"))
                    {
                        objetoSeleccionado = hit.collider.gameObject;
                        movimientoAcumulado = 0f;
                    }
                    else
                    {
                        editor.VolverInterfaz();
                    }
                }
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 posicionFinal = objetoSeleccionado.transform.position;

                objetoSeleccionado.transform.position = posicionFinal + Vector3.up * alturaCaida;

                LeanTween.move(objetoSeleccionado, posicionFinal, duracionCaida).setEase(LeanTweenType.easeOutCubic);

                objetoSeleccionado = null;
                movimientoAcumulado = 0f;
            }
            else
            {
                movimientoAcumulado += Input.GetAxis("Mouse X");

                if (movimientoAcumulado >= movimientoParaGirar)
                {
                    objetoSeleccionado.transform.Rotate(0, 90, 0, Space.World);
                    movimientoAcumulado -= movimientoParaGirar;
                }

                if (movimientoAcumulado <= -movimientoParaGirar)
                {
                    objetoSeleccionado.transform.Rotate(0, -90, 0, Space.World);
                    movimientoAcumulado += movimientoParaGirar;
                }
            }
        }
    }
}
