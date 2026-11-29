using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ContainerItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI containerName;
    [SerializeField] private TextMeshProUGUI containerIngredient;
    [SerializeField] private TextMeshProUGUI containerQuantity;
    [SerializeField] private Button botonContenedor;

    private IngredientContainer contenedorAsignado;
    private InventoryUI inventoryUI;

    public void ConfigurarContenedor(IngredientContainer contenedor, InventoryUI interfaz)
    {
        contenedorAsignado = contenedor;
        inventoryUI = interfaz;

        containerName.text = contenedor.gameObject.name;

        IngredientData ingrediente = contenedor.ObtenerIngredienteActual();

        if (ingrediente == null)
        {
            containerIngredient.text = "Vacio";
        }
        else
        {
            containerIngredient.text = ingrediente.ObtenerNombre();
        }

        containerQuantity.text = contenedor.ObtenerCantidadActual()
            + "/" + contenedor.ObtenerCapacidadMaxima();

        botonContenedor.onClick.RemoveAllListeners();
        botonContenedor.onClick.AddListener(SeleccionarContenedor);
    }

    private void SeleccionarContenedor()
    {
        inventoryUI.TransferirAContenedor(contenedorAsignado);
    }

}