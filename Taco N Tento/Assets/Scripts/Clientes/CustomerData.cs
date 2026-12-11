using UnityEngine;

[CreateAssetMenu(fileName = "NuevoCliente", menuName = "TacoNTento/Cliente")]
public class CustomerData : ScriptableObject
{
    [Header("Datos del cliente")]
    [SerializeField] private string nombreCliente;
    [SerializeField] private GameObject modelo;

    [Header("Variantes de pedido")]
    [SerializeField] private VariantePedido[] pedidosDisponibles;

    [Header("Respuestas del cliente")]

    [TextArea(2, 4)]
    [SerializeField] private string dialogoCorrecto;

    [TextArea(2, 4)]
    [SerializeField] private string dialogoIncorrecto;

    public string ObtenerNombre()
    {
        return nombreCliente;
    }

    public GameObject ObtenerModelo()
    {
        return modelo;
    }

    public VariantePedido ObtenerPedidoAleatorio()
    {
        // Revisamos que existan pedidos disponibles
        if (pedidosDisponibles == null || pedidosDisponibles.Length == 0)
        {
            Debug.LogWarning("El cliente no tiene pedidos disponibles");
            return null;
        }

        // Seleccionamos una variante aleatoria
        int indice = Random.Range(0, pedidosDisponibles.Length);

        return pedidosDisponibles[indice];
    }

    public string ObtenerDialogoCorrecto()
    {
        return dialogoCorrecto;
    }

    public string ObtenerDialogoIncorrecto()
    {
        return dialogoIncorrecto;
    }
}

[System.Serializable]
public class VariantePedido
{
    public TacoRecipeData receta;

    [TextArea(3, 5)] //para que este mas grande el area de texto pa poner los dialogos. cuando puedas ponlo en la descripcion de los ingredientes tambien pslss
    public string dialogo;
}