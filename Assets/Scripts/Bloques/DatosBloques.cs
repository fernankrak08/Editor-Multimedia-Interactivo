using UnityEngine;

//Sirve para crear en Unity los datos del bloque sin necesidad de scripts
[CreateAssetMenu(fileName = "NuevoBloque", menuName = "Editor/Bloque")]
public class DatosBloques : ScriptableObject
{
    // Nombre del bloque
    public string nombre;

    // Prefab del bloque
    public GameObject prefab;

    // Precio en monedas
    public int precio;

    // Imagen del botón
    public Sprite imagen;
}
