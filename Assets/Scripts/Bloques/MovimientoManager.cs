using UnityEngine;

public class MovimientoManager : MonoBehaviour
{
    [SerializeField] EditorManager editor;

    [SerializeField] float alturaCaida = 1.5f;
    [SerializeField] float duracionCaida = 0.5f;

    GameObject objetoSeleccionado;
    BoxCollider colliderObjeto;

    void Update()
    {
        Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Input.GetMouseButtonDown(0))
        {
            if (objetoSeleccionado == null)
            {
                if (Physics.Raycast(rayo, out hit))
                {
                    if (hit.collider.CompareTag("Bloques"))
                    {
                        objetoSeleccionado = hit.collider.gameObject;
                        colliderObjeto = objetoSeleccionado.GetComponent<BoxCollider>();
                    }
                    else
                    {
                        editor.VolverInterfaz();
                    }
                }
            }
            else
            {
                Vector3 posicionFinal = objetoSeleccionado.transform.position;

                objetoSeleccionado.transform.position = posicionFinal + Vector3.up * alturaCaida;

                LeanTween.move(objetoSeleccionado, posicionFinal, duracionCaida).setEase(LeanTweenType.easeOutCubic);

                objetoSeleccionado = null;
                colliderObjeto = null;
            }
        }

        if (objetoSeleccionado != null)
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

                objetoSeleccionado.transform.position = hit.point + Vector3.Scale(hit.normal, distancia);
            }

            objetoSeleccionado.SetActive(true);
        }
    }
}
