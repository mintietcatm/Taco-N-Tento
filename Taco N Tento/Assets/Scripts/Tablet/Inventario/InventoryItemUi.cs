using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryItemUI : MonoBehaviour
{
    // este script lo unico que hace es asignar el icono nombre y cantidad de los ingredientes
    [Header("Referencias UI")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemQuantity;
    [SerializeField] private Button botonItem;

    private IngredientData ingredienteAsignado;
    private ProductData productoAsignado;
    private InventoryUI inventoryUI;

    public void ConfigurarItem(IngredientData ingrediente, int cantidad, InventoryUI interfaz)
    {
        if (ingrediente == null) return;

        ingredienteAsignado = ingrediente;
        inventoryUI = interfaz;

        itemIcon.sprite = ingrediente.ObtenerIcono();
        itemName.text = ingrediente.ObtenerNombre();
        itemQuantity.text = "x" + cantidad;

        botonItem.onClick.RemoveAllListeners();
        botonItem.onClick.AddListener(SeleccionarIngrediente);
    }

    // ponemos la fila para mostrar un producto sin preparar
    public void ConfigurarProducto(ProductData producto, int cantidad, InventoryUI interfaz)
    {
        if (producto == null) return;

        productoAsignado = producto;
        inventoryUI = interfaz;

        itemIcon.sprite = producto.ObtenerIcono();
        itemName.text = producto.ObtenerNombre();
        itemQuantity.text = "x" + cantidad;

        botonItem.onClick.RemoveAllListeners();
        botonItem.onClick.AddListener(SeleccionarProducto);
    }

    private void SeleccionarIngrediente()
    {
        inventoryUI.SeleccionarIngrediente(ingredienteAsignado);
    }

    private void SeleccionarProducto()
    {
        inventoryUI.SeleccionarProducto(productoAsignado);
    }
}