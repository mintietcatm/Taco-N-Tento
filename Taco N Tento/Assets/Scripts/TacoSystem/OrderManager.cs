using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    [SerializeField] private TacoManager tacoManager;
    [SerializeField] private TacoRecipeData pedidoActual;
    [SerializeField] private List<TacoRecipeData> recetasDisponibles;
    //[SerializeField] private float dineroActual = 0;
    [SerializeField] private MoneyManager moneyManager;

    private Customer clienteActual;

    // Interfaz de pedidos PLACEHOLDER!!!!! El final NO va a estar en UI, estara en un lugar fisico
    [SerializeField] private TextMeshProUGUI pedidoActualTxt;
    //[SerializeField] private TextMeshProUGUI dineroActualTxt;
    [SerializeField] private TextMeshProUGUI resultadoPedidoTxt;
    private Coroutine rutinaMensaje;

    private void Start()
    {
        resultadoPedidoTxt.text = "";

        // Empezamos sin ningun pedido
        pedidoActual = null;

        ActualizarHUD();
    }

    public bool AceptarPedido(Customer cliente)
    {
        if (cliente == null || pedidoActual != null)
            return false;

        if (cliente.ObtenerReceta() == null)
            return false;

        clienteActual = cliente;
        pedidoActual = cliente.ObtenerReceta();

        Debug.Log("Nuevo pedido: " + pedidoActual.ObtenerNombre());

        ActualizarHUD();

        return true;
    }

    // Comprobamos si el taco armado coincide con el pedido
    // sin entregarlo ni cobrar dinero
    public bool TacoCoincideConPedido(TacoAssembly taco)
    {
        if (taco == null || pedidoActual == null)
            return false;

        return tacoManager.ValidarTaco(taco, pedidoActual, out _);
    }

    //Borrar esto cuando este el lugar fisico
    private void ActualizarHUD()
    {
        if (pedidoActual != null)
        {
            pedidoActualTxt.text = "Pedido actual: " +
                pedidoActual.ObtenerNombre();
        }
        else
        {
            pedidoActualTxt.text = "";
        }
    }

    private void MostrarResultado(string mensaje, Color color)
    {
        // Cancelamos el contador anterior si existe
        if (rutinaMensaje != null)
        {
            StopCoroutine(rutinaMensaje);
        }

        resultadoPedidoTxt.text = mensaje;
        resultadoPedidoTxt.color = color;

        rutinaMensaje = StartCoroutine(OcultarResultado());
    }

    private IEnumerator OcultarResultado()
    {
        yield return new WaitForSeconds(5f);

        resultadoPedidoTxt.text = "";
        rutinaMensaje = null;
    }

    public bool EntregarPedido(TacoAssembly taco) //procesar el pedido del taco
    {
        if (taco == null)
            return false;

        if (pedidoActual == null)
        {
            MostrarResultado("No tienes ningun pedido activo", Color.red);
            return false;
        }

        if (tacoManager.ValidarTaco(taco, pedidoActual, out string motivo))
        {
            Debug.Log("Pedido correcto!");

            moneyManager.AgregarDinero(pedidoActual.ObtenerPrecioVenta());

            //placeholder
            MostrarResultado(
                "¡Pedido correcto! +$" + pedidoActual.ObtenerPrecioVenta(),
                Color.green);

            Debug.Log("Dinero total: $" + moneyManager.ObtenerDineroActual());

            Debug.Log("Ganaste $" + pedidoActual.ObtenerPrecioVenta());

            Destroy(taco.gameObject);

            // El cliente agradece por su pedido
            if (clienteActual != null)
            {
                clienteActual.MostrarResultadoPedido(true);
            }

            // Limpiamos las referencias del pedido terminado
            clienteActual = null;
            pedidoActual = null;

            ActualizarHUD();

            return true;
        }

        Debug.Log("Pedido incorrecto!");

        //plahecolder
        MostrarResultado("¡Pedido incorrecto!\n" + motivo, Color.red);

        // El cliente nos avisa que su pedido es incorrecto
        if (clienteActual != null)
        {
            clienteActual.MostrarResultadoPedido(false);
        }

        return false;
    }
}