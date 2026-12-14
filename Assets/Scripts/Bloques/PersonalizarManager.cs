using UnityEngine;

public class PersonalizarManager : MonoBehaviour
{
   
        [SerializeField] EditorManager editor;
        [SerializeField] AudioManager audioManager;
        [SerializeField] Material materiaAmarillo;
        [SerializeField] Material materialAzul;
        [SerializeField] Material materialRojo;
        [SerializeField] Material materialVerde;
        [SerializeField] GameObject ImageBarraBotonesPersonalizar;
        [SerializeField] MenuDesplegableBarraInterfazpersonalizar menu;
    Material materialSeleccionado;
        GameObject objetoSeleccionado;

   


    void Start()
        {
        ImageBarraBotonesPersonalizar.SetActive(true);
        
    }

        void Update()
        {

        if (objetoSeleccionado == null)
        {
            Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Input.GetMouseButtonUp(0))
            {
                if (Physics.Raycast(rayo, out hit))
                {
                    if (hit.collider.CompareTag("Bloques"))
                    {
                        objetoSeleccionado = hit.collider.gameObject;
                        
                        objetoSeleccionado.GetComponent<MeshRenderer>().material = materialSeleccionado;
                    }
                    else
                    {

                        menu.AlternarMenu();
                        return;
                    }
                }
            }
            
        }
        else
        {

            if (Input.GetMouseButtonUp(0))
            {
               

                objetoSeleccionado = null;
                
            }
            
        }
    }
    public void ColorAmarillo()
    {
        materialSeleccionado = materiaAmarillo;
        Debug.Log("amarillo");

    }
    public void ColorAzul()
    {
        materialSeleccionado = materialAzul;
        Debug.Log("azul");
    }
    public void ColorRojo()
    {
        materialSeleccionado = materialRojo;
        Debug.Log("Rojo");
    }
    public void ColorVerde()
    {
        materialSeleccionado = materialVerde;
        Debug.Log("Verde");
    }

}
