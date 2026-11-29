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

    private IngredientData ingredienteSeleccionado;

    private void OnEnable()
    {
        inventario.InventarioActualizado += ActualizarInventario;
        ActualizarInventario();

        ingredienteSeleccionado = null;
        botonMoverAContenedor.SetActive(false);
        panelContenedores.SetActive(false);
    }

    private void OnDisable()
    {
        inventario.InventarioActualizado -= ActualizarInventario;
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
    }

    public void SeleccionarIngrediente(IngredientData ingrediente)
    {
        if (ingrediente == null) return;

        ingredienteSeleccionado = ingrediente;

        botonMoverAContenedor.SetActive(true);

        Debug.Log("Seleccionaste: " + ingrediente.ObtenerNombre());
    }

    public void AbrirSeleccionContenedores()
    {
        if (ingredienteSeleccionado == null) return;

        if (inventario.ObtenerCantidad(ingredienteSeleccionado) <= 0)
            return;

        ingredienteSeleccionadoTxt.text =
            ingredienteSeleccionado.ObtenerNombre();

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
}
