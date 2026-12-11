using UnityEngine;

public class Customer : MonoBehaviour
{
    [Header("Datos del cliente")]
    [SerializeField] private CustomerData datosCliente;

    [Header("Referencias")]
    [SerializeField] private CustomerDialogueUI dialogueUI;

    private bool pedidoAceptado = false;

    // Guardamos el pedido seleccionado para este cliente
    private VariantePedido pedidoSeleccionado;

    private void Awake()
    {
        if (datosCliente == null)
        {
            Debug.LogWarning("No asignaste los datos del cliente");
            return;
        }

        // Seleccionamos el pedido una sola vez
        pedidoSeleccionado = datosCliente.ObtenerPedidoAleatorio();
    }

    public void Interactuar()
    {
        if (datosCliente == null || dialogueUI == null)
            return;

        if (pedidoSeleccionado == null || pedidoSeleccionado.receta == null)
        {
            Debug.LogWarning("El cliente no tiene una receta valida");
            return;
        }

        dialogueUI.MostrarDialogo(this);
    }

    public string ObtenerNombre()
    {
        return datosCliente.ObtenerNombre();
    }

    public string ObtenerDialogo()
    {
        return pedidoSeleccionado.dialogo;
    }

    public TacoRecipeData ObtenerReceta()
    {
        return pedidoSeleccionado.receta;
    }

    public bool PedidoAceptado()
    {
        return pedidoAceptado;
    }

    public void AceptarPedido()
    {
        pedidoAceptado = true;
    }

    public void Retirarse()
    {
        gameObject.SetActive(false);
    }

    public void MostrarResultadoPedido(bool correcto)
    {
        string respuesta;

        if (correcto)
        {
            respuesta = datosCliente.ObtenerDialogoCorrecto();
        }
        else
        {
            respuesta = datosCliente.ObtenerDialogoIncorrecto();
        }

        dialogueUI.MostrarResultado(this, respuesta, correcto);
    }
}