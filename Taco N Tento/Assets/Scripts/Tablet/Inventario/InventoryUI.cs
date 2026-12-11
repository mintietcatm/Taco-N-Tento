using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    //este script SI se encarga de consultar el inventario. NO CONFUNDIR CON InventoryItemUI, son dos cosas diferentes!!!!!!!!!

    [Header("Referencias")]
    [SerializeField] private IngredientInventory inventario;
    [SerializeField] private InventoryItemUI prefabItem;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject botonMoverAContenedor;
    [SerializeField] private GameObject panelContenedores;

    [Header("Seleccion de contenedores")]
    [SerializeField] private ContainerItemUI prefabContenedor;
    [SerializeField] private Transform contentContenedores;
    [SerializeField] private TextMeshProUGUI ingredienteSeleccionadoTxt;

    [Header("Inventario de productos")]
    [SerializeField] private ProductInventory inventarioProductos;
    [SerializeField] private GameObject botonRetirarProducto;
    [SerializeField] private Transform puntoSalidaProductos;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    private IngredientData ingredienteSeleccionado;
    private ProductData productoSeleccionado;

    private void OnEnable()
    {
        inventario.InventarioActualizado += ActualizarInventario;
        inventarioProductos.InventarioActualizado += ActualizarInventario;

        ActualizarInventario();

        ingredienteSeleccionado = null;
        productoSeleccionado = null;

        botonMoverAContenedor.SetActive(false);
        botonRetirarProducto.SetActive(false);
        panelContenedores.SetActive(false);
    }

    private void OnDisable()
    {
        inventario.InventarioActualizado -= ActualizarInventario;
        inventarioProductos.InventarioActualizado -= ActualizarInventario;
    }

    public void ActualizarInventario()
    {
        Debug.Log("inventario actualizado");

        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        Dictionary<IngredientData, int> ingredientes = inventario.ObtenerInventario();

        foreach (var item in ingredientes)
        {
            Debug.Log(item.Key.ObtenerNombre() + ": " + item.Value);

            if (item.Value <= 0) continue;

            InventoryItemUI nuevaFila = Instantiate(prefabItem, content);

            nuevaFila.ConfigurarItem(item.Key, item.Value, this);
        }

        // Mostramos tambien los productos sin preparar
        Dictionary<ProductData, int> productos =
            inventarioProductos.ObtenerInventario();

        foreach (var item in productos)
        {
            if (item.Value <= 0) continue;

            InventoryItemUI nuevaFila = Instantiate(prefabItem, content);

            nuevaFila.ConfigurarProducto(item.Key, item.Value, this);
        }
    }

    public void SeleccionarIngrediente(IngredientData ingrediente)
    {
        if (ingrediente == null) return;

        ingredienteSeleccionado = ingrediente;
        productoSeleccionado = null;

        botonMoverAContenedor.SetActive(true);
        botonRetirarProducto.SetActive(false);

        Debug.Log("Seleccionaste: " + ingrediente.ObtenerNombre());
    }

    public void AbrirSeleccionContenedores()
    {
        if (ingredienteSeleccionado == null) return;

        if (inventario.ObtenerCantidad(ingredienteSeleccionado) <= 0)
            return;

        ingredienteSeleccionadoTxt.text = ingredienteSeleccionado.ObtenerNombre();
        panelContenedores.SetActive(true);

        MostrarContenedoresDisponibles();
    }

    public void CerrarSeleccionContenedores()
    {
        panelContenedores.SetActive(false);
    }

    private void MostrarContenedoresDisponibles()
    {
        // Eliminamos las filas anteriores
        foreach (Transform hijo in contentContenedores)
        {
            Destroy(hijo.gameObject);
        }

        // Buscamos los contenedores de la escena
        IngredientContainer[] contenedores =
            FindObjectsByType<IngredientContainer>(FindObjectsSortMode.None);

        foreach (IngredientContainer contenedor in contenedores)
        {
            if (!contenedor.PuedeRecibirIngrediente(ingredienteSeleccionado))
                continue;

            ContainerItemUI nuevaFila =
                Instantiate(prefabContenedor, contentContenedores);

            nuevaFila.ConfigurarContenedor(contenedor, this);
        }
    }

    public void TransferirAContenedor(IngredientContainer contenedor)
    {
        if (ingredienteSeleccionado == null || contenedor == null)
            return;

        if (contenedor.RellenarRecipiente(ingredienteSeleccionado))
        {
            CerrarSeleccionContenedores();

            ingredienteSeleccionado = null;

            botonMoverAContenedor.SetActive(false);
        }
    }

    #region Productos sin preparar

    public void SeleccionarProducto(ProductData producto)
    {
        if (producto == null) return;

        productoSeleccionado = producto;
        ingredienteSeleccionado = null;

        botonMoverAContenedor.SetActive(false);
        botonRetirarProducto.SetActive(true);

        CerrarSeleccionContenedores();

        Debug.Log("Seleccionaste: " + producto.ObtenerNombre());
    }

    public void RetirarProducto()
    {
        if (productoSeleccionado == null)
            return;

        if (puntoSalidaProductos == null)
            return;

        GameObject prefab = productoSeleccionado.ObtenerModelo();

        if (prefab == null)
        {
            Debug.Log("no tiene prefab asignado!!!!!!!!!!!");
            return;
        }

        // quitamos una unidad del inventario
        if (!inventarioProductos.RetirarProductos(productoSeleccionado, 1))
            return;

        // spawneamos el producto fisico dentro del carrito
        Instantiate(prefab, puntoSalidaProductos.position, puntoSalidaProductos.rotation);
        Debug.Log("Retiraste: " + productoSeleccionado.ObtenerNombre());

        // Notificamos al tutorial antes de limpiar la referencia
        if (tutorialManager != null)
        {
            tutorialManager.RegistrarRetiro(productoSeleccionado);
        }

        productoSeleccionado = null;
        botonRetirarProducto.SetActive(false);
    }

    #endregion
}