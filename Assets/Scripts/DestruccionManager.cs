using UnityEngine;

public class DestruccionManager : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(rayo, out hit))
            {
                if (hit.collider.gameObject.CompareTag("Deletable"))
                {
                    Destroy(hit.collider.gameObject);
                }
            }
        }
    }
}
