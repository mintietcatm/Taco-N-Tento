using UnityEngine;

public class Customer : MonoBehaviour
{
    [Header("Datos del cliente")]
    [SerializeField] private CustomerData datosCliente;

    [Header("Referencias")]
    [SerializeField] private CustomerDialogueUI dialogueUI;

    private bool pedidoAceptado = false;

    public void Interactuar()
    {
        if (datosCliente == null || dialogueUI == null)
            return;

        dialogueUI.MostrarDialogo(this);
    }

    public string ObtenerNombre()
    {
        return datosCliente.ObtenerNombre();
    }

    public string ObtenerDialogo()
    {
        return datosCliente.ObtenerDialogo();
    }

    public TacoRecipeData ObtenerReceta()
    {
        return datosCliente.ObtenerReceta();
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
}