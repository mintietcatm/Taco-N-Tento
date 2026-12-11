using System.Collections.Generic;
using UnityEngine;

public class DeliveryTruck : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private DeliveryBox prefabCaja;
    [SerializeField] private Transform spawnCaja;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    // productos comprados que aun no hemos recogido
    private List<ProductData> productosPendientes =
        new List<ProductData>();

    public bool PuedeRecibirCompra()
    {
        return prefabCaja != null && spawnCaja != null;
    }

    public void AgregarProducto(ProductData producto)
    {
        if (producto == null) return;

        productosPendientes.Add(producto);

        // llega el camion
        gameObject.SetActive(true);
    }

    public void EntregarCaja()
    {
        if (productosPendientes.Count == 0)
            return;

        if (!PuedeRecibirCompra())
            return;

        DeliveryBox nuevaCaja = Instantiate(
            prefabCaja,
            spawnCaja.position,
            spawnCaja.rotation
        );

               nuevaCaja.ConfigurarCaja(productosPendientes);

        // Notificamos al tutorial de los productos recibidos
        if (tutorialManager != null)
        {
            tutorialManager.RegistrarRecepcion(productosPendientes);
        }

        // quitamos los productos pendientes
        productosPendientes.Clear();

        // yyyyy el camion se va
        gameObject.SetActive(false);

    }
}