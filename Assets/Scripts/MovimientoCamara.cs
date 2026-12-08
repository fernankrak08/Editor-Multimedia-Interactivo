using UnityEngine;

public class MovimientoCamara : MonoBehaviour
{
    [SerializeField] float velocidad = 0.01f;
    [SerializeField] float sensibilidad = 2f;

    float rotacionX = 0f;
    float rotacionY = 0f;

    bool controlActivo = true;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Activar o desactivar el control
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (controlActivo == true)
            {
                controlActivo = false;

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                controlActivo = true;

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        // Si el control está desactivado, detener el movimiento
        if (controlActivo == false)
        {
            return;
        }

        // Movimiento
        if (Input.GetKey(KeyCode.D))
        {
            transform.position += transform.right * velocidad;
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.position += transform.TransformDirection(Vector3.left) * velocidad;
        }

        if (Input.GetKey(KeyCode.W))
        {
            transform.position += transform.forward * velocidad;
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.position += -transform.forward * velocidad;
        }

        if (Input.GetKey(KeyCode.E))
        {
            transform.position += Vector3.up * velocidad;
        }

        if (Input.GetKey(KeyCode.Q))
        {
            transform.position += Vector3.down * velocidad;
        }

        // Rotación con el ratón
        rotacionX += Input.GetAxis("Mouse X") * sensibilidad;
        rotacionY -= Input.GetAxis("Mouse Y") * sensibilidad;

        rotacionY = Mathf.Clamp(rotacionY, -90f, 90f);

        transform.rotation = Quaternion.Euler(rotacionY, rotacionX, 0f);
    }
}
