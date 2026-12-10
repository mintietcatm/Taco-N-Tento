using UnityEngine;

[CreateAssetMenu(fileName = "NuevoCliente", menuName = "TacoNTento/Cliente")]
public class CustomerData : ScriptableObject
{
    [Header("Datos del cliente")]
    [SerializeField] private string nombreCliente;
    [SerializeField] private GameObject modelo;

    [Header("Pedido")]
    [TextArea(3, 5)] //para que este mas grande el area de texto pa poner los dialogos. cuando puedas ponlo en la descripcion de los ingredientes tambien pslss
    [SerializeField] private string dialogo;

    [SerializeField] private TacoRecipeData recetaSolicitada;

    public string ObtenerNombre()
    {
        return nombreCliente;
    }

    public GameObject ObtenerModelo()
    {
        return modelo;
    }

    public string ObtenerDialogo()
    {
        return dialogo;
    }

    public TacoRecipeData ObtenerReceta()
    {
        return recetaSolicitada;
    }
}