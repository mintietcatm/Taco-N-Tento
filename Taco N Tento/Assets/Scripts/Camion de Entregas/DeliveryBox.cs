using System.Collections.Generic;
using UnityEngine;

public class DeliveryBox : MonoBehaviour
{
    private List<ProductData> productos =
        new List<ProductData>();

    public void ConfigurarCaja(List<ProductData> productosRecibidos)
    {
        // se crea una copia de la lista
        productos = new List<ProductData>(productosRecibidos);
    }

    public List<ProductData> ObtenerProductos()
    {
        return new List<ProductData>(productos);
    }

    public int ObtenerCantidad()
    {
        return productos.Count;
    }
}