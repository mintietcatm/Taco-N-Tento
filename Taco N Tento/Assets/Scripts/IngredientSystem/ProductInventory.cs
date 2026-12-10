using System;
using System.Collections.Generic;
using UnityEngine;

public class ProductInventory : MonoBehaviour
{
    private Dictionary<ProductData, int> productos =
        new Dictionary<ProductData, int>();

    public event Action InventarioActualizado;

    public void AgregarProductos(ProductData producto, int cantidad)
    {
        if (producto == null || cantidad <= 0)
            return;

        if (productos.ContainsKey(producto))
        {
            productos[producto] += cantidad;
        }
        else
        {
            productos.Add(producto, cantidad);
        }

        InventarioActualizado?.Invoke();
    }

    public int ObtenerCantidad(ProductData producto)
    {
        if (producto == null)
            return 0;

        if (productos.ContainsKey(producto))
        {
            return productos[producto];
        }

        return 0;
    }

    public bool RetirarProductos(ProductData producto, int cantidad)
    {
        if (producto == null || cantidad <= 0)
            return false;

        if (ObtenerCantidad(producto) < cantidad)
            return false;

        productos[producto] -= cantidad;

        InventarioActualizado?.Invoke();

        return true;
    }

    public Dictionary<ProductData, int> ObtenerInventario()
    {
        return new Dictionary<ProductData, int>(productos);
    }
}