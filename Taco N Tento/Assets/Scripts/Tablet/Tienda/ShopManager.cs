using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MoneyManager moneyManager;
    [SerializeField] private DeliveryTruck camion;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;
    public bool ComprarProducto(ProductData producto)
    {
        if (producto == null) //cheacmos que exista el producto
        {
            return false;
        }

        if (producto.ObtenerModelo() == null) //revisamos la referencia
        {
            Debug.Log("NO HAY REF! (del prefab)");
            return false;
        }

        if (camion == null || !camion.PuedeRecibirCompra())
        {
            Debug.Log("No configuraste el camion");
            return false;
        }

        if (!moneyManager.RetirarDinero(producto.ObtenerPrecio())) //tratamos de cobrar
        {
            Debug.Log("Dinero insuficiente");
            return false;
        }

        // En lugar de generar el producto,
        // lo agregamos a los productos pendientes del camion
        camion.AgregarProducto(producto);

        Debug.Log("Compraste: " + producto.ObtenerNombre());

        // Notificamos al tutorial de la compra exitosa
        if (tutorialManager != null)
        {
            tutorialManager.RegistrarCompra(producto);
        }

        return true;
    }
}