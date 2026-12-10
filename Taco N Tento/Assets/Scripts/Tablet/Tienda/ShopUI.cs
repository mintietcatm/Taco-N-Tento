using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private ShopItemUI prefabItem;
    [SerializeField] private Transform content;
    [SerializeField] private TextMeshProUGUI resultadoCompraTxt;

    [Header("productos disponibles")]
    [SerializeField] private List<ProductData> productosDisponibles;

    private void OnEnable()
    {
        MostrarProductos();

        resultadoCompraTxt.text = "";
    }

    private void MostrarProductos()
    {
        foreach (Transform hijo in content)// quitamos las filas anteriores
        {
            Destroy(hijo.gameObject);
        }

        // ponemso una fila en el ui por cada producto disponible
        foreach (ProductData producto in productosDisponibles)
        {
            if (producto == null) continue;

            ShopItemUI nuevaFila = Instantiate(prefabItem, content);

            nuevaFila.ConfigurarItem(producto, this);
        }
    }

    public void ComprarProducto(ProductData producto)
    {
        if (shopManager.ComprarProducto(producto))
        {
            resultadoCompraTxt.text = "Compraste: " + producto.ObtenerNombre();  


            resultadoCompraTxt.color = Color.green;
        }

        else
        {
            resultadoCompraTxt.text = "No se pudo realizar la compra";


            resultadoCompraTxt.color = Color.red;
        }
    }
}