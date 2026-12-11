using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private ProductInventory inventario;
    [SerializeField] private BoxCollider zonaDelCarrito;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    public bool CajaDentroDelCarrito(DeliveryBox caja)
    {
        if (caja == null || zonaDelCarrito == null)
            return false;

        Vector3 posicionLocal =
            zonaDelCarrito.transform.InverseTransformPoint(
                caja.transform.position
            );

        Vector3 diferencia =
            posicionLocal - zonaDelCarrito.center;

        Vector3 mitad = zonaDelCarrito.size / 2f;

        return Mathf.Abs(diferencia.x) <= mitad.x &&
               Mathf.Abs(diferencia.y) <= mitad.y &&
               Mathf.Abs(diferencia.z) <= mitad.z;
    }

    public bool DescargarCaja(DeliveryBox caja)
    {
        if (caja == null || inventario == null)
            return false;

        if (!CajaDentroDelCarrito(caja))
        {
            Debug.Log("Debes llevar la caja al carrito");
            return false;
        }

        if (caja.ObtenerCantidad() == 0)
            return false;

        // Agregamos todos los productos al inventario
        foreach (ProductData producto in caja.ObtenerProductos())
        {
            inventario.AgregarProductos(producto, 1);

            Debug.Log("Recibiste: " + producto.ObtenerNombre());

            // Notificamos al tutorial del producto almacenado
            if (tutorialManager != null)
            {
                tutorialManager.RegistrarAlmacenamiento(producto);
            }
        }

        Destroy(caja.gameObject);

        return true;
    }
}