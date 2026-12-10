using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemPrice;
    [SerializeField] private Button botonComprar;

    private ProductData productoAsignado;
    private ShopUI shopUI;

    public void ConfigurarItem(ProductData producto, ShopUI interfaz)
    {
        if (producto == null) return;

        productoAsignado = producto;
        shopUI = interfaz;

        itemIcon.sprite = producto.ObtenerIcono();
        itemName.text = producto.ObtenerNombre();
        itemPrice.text = "$" + producto.ObtenerPrecio().ToString("F2");

        botonComprar.onClick.RemoveAllListeners();
        botonComprar.onClick.AddListener(Comprar);
    }

    private void Comprar()
    {
        shopUI.ComprarProducto(productoAsignado);
    }
}